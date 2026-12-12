using System.Runtime.CompilerServices;
using System.Threading.Channels;
using Goblin.Contracts;

namespace Goblin.Testing;

/// <summary>
/// Single-seat, single-epoch in-memory <see cref="IGameSession"/> for scripted contract-boundary tests
/// (C1-RUNTIME submit stages 2-6 and 8-9, query cut, subscribe barrier). Not supported on purpose: join,
/// writer/authorization binding beyond match/seat, deadline commits (stage 7), restore and epoch change.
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
    private ulong _nextClientSeq;
    private ulong _position;

    public InMemorySession(MatchId match, SeatId seat, RuntimeEpochId runtimeEpoch, EpochId streamEpoch, ScriptedRules rules,
        ulong stateVersion = 0, ulong nextClientSeq = 1)
    {
        _match = match; _seat = seat; _runtimeEpoch = runtimeEpoch; _streamEpoch = streamEpoch;
        _rules = rules; StateVersion = stateVersion; _nextClientSeq = nextClientSeq;
    }

    /// <summary>
    /// Local test cut of this fake (not a RuntimeSave and not a wire type): state version, next client seq and every stored
    /// receipt with its unchanged original request, ordered by client seq. Capturing changes nothing and consumes nothing.
    /// </summary>
    public SessionSave Capture() => new(_match, _seat, _runtimeEpoch, _streamEpoch, StateVersion, _nextClientSeq,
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

    /// <summary>Simple host pause/release: bumps the runtime revision only, never the state version.</summary>
    public void SetPaused(bool paused)
    {
        if (Paused == paused) return;
        Paused = paused; RuntimeRevision++;
        foreach (var handle in _live.ToArray()) handle.Push(new StreamItem.RuntimeCase(Status)); // volatile live item
    }

    public RuntimeStatus Status => new(Stamp, StateVersion, Paused, Seq<AgentRuntimeStatus>.Empty);

    public ValueTask<JoinResult> JoinAsync(JoinRequest request, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("InMemorySession does not implement Join in this tranche.");

    public ValueTask<SubmitResult> SubmitAsync(CommandEnvelope envelope, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        cancellationToken.ThrowIfCancellationRequested();
        // Stage 2: bound match and seat. Unavailable match carries no seq data.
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
                var from = StateVersion;
                StateVersion++; _position++;
                var update = new ViewUpdate(Cursor, from, StateVersion, _rules.ViewAfter(StateVersion), _rules.ViewHash, Seq<PlayerEvent>.Empty);
                _updates.Add(update);
                foreach (var handle in _live.ToArray()) handle.Push(new StreamItem.UpdateCase(update));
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
    public ValueTask<SubscribeResult> SubscribeAsync(Option<Cursor> afterCursor, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (Unavailable) return Done<SubscribeResult>(new SubscribeResult.MatchUnavailableCase());
        var cut = Cursor;
        var handle = new Handle(this);
        if (afterCursor is Option<Cursor>.SomeCase some && some.Value.Epoch == _streamEpoch && some.Value.Position <= cut.Position)
        {
            foreach (var u in _updates.Where(u => u.Cursor.Position > some.Value.Position && u.Cursor.Position <= cut.Position))
                handle.Push(new StreamItem.UpdateCase(u));
        }
        else
        {
            handle.Push(new StreamItem.SnapshotCase(new Snapshot(cut, _rules.ViewAfter(StateVersion), _rules.ViewHash,
                Option<ClockSample>.None, Option<WriterResumeInfo>.None, Seq<SessionStatus>.Empty, Status)));
        }
        handle.Push(new StreamItem.SynchronizedCase(cut, Status, Option<ClockSample>.None));
        _live.Add(handle);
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

    private sealed class Handle(InMemorySession owner) : SubscriptionHandle
    {
        private readonly Channel<StreamItem> _channel = Channel.CreateUnbounded<StreamItem>(new() { SingleReader = true });
        private int _reading;
        private bool _closed;

        public void Push(StreamItem item) { if (!_closed) _channel.Writer.TryWrite(item); }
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
