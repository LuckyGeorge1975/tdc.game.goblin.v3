using System.Runtime.CompilerServices;
using System.Threading.Channels;
using Goblin.Contracts;

namespace Goblin.Testing;

/// <summary>
/// Single-seat, single-epoch in-memory <see cref="IGameSession"/> host for scripted contract-boundary tests: all submit stages
/// 2-9 of C1-RUNTIME (writer binding, receipts, epoch, seq, pause, scripted deadline, stale, scripted rules), query cut, subscribe
/// barrier, join/writer replacement, capture/restore. Used directly it is the trusted internal runtime path; <see cref="Bind"/>
/// yields transport-side bindings with write rights checked. Not supported on purpose: transport authentication, request limits, buffer
/// overflow, clock samples, agent budgets, hash/version validation of saves and any real rules or runtime.
/// </summary>
public sealed class InMemorySession : IGameSession
{
    private readonly MatchId _match;
    private readonly SeatId _seat;
    private readonly RuntimeEpochId _runtimeEpoch;
    private readonly EpochId _streamEpoch;
    private readonly ScriptedRules _rules;
    private readonly Dictionary<ulong, (CommandEnvelope Request, SubmitReceipt Receipt)> _receipts = [];
    private readonly List<ViewUpdate> _updates = [];
    private readonly List<Handle> _live = [];
    private readonly List<TurnToken> _timeouts = [];
    private ulong _nextClientSeq;
    private ulong _position;
    private WriterBindingId? _writer;
    private int _writerCount;
    private IMonotonicClock? _clock;
    private (DurationMs At, TurnToken Token)? _deadline;
    private ulong? _frozenRemaining; // activation time left while an explicit pause holds the clock

    public InMemorySession(MatchId match, SeatId seat, RuntimeEpochId runtimeEpoch, EpochId streamEpoch, ScriptedRules rules,
        ulong stateVersion = 0, ulong nextClientSeq = 1)
    {
        _match = match; _seat = seat; _runtimeEpoch = runtimeEpoch; _streamEpoch = streamEpoch;
        _rules = rules; StateVersion = stateVersion; _nextClientSeq = nextClientSeq;
    }

    /// <summary>
    /// Local test cut of this fake (not a RuntimeSave and not a wire type): state version, next client seq and every stored
    /// receipt with its unchanged original request, ordered by client seq. Capturing consumes no client seq; if a deadline is already due, the normal TimeExpired commit precedes the cut (the cut follows that earlier commit).
    /// </summary>
    public SessionSave Capture()
    {
        ExpireIfDue(); // at or after the deadline the normal TimeExpired commit precedes the cut; NoClock/paused are exempt
        return CaptureCut();
    }

    private SessionSave CaptureCut() => new(_match, _seat, _runtimeEpoch, _streamEpoch, StateVersion, _nextClientSeq,
        new Seq<ReceiptLogEntry>(_receipts.OrderBy(e => e.Key).Select(e => new ReceiptLogEntry(e.Value.Request, e.Value.Receipt))));

    /// <summary>
    /// Restores a cut as a new host branch (C1-RUNTIME): fresh runtime epoch with revision 0, fresh stream epoch at position 0,
    /// paused, version/next seq/receipts from the cut (receipts keep their original epoch). Two receipts with the same client
    /// seq are invalid whatever their origin epochs; nothing is published then. The caller supplies epochs that differ from the
    /// cut's own; reusing one is a test mistake, not a contract case.
    /// </summary>
    public static SessionRestoreResult Restore(SessionSave save, RuntimeEpochId runtimeEpoch, EpochId streamEpoch, ScriptedRules rules)
    {
        ArgumentNullException.ThrowIfNull(save); ArgumentNullException.ThrowIfNull(rules);
        if (runtimeEpoch == save.RuntimeEpoch || streamEpoch == save.StreamEpoch)
            throw new ArgumentException("A restore needs fresh runtime and stream epochs.");
        var issues = new List<ValidationIssue>();
        var seen = new HashSet<ulong>();
        for (var i = 0; i < save.Receipts.Count; i++)
        {
            if (seen.Add(save.Receipts[i].Request.ClientSeq)) continue;
            issues.Add(new ValidationIssue(ValidationCode.InvalidValue, new Seq<PathPart>([
                new PathPart.FieldCase("receiptLogs"), new PathPart.IndexCase(0), new PathPart.FieldCase("receipts"),
                new PathPart.IndexCase((uint)i), new PathPart.FieldCase("request"), new PathPart.FieldCase("clientSeq")]),
                Option<IdText>.None, Option<RuleRef>.None));
        }
        if (issues.Count != 0) return new SessionRestoreResult.Invalid(new Seq<ValidationIssue>(issues));
        var session = new InMemorySession(save.MatchId, save.SeatId, runtimeEpoch, streamEpoch, rules, save.StateVersion, save.NextClientSeq);
        session.Paused = true; // restore always starts paused; the saved flag described the old cut
        foreach (var entry in save.Receipts) session._receipts[entry.Request.ClientSeq] = (entry.Request, entry.Receipt);
        return new SessionRestoreResult.Restored(session);
    }

    public ulong StateVersion { get; private set; }
    public ulong NextClientSeq => _nextClientSeq;
    public bool Paused { get; private set; }
    public ulong RuntimeRevision { get; private set; }
    public RuntimeStamp Stamp => new(_runtimeEpoch, RuntimeRevision);
    public Cursor Cursor => new(_streamEpoch, _position);
    public bool Unavailable { get; set; }

    /// <summary>
    /// Explicit host request limits (C1-RUNTIME stage 1); null means unbounded. Applied to Join, Submit and Query before any
    /// binding, match, receipt, seq or deadline handling: an exceeded limit is RequestRefused(RequestLimitExceeded) with no effect.
    /// </summary>
    public RequestLimits? Limits { get; set; }

    /// <summary>Host-level fact that the match is over; only the host control (Pause/Release) reads it here, submit stays scripted.</summary>
    public bool Finished { get; set; }

    /// <summary>Seats bound to an agent: a public writer join is Unauthorized (C1-RUNTIME, CT-81).</summary>
    public bool SeatIsAgentBound { get; set; }

    /// <summary>Without a clock the session behaves as NoClock: no deadline ever fires.</summary>
    public void UseClock(IMonotonicClock clock) => _clock = clock ?? throw new ArgumentNullException(nameof(clock));

    /// <summary>Scripted activation deadline for one turn token (at an absolute fake-clock time).</summary>
    public void SetDeadline(DurationMs at, TurnToken token)
    {
        _deadline = (at, token);
        _frozenRemaining = Paused && _clock is not null ? Remaining(at, _clock.Now.Value) : null;
    }

    // Every computation reads the monotone clock exactly once and works from that one value (saturating).
    private static ulong Remaining(DurationMs at, ulong now) => now >= at.Value ? 0 : at.Value - now;

    /// <summary>
    /// Volatile clock sample at the current cut (no cursor/version effect), or None without clock/deadline and when finished.
    /// Paused: the activation clock is held, remaining stays the time left at the pause and running is false.
    /// </summary>
    public Option<ClockSample> ClockSampleNow() => ClockSampleAt(_clock?.Now.Value);

    private Option<ClockSample> ClockSampleAt(ulong? now)
    {
        if (now is not { } t || _deadline is not { } d || Finished) return Option<ClockSample>.None;
        var remaining = Paused ? _frozenRemaining ?? Remaining(d.At, t) : Remaining(d.At, t);
        return Option<ClockSample>.Some(new ClockSample(d.Token, new DurationMs(remaining), !Paused, Stamp));
    }

    /// <summary>Publishes the current clock sample as a volatile live item to every subscription; false without a sample.</summary>
    public bool PublishClock()
    {
        if (ClockSampleNow() is not Option<ClockSample>.SomeCase some) return false;
        foreach (var handle in _live.ToArray()) handle.Push(new StreamItem.ClockCase(some.Value));
        return true;
    }

    /// <summary>
    /// Bound on unread items per subscription (including the cut items); exceeding it ends the subscription with exactly one
    /// terminal End(ResyncRequired). Applies to subscriptions created afterwards; null means unbounded.
    /// </summary>
    public int? SubscriberCapacity { get; set; }

    /// <summary>Tokens whose TimeExpired step was committed, in commit order.</summary>
    public IReadOnlyList<TurnToken> TimeoutCommits => _timeouts;

    /// <summary>Simple host pause/release: bumps the runtime revision only, never the state version.</summary>
    public void SetPaused(bool paused) => ChangePause(paused, refuseWhenFinished: false);

    internal enum PauseChange { Finished, Unchanged, Changed }

    /// <summary>
    /// One serial host-control cut with a single clock reading: a due deadline commits first (deadline before pause), then a
    /// finished match is refused (host path), then the no-op check, then freeze/continue of the activation clock from the same reading.
    /// </summary>
    internal PauseChange ChangePause(bool paused, bool refuseWhenFinished)
    {
        var now = _clock?.Now.Value;
        ExpireAt(now);
        if (refuseWhenFinished && Finished) return PauseChange.Finished;
        if (Paused == paused) return PauseChange.Unchanged;
        if (paused) _frozenRemaining = now is { } t && _deadline is { } held ? Remaining(held.At, t) : null;
        else if (_frozenRemaining is { } left && _deadline is { } d && now is { } t2) { _deadline = (new DurationMs(t2 + left), d.Token); _frozenRemaining = null; }
        Paused = paused; RuntimeRevision++;
        foreach (var handle in _live.ToArray()) handle.Push(new StreamItem.RuntimeCase(Status)); // volatile live item
        return PauseChange.Changed;
    }

    public RuntimeStatus Status => new(Stamp, StateVersion, Paused, Seq<AgentRuntimeStatus>.Empty);

    /// <summary>
    /// Host timer: when a clock is set, the session is not paused and the deadline is reached, commits the scripted
    /// TimeExpired step once (version +1, cursor +1, ordered update). Returns whether a step was committed.
    /// </summary>
    public bool ExpireIfDue() => ExpireAt(_clock?.Now.Value);

    private bool ExpireAt(ulong? now)
    {
        if (now is not { } t || Finished || Paused || _deadline is not { } d || t < d.At.Value) return false; // stage 7 only for a running match
        return ApplyTimeExpired(d.Token);
    }

    /// <summary>Host-bound system cause: a token that is not the current deadline token has no effect.</summary>
    public bool ApplyTimeExpired(TurnToken token)
    {
        if (_clock is null || Finished || _deadline is not { } d || d.Token != token || Paused) return false;
        _deadline = null;
        _timeouts.Add(token);
        CommitStep();
        return true;
    }

    private ViewUpdate CommitStep()
    {
        var from = StateVersion;
        StateVersion++; _position++;
        var update = new ViewUpdate(Cursor, from, StateVersion, _rules.ViewAfter(StateVersion), _rules.ViewHash, Seq<PlayerEvent>.Empty);
        _updates.Add(update);
        foreach (var handle in _live.ToArray()) handle.Push(new StreamItem.UpdateCase(update));
        return update;
    }

    /// <summary>Internal trusted runtime path (no binding check), e.g. the controller of an agent-bound seat.</summary>
    public ValueTask<SubmitResult> SubmitAsync(CommandEnvelope envelope, CancellationToken cancellationToken = default) =>
        SubmitCore(envelope, null, cancellationToken);

    /// <summary>
    /// Raw submit frame entry (stage 1 before decoding): more bytes than the frame limit is RequestLimitExceeded without decoding;
    /// a frame that does not decode (malformed JSON, unknown/missing field, wrong number form, unknown tag) is InvalidFrame, with no
    /// seq or rule effect. A decoded envelope then goes through <paramref name="via"/> (a binding) or the trusted internal path.
    /// The decoder cannot tell an unknown discriminator from other format errors, so UnsupportedVariant is not produced here.
    /// </summary>
    public ValueTask<SubmitResult> SubmitFrameAsync(ReadOnlyMemory<byte> frame, IGameSession? via = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (Limits is { } limits && (ulong)frame.Length > limits.MaximumFrameBytes)
            return Done<SubmitResult>(new SubmitResult.RequestRefusedCase(RequestRefusalCode.RequestLimitExceeded));
        CommandEnvelope envelope;
        try { envelope = ContractJson.DeserializePublic<CommandEnvelope>(frame.Span); }
        catch (System.Text.Json.JsonException) { return Done<SubmitResult>(new SubmitResult.RequestRefusedCase(RequestRefusalCode.InvalidFrame)); }
        return (via ?? this).SubmitAsync(envelope, cancellationToken);
    }

    /// <summary>A transport-side session bound to this host: read-only (<c>null</c>) or one writer binding.</summary>
    public IGameSession Bind(WriterBindingId? writer) => new Binding(this, writer);

    public ValueTask<JoinResult> JoinAsync(JoinRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        if (RequestLimitGuard.Exceeds(request, Limits)) return Done<JoinResult>(new JoinResult.RequestRefusedCase(RequestRefusalCode.RequestLimitExceeded));
        if (request.ContractVersion != new VersionId(ContractBaseline.ContractVersion))
            return Done<JoinResult>(new JoinResult.RequestRefusedCase(RequestRefusalCode.UnsupportedContractVersion));
        if (Unavailable || request.MatchId != _match) return Done<JoinResult>(new JoinResult.MatchUnavailableCase());
        if (request.SeatId != _seat) return Done<JoinResult>(new JoinResult.RequestRefusedCase(RequestRefusalCode.Unauthorized));
        var writer = request.Mode is JoinMode.WriterCase;
        if (writer && SeatIsAgentBound) return Done<JoinResult>(new JoinResult.RequestRefusedCase(RequestRefusalCode.Unauthorized));
        Option<WriterResumeInfo> resume = Option<WriterResumeInfo>.None;
        if (writer)
        {
            // A new writer binding replaces the previous one at this serial point; a read-only join never does.
            _writer = new WriterBindingId(new Guid($"00000000-0000-4000-8000-{3000 + ++_writerCount:D12}"));
            resume = MakeResume();
        }
        var snapshot = new Snapshot(Cursor, _rules.ViewAfter(StateVersion), _rules.ViewHash, ClockSampleNow(), resume,
            new Seq<SessionStatus>([new SessionStatus(_seat, SeatConnection.Connected, _writer is null ? WriterStatus.ReadOnly : WriterStatus.ActiveWriter)]), Status);
        return Done<JoinResult>(new JoinResult.JoinedCase(snapshot, new VersionId(ContractBaseline.ContractVersion)));
    }

    private Option<WriterResumeInfo> MakeResume()
    {
        var last = _receipts.Count == 0 ? Option<SubmitReceipt>.None : Option<SubmitReceipt>.Some(_receipts[_receipts.Keys.Max()].Receipt);
        return Option<WriterResumeInfo>.Some(new WriterResumeInfo(_writer!.Value, _nextClientSeq, last, _runtimeEpoch));
    }

    private ValueTask<SubmitResult> SubmitCore(CommandEnvelope envelope, Binding? binding, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        cancellationToken.ThrowIfCancellationRequested();
        // Stage 1: frame/limit check comes before any binding, receipt, seq or deadline handling.
        if (RequestLimitGuard.Exceeds(envelope, Limits)) return Done<SubmitResult>(new SubmitResult.RequestRefusedCase(RequestRefusalCode.RequestLimitExceeded));
        // Stage 2: write mode and writer binding first (a replaced writer is refused even for old retries), then match/seat.
        if (binding is not null)
        {
            if (binding.Writer is null) return Done<SubmitResult>(new SubmitResult.RequestRefusedCase(RequestRefusalCode.Unauthorized));
            if (binding.Writer != _writer) return Done<SubmitResult>(new SubmitResult.RequestRefusedCase(RequestRefusalCode.WriterReplaced));
        }
        if (Unavailable || envelope.MatchId != _match) return Done<SubmitResult>(new SubmitResult.MatchUnavailableCase());
        if (envelope.SeatId != _seat) return Done<SubmitResult>(new SubmitResult.RequestRefusedCase(RequestRefusalCode.Unauthorized));
        // Stage 3: existing receipt for the full idempotency key, before pause/stale/activity checks.
        if (_receipts.TryGetValue(envelope.ClientSeq, out var known) && known.Request.RuntimeEpoch == envelope.RuntimeEpoch)
            return Done<SubmitResult>(known.Request == envelope
                ? new SubmitResult.ReceiptCase(known.Receipt)
                : new SubmitResult.ConflictCase(envelope.ClientSeq));
        // Stage 4: an unknown request from another epoch is never executed again.
        if (envelope.RuntimeEpoch != _runtimeEpoch) return Done<SubmitResult>(new SubmitResult.RequestRefusedCase(RequestRefusalCode.HistoryChanged));
        // Stage 5.
        if (envelope.ClientSeq != _nextClientSeq) return Done<SubmitResult>(new SubmitResult.OutOfOrderCase(_nextClientSeq));
        // Stage 6: pause wins over everything below, consumes no seq.
        if (Paused) return Done<SubmitResult>(new SubmitResult.RequestRefusedCase(RequestRefusalCode.MatchPaused));
        // Stage 7: a reached deadline commits TimeExpired first; the request is then judged against the new state.
        ExpireIfDue();
        var reference = new ReceiptRef(envelope.MatchId, envelope.RuntimeEpoch, envelope.SeatId, envelope.ClientSeq);
        SubmitReceipt receipt;
        // Stage 8: stale expected version is stored and consumes the seq, without rules effect.
        if (envelope.ExpectedStateVersion != StateVersion)
        {
            receipt = new SubmitReceipt.StaleCase(reference, envelope.ExpectedStateVersion, StateVersion);
        }
        else
        {
            // Stage 9: scripted rules step; accepted advances the version and the stream position atomically.
            var rejection = _rules.Next(envelope);
            if (rejection is null)
            {
                CommitStep();
                receipt = new SubmitReceipt.AcceptedCase(reference, StateVersion, Cursor);
            }
            else receipt = new SubmitReceipt.RejectedCase(reference, StateVersion, rejection);
        }
        _receipts[envelope.ClientSeq] = (envelope, receipt);
        _nextClientSeq++;
        return Done<SubmitResult>(new SubmitResult.ReceiptCase(receipt));
    }

    public ValueTask<QueryResult> QueryAsync(QueryEnvelope envelope, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        cancellationToken.ThrowIfCancellationRequested();
        if (RequestLimitGuard.Exceeds(envelope, Limits)) return Done<QueryResult>(new QueryResult.RequestRefusedCase(RequestRefusalCode.RequestLimitExceeded));
        if (Unavailable || envelope.MatchId != _match) return Done<QueryResult>(new QueryResult.MatchUnavailableCase());
        if (envelope.SeatId != _seat) return Done<QueryResult>(new QueryResult.RequestRefusedCase(RequestRefusalCode.Unauthorized));
        if (envelope.Runtime != Stamp) return Done<QueryResult>(new QueryResult.StaleRuntimeCase(envelope.Runtime, Stamp));
        if (envelope.StateVersion != StateVersion) return Done<QueryResult>(new QueryResult.StaleQueryCase(envelope.StateVersion, StateVersion));
        // Pause blocks action queries but not pure geometry; no seq, state, cursor or receipt effect either way.
        if (Paused && envelope.Query is not Query.AreasCase) return Done<QueryResult>(new QueryResult.RequestRefusedCase(RequestRefusalCode.MatchPaused));
        var answer = _rules.QueryAnswer ?? throw new InvalidOperationException("No scripted query answer.");
        return Done<QueryResult>(new QueryResult.SuccessCase(StateVersion, _rules.ViewHash, answer(envelope.Query), Stamp));
    }

    /// <summary>
    /// Replays durable updates after a same-epoch cursor, then the single Synchronized barrier; no cursor, a
    /// cursor of another stream epoch or one beyond the cut yields a snapshot at the cut (from the scripted
    /// view and the session status) plus the barrier. The handle then stays live until it is ended or disposed.
    /// </summary>
    public ValueTask<SubscribeResult> SubscribeAsync(Option<Cursor> afterCursor, CancellationToken cancellationToken = default) =>
        SubscribeCore(afterCursor, null, cancellationToken);

    private ValueTask<SubscribeResult> SubscribeCore(Option<Cursor> afterCursor, WriterBindingId? binding, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (Unavailable) return Done<SubscribeResult>(new SubscribeResult.MatchUnavailableCase());
        var cut = Cursor;
        var status = Status; // one cut: the same status and clock sample feed the snapshot and the barrier
        var clock = ClockSampleNow();
        var handle = new Handle(this, SubscriberCapacity);
        _live.Add(handle); // registered before the cut items so an overflow while building the cut also deregisters it
        if (afterCursor is Option<Cursor>.SomeCase some && some.Value.Epoch == _streamEpoch && some.Value.Position <= cut.Position)
        {
            foreach (var u in _updates.Where(u => u.Cursor.Position > some.Value.Position && u.Cursor.Position <= cut.Position))
                handle.Push(new StreamItem.UpdateCase(u));
        }
        else
        {
            handle.Push(new StreamItem.SnapshotCase(new Snapshot(cut, _rules.ViewAfter(StateVersion), _rules.ViewHash,
                clock, binding is not null && binding == _writer ? MakeResume() : Option<WriterResumeInfo>.None,
                Seq<SessionStatus>.Empty, status)));
        }
        handle.Push(new StreamItem.SynchronizedCase(cut, status, clock));
        return Done<SubscribeResult>(new SubscribeResult.SubscribedCase(handle));
    }

    /// <summary>Cooperatively ends every live subscription with exactly one terminal End; nothing follows it.</summary>
    public void EndSubscriptions(StreamEndReason reason)
    {
        foreach (var handle in _live.ToArray()) handle.Complete(new StreamItem.EndCase(reason));
        _live.Clear();
    }

    /// <summary>Number of currently registered (not ended, not disposed, not aborted) subscriptions.</summary>
    public int LiveSubscriptions => _live.Count;

    private static ValueTask<T> Done<T>(T value) => new(value);

    private sealed class Binding(InMemorySession host, WriterBindingId? writer) : IGameSession
    {
        public WriterBindingId? Writer { get; } = writer;
        public ValueTask<JoinResult> JoinAsync(JoinRequest request, CancellationToken cancellationToken = default) => host.JoinAsync(request, cancellationToken);
        public ValueTask<SubmitResult> SubmitAsync(CommandEnvelope envelope, CancellationToken cancellationToken = default) =>
            host.SubmitCore(envelope ?? throw new ArgumentNullException(nameof(envelope)), this, cancellationToken);
        public ValueTask<QueryResult> QueryAsync(QueryEnvelope envelope, CancellationToken cancellationToken = default) => host.QueryAsync(envelope, cancellationToken);
        public ValueTask<SubscribeResult> SubscribeAsync(Option<Cursor> afterCursor, CancellationToken cancellationToken = default) => host.SubscribeCore(afterCursor, Writer, cancellationToken);
    }

    private sealed class Handle(InMemorySession owner, int? capacity) : SubscriptionHandle
    {
        private readonly Channel<StreamItem> _channel = Channel.CreateUnbounded<StreamItem>(new() { SingleReader = true });
        private int _reading;
        private bool _closed;

        private int _pending;

        public void Push(StreamItem item)
        {
            if (_closed) return;
            if (capacity is { } limit && Volatile.Read(ref _pending) >= limit)
            {
                // Never a silent drop: one terminal End(ResyncRequired), nothing after it; the host forgets this subscription.
                owner._live.Remove(this);
                Complete(new StreamItem.EndCase(StreamEndReason.ResyncRequired));
                return;
            }
            Interlocked.Increment(ref _pending);
            _channel.Writer.TryWrite(item);
        }
        public void Complete(StreamItem.EndCase end)
        {
            if (_closed) return;
            _channel.Writer.TryWrite(end); _channel.Writer.TryComplete(); _closed = true;
        }
        private void Unregister()
        {
            owner._live.Remove(this);
            _closed = true; _channel.Writer.TryComplete(); // local abort/dispose: no End is delivered
        }

        public override async IAsyncEnumerable<StreamItem> ReadAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            if (Interlocked.Exchange(ref _reading, 1) != 0) throw new InvalidOperationException("A subscription has exactly one reader.");
            try
            {
                while (await _channel.Reader.WaitToReadAsync(cancellationToken))
                    while (_channel.Reader.TryRead(out var item))
                    {
                        Interlocked.Decrement(ref _pending);
                        yield return item;
                        if (item is StreamItem.EndCase) yield break;
                    }
            }
            finally { Unregister(); } // any end of the one enumeration (End, break, dispose, cancel) deregisters
        }

        public override ValueTask DisposeAsync() { Unregister(); return ValueTask.CompletedTask; }
    }
}

/// <summary>Test-local capture of <see cref="InMemorySession"/>; it deliberately is no product save format.</summary>
public sealed record SessionSave(MatchId MatchId, SeatId SeatId, RuntimeEpochId RuntimeEpoch, EpochId StreamEpoch,
    ulong StateVersion, ulong NextClientSeq, Seq<ReceiptLogEntry> Receipts);

/// <summary>Local closed restore result of the fake (not a HostRestoreResult).</summary>
public abstract record SessionRestoreResult
{
    private protected SessionRestoreResult() { }
    public sealed record Restored(InMemorySession Session) : SessionRestoreResult;
    public sealed record Invalid(Seq<ValidationIssue> Issues) : SessionRestoreResult;
}
