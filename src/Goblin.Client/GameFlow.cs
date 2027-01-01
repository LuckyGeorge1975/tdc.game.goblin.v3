using Goblin.Contracts;

namespace Goblin.Client.Core;

/// <summary>
/// Presentation state of one seat: select, preview, confirm. Legality comes only from the session.
/// Not thread-safe: call every member, including <see cref="Apply"/>, on the same UI context.
/// </summary>
public sealed class GameFlow(IGameSession session, MatchId match, SeatId seat)
{
    private Cursor? _cursor;
    private Digest _viewHash;
    private RuntimeStatus? _runtime;
    private ulong _nextClientSeq;
    private ulong _awaitedVersion;
    private int _generation; // invalidates query answers that belong to an earlier selection or view
    private bool _writer;
    private bool _rejoinRequired;
    private bool _synchronized; // the subscribe barrier has been seen for the current snapshot
    private RuntimeStatus? _aheadRuntime; // waits for the view update of its state version
    private RuntimeStamp? _awaitedRuntime;
    private int? _queryGeneration;
    private CommandEnvelope? _unresolved;

    public PlayerView? View { get; private set; }
    public UnitId? SelectedUnit { get; private set; }
    public ActionPreview? Preview { get; private set; }
    public Notice? Notice { get; private set; }
    public bool IsSubmitting { get; private set; }
    public bool IsJoining { get; private set; }
    public bool IsPaused => _runtime?.Paused ?? false;
    public bool CanRetry => _unresolved is not null && !IsSubmitting && !IsJoining
        && _synchronized && !_rejoinRequired;

    /// <summary>
    /// Changes when a join invalidates the previous stream or a new subscription begins. Pass the value
    /// returned by <see cref="BeginSubscription"/> with each item of that subscription.
    /// </summary>
    public int Subscription { get; private set; }

    public bool CanAct => CanQuery && _queryGeneration != _generation;

    // A newer preview may supersede a pending one, so a pending query only blocks execution.
    private bool CanQuery => _writer && !_rejoinRequired && !IsSubmitting && !IsJoining && !IsPaused
        && _synchronized && _aheadRuntime is null && !AwaitsRuntime
        && _unresolved is null && View is { } view && view.StateVersion >= _awaitedVersion
        && view.Turn is TurnState.RunningCase running && running.Stamp.ActiveSeat == seat;

    private bool AwaitsRuntime => _awaitedRuntime is { } awaited
        && (awaited.Epoch != _runtime!.Stamp.Epoch || awaited.Revision > _runtime.Stamp.Revision);

    /// <summary>What an end-phase button has to be labelled with; null while the phase cannot be ended.</summary>
    public PhaseEndOffer? PhaseEnd => CanAct && View!.Turn is TurnState.RunningCase running
        ? new PhaseEndOffer(running.Stamp, _runtime!.Stamp, View.StateVersion, _viewHash) : null;

    public bool CanConfirm => CanAct && Preview is { IsLegal: true };

    public async Task JoinAsync(CancellationToken cancellationToken = default)
    {
        if (IsJoining || IsSubmitting) return;
        IsJoining = true;
        DropPreview();
        try
        {
            var request = new JoinRequest(match, seat, new VersionId(ContractBaseline.ContractVersion), new JoinMode.WriterCase());
            switch (await session.JoinAsync(request, cancellationToken))
            {
                case JoinResult.JoinedCase joined:
                    _synchronized = false;
                    Subscription++;
                    ApplySnapshot(joined.Snapshot, isJoin: true);
                    break;
                case JoinResult.RequestRefusedCase refused:
                    Notice = new Notice.Refused(refused.Code);
                    break;
                default:
                    Notice = new Notice.MatchUnavailable();
                    break;
            }
        }
        finally { IsJoining = false; }
    }

    /// <summary>Invalidates the previous stream and waits for the new subscription barrier.</summary>
    public int BeginSubscription()
    {
        if (View is null || IsJoining)
            throw new InvalidOperationException("Join before starting a subscription.");
        InvalidateSubscription();
        return Subscription;
    }

    private void InvalidateSubscription()
    {
        _synchronized = false;
        DropPreview();
        Subscription++;
    }

    public void Apply(int subscription, StreamItem item)
    {
        if (subscription != Subscription) return;
        switch (item)
        {
            case StreamItem.SnapshotCase snapshot:
                ApplySnapshot(snapshot.Snapshot);
                break;
            case StreamItem.UpdateCase { Update: var update } when View is not null && update.Cursor.Epoch == _cursor?.Epoch:
                TrackCursor(update.Cursor);
                if (update.ToVersion <= View.StateVersion) break;
                if (update.FromVersion > View.StateVersion) RequireRejoin();
                else ReplaceView(update.ViewAfter, update.ViewHash);
                break;
            case StreamItem.RuntimeCase runtime:
                ApplyRuntime(runtime.Status);
                break;
            case StreamItem.SynchronizedCase barrier when View is not null && barrier.Cursor.Epoch == _cursor?.Epoch
                && barrier.Runtime.Stamp.Epoch == _runtime!.Stamp.Epoch:
                TrackCursor(barrier.Cursor);
                _synchronized = true;
                ApplyRuntime(barrier.Runtime);
                break;
            case StreamItem.StatusCase(var update) when _cursor is { } cursor && update.Cursor.Epoch == cursor.Epoch
                && update.Cursor.Position >= cursor.Position:
                TrackCursor(update.Cursor);
                if (update.Status.SeatId == seat && update.Status.Writer == WriterStatus.Replaced)
                    ReplaceWriter();
                break;
            case StreamItem.EndCase { Reason: StreamEndReason.ResyncRequired or StreamEndReason.TransportLost }:
                InvalidateSubscription();
                break;
            case StreamItem.EndCase:
                RequireRejoin();
                break;
        }
    }

    public void Select(UnitId unitId)
    {
        if (View is null || !IsOwnUnit(View, unitId)) return;
        SelectedUnit = unitId;
        Notice = null;
        DropPreview();
    }

    /// <summary>Discards only what has not been confirmed: first the preview, then the selection.</summary>
    public void Cancel()
    {
        if (Preview is null) SelectedUnit = null;
        Notice = null;
        DropPreview();
    }

    public Task PreviewMoveAsync(Seq<Hex> path, CancellationToken cancellationToken = default)
    {
        if (SelectedUnit is not { } unit) return Task.CompletedTask;
        var command = new Command.MoveCase(unit, path);
        return PreviewAsync(new Query.ValidateMoveCase(unit, path), payload =>
            payload is QueryPayload.MovementLegalityCase movement ? new ActionPreview.Move(command, movement.Result) : null,
            cancellationToken);
    }

    public Task PreviewShotAsync(AbilityId ability, UnitId target, CancellationToken cancellationToken = default)
    {
        if (SelectedUnit is not { } unit) return Task.CompletedTask;
        var command = new Command.AttackCase(
            new Seq<Contribution>([new Contribution(unit, ability, new FireMethod.DirectCase())]),
            new TargetRef.UnitCase(target));
        return PreviewAsync(new Query.ValidateAttackCase(command.Contributions, command.Target), payload =>
            payload is QueryPayload.AttackLegalityCase attack ? new ActionPreview.Attack(command, attack.Result) : null,
            cancellationToken);
    }

    /// <summary>Sends the preview the user actually saw; an outdated or repeated confirmation does nothing.</summary>
    public Task ConfirmAsync(ActionPreview shown, CancellationToken cancellationToken = default) =>
        CanConfirm && ReferenceEquals(shown, Preview) ? SubmitNewAsync(shown.Command, cancellationToken) : Task.CompletedTask;

    /// <summary><paramref name="shown"/> is the offer the button was labelled with, so a late click cannot end a later phase.</summary>
    public Task EndPhaseAsync(PhaseEndOffer shown, CancellationToken cancellationToken = default) =>
        PhaseEnd == shown
            ? SubmitNewAsync(new Command.EndPhaseCase(), cancellationToken) : Task.CompletedTask;

    /// <summary>Repeats an unanswered request unchanged, so the host applies it at most once.</summary>
    public Task RetryAsync(CancellationToken cancellationToken = default) =>
        CanRetry ? SendAsync(_unresolved!, isRetry: true, cancellationToken) : Task.CompletedTask;

    private async Task PreviewAsync(Query query, Func<QueryPayload, ActionPreview?> read, CancellationToken cancellationToken)
    {
        DropPreview();
        if (!CanQuery) return;
        Notice = null;
        var generation = _generation;
        var envelope = new QueryEnvelope(match, seat, View!.StateVersion, _runtime!.Stamp, query);
        QueryResult result;
        _queryGeneration = generation;
        try { result = await session.QueryAsync(envelope, cancellationToken); }
        finally
        {
            if (_queryGeneration == generation) _queryGeneration = null;
        }
        // Runtime locks hold even if the selection moved on while the query was pending.
        if (envelope.Runtime.Epoch == _runtime!.Stamp.Epoch)
        {
            if (result is QueryResult.StaleRuntimeCase outrun) AwaitRuntime(outrun.Actual);
            if (result is QueryResult.RequestRefusedCase { Code: RequestRefusalCode.MatchPaused }) AwaitRelease(envelope.Runtime);
        }
        if (generation != _generation) return;
        switch (result)
        {
            case QueryResult.SuccessCase success when success.StateVersion == envelope.StateVersion
                && success.Runtime == envelope.Runtime && success.ViewHash == _viewHash:
                Preview = read(success.Payload);
                break;
            case QueryResult.StaleQueryCase stale:
                _awaitedVersion = Math.Max(_awaitedVersion, stale.Actual);
                Notice = new Notice.Outdated();
                break;
            case QueryResult.RejectedCase rejected:
                Notice = new Notice.Rejected(rejected.Rejection);
                break;
            case QueryResult.RequestRefusedCase refused:
                Refuse(refused.Code);
                break;
            case QueryResult.MatchUnavailableCase:
                _rejoinRequired = true;
                Notice = new Notice.MatchUnavailable();
                break;
            default:
                Notice = new Notice.Outdated();
                break;
        }
    }

    // Releasing a pause raises the revision, so the refused request's stamp is no longer enough.
    private void AwaitRelease(RuntimeStamp refused) => AwaitRuntime(new RuntimeStamp(refused.Epoch, refused.Revision + 1));

    // Overlapping answers arrive in any order, so the lock only ever gets stricter.
    private void AwaitRuntime(RuntimeStamp stamp)
    {
        if (_awaitedRuntime is { } awaited && (awaited.Epoch != _runtime!.Stamp.Epoch
            || (awaited.Epoch == stamp.Epoch && awaited.Revision >= stamp.Revision))) return;
        _awaitedRuntime = stamp;
    }

    private Task SubmitNewAsync(Command command, CancellationToken cancellationToken) => SendAsync(
        new CommandEnvelope(match, _runtime!.Stamp.Epoch, seat, _nextClientSeq, View!.StateVersion, command),
        isRetry: false, cancellationToken);

    private async Task SendAsync(CommandEnvelope envelope, bool isRetry, CancellationToken cancellationToken)
    {
        var sentAt = _runtime!.Stamp;
        IsSubmitting = true;
        _unresolved = envelope;
        Notice = null;
        DropPreview();
        try
        {
            var result = await session.SubmitAsync(envelope, cancellationToken);
            // A snapshot of a new host history may have discarded the request while it was in flight.
            if (!ReferenceEquals(_unresolved, envelope)) return;
            if (result is SubmitResult.RequestRefusedCase { Code: RequestRefusalCode.MatchPaused }) AwaitRelease(sentAt);
            Complete(envelope, result, isRetry);
        }
        catch (Exception) // transport abort or cancellation: the host may or may not have applied the command
        {
            if (ReferenceEquals(_unresolved, envelope)) Notice = new Notice.SubmitUnclear();
        }
        finally { IsSubmitting = false; }
    }

    private void Complete(CommandEnvelope envelope, SubmitResult result, bool isRetry)
    {
        // A retry refused before the host searched its receipts says nothing about the first attempt.
        var stillUnclear = isRetry && result is SubmitResult.MatchUnavailableCase
            or SubmitResult.RequestRefusedCase { Code: not (RequestRefusalCode.HistoryChanged or RequestRefusalCode.MatchPaused) };
        if (!stillUnclear) _unresolved = null;
        switch (result)
        {
            case SubmitResult.ReceiptCase { Receipt: var receipt }:
                _nextClientSeq = Math.Max(_nextClientSeq, envelope.ClientSeq + 1);
                switch (receipt)
                {
                    case SubmitReceipt.AcceptedCase accepted:
                        _awaitedVersion = Math.Max(_awaitedVersion, accepted.StateVersion);
                        break;
                    case SubmitReceipt.RejectedCase rejected:
                        Notice = new Notice.Rejected(rejected.Rejection);
                        break;
                    case SubmitReceipt.StaleCase stale:
                        _awaitedVersion = Math.Max(_awaitedVersion, stale.Actual);
                        Notice = new Notice.Outdated();
                        break;
                }
                break;
            case SubmitResult.RequestRefusedCase refused:
                Refuse(refused.Code);
                break;
            case SubmitResult.MatchUnavailableCase:
                _rejoinRequired = true;
                Notice = new Notice.MatchUnavailable();
                break;
            default: // Conflict or OutOfOrder: the local sequence is wrong, only a join can repair it
                RequireRejoin();
                break;
        }
    }

    private void Refuse(RequestRefusalCode code)
    {
        Notice = new Notice.Refused(code);
        if (code == RequestRefusalCode.WriterReplaced) _writer = false;
        else if (code is not (RequestRefusalCode.MatchPaused or RequestRefusalCode.RequestLimitExceeded)) _rejoinRequired = true;
    }

    private void RequireRejoin()
    {
        _rejoinRequired = true;
        Notice = new Notice.RejoinRequired();
        DropPreview();
    }

    private void TrackCursor(Cursor cursor)
    {
        if (_cursor is { } current && cursor.Position > current.Position) _cursor = cursor;
    }

    private void ReplaceWriter()
    {
        _writer = false;
        _rejoinRequired = true;
        DropPreview();
        Notice = new Notice.Refused(RequestRefusalCode.WriterReplaced);
    }

    private void ApplySnapshot(Snapshot snapshot, bool isJoin = false)
    {
        var stamp = snapshot.Runtime.Stamp;
        var sameHistory = _runtime?.Stamp.Epoch == stamp.Epoch;
        if (sameHistory && (stamp.Revision < _runtime!.Stamp.Revision || snapshot.View.StateVersion < View!.StateVersion
            || (_cursor is { } cursor && snapshot.Cursor.Epoch == cursor.Epoch && snapshot.Cursor.Position < cursor.Position))) return;

        if (isJoin)
        {
            _rejoinRequired = false;
            Notice = null;
            _writer = snapshot.WriterResume is Option<WriterResumeInfo>.SomeCase;
        }

        if (!sameHistory)
        {
            if (_unresolved is not null) Notice = new Notice.IntentLost();
            _unresolved = null;
            _awaitedVersion = 0;
            _awaitedRuntime = null;
            _nextClientSeq = 0;
        }
        if (snapshot.WriterResume is Option<WriterResumeInfo>.SomeCase resume)
            _nextClientSeq = Math.Max(_nextClientSeq, resume.Value.NextClientSeq);

        if (snapshot.SessionStatus.Any(status => status.SeatId == seat && status.Writer == WriterStatus.Replaced))
            ReplaceWriter();

        _cursor = snapshot.Cursor;
        _synchronized = false;
        _aheadRuntime = null;
        _runtime = snapshot.Runtime;
        DropPreview();
        ReplaceView(snapshot.View, snapshot.ViewHash);
    }

    private void ApplyRuntime(RuntimeStatus status)
    {
        var current = _runtime?.Stamp;
        // A foreign epoch is only accepted from a snapshot, never from a late live item.
        if (current is null || status.Stamp.Epoch != current.Epoch || status.Stamp.Revision < current.Revision
            || status.StateVersion < View!.StateVersion)
            return;
        if (status.StateVersion > View.StateVersion)
        {
            if (_aheadRuntime is null || status.Stamp.Revision >= _aheadRuntime.Stamp.Revision) _aheadRuntime = status;
            DropPreview();
            return;
        }
        _runtime = status;
        if (status.Stamp != current || status.Paused) DropPreview();
    }

    private void ReplaceView(PlayerView view, Digest viewHash)
    {
        if (View is not null && (View.StateVersion != view.StateVersion || _viewHash != viewHash))
        {
            DropPreview();
            if (Notice is Notice.Rejected) Notice = null;
        }
        View = view;
        _viewHash = viewHash;
        if (SelectedUnit is { } selected && !IsOwnUnit(view, selected)) SelectedUnit = null;
        if (_aheadRuntime is { } ahead && ahead.StateVersion <= view.StateVersion)
        {
            _aheadRuntime = null;
            ApplyRuntime(ahead);
        }
    }

    private bool IsOwnUnit(PlayerView view, UnitId unitId) =>
        view.Units.Any(unit => unit.Id == unitId && unit.Owner is Fact<SeatId>.KnownCase owner && owner.Value == seat);

    private void DropPreview()
    {
        Preview = null;
        _generation++;
    }
}
