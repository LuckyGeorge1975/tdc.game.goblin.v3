using Goblin.Contracts;

namespace Goblin.Runtime;

/// <summary>Authoritative in-process match for trusted open-profile, human-only composition.</summary>
public sealed partial class LocalMatch : HostHandle, IDisposable
{
    private static readonly VersionId ContractVersion = new(ContractBaseline.ContractVersion);
    private static readonly Option<ClockSample> NoClock = Option<ClockSample>.None;
    private const int ReplayCapacity = 64;
    private const int SubscriberCapacity = ReplayCapacity + 2;

    private readonly object gate = new();
    private readonly RuntimeStamp stamp = new(new RuntimeEpochId(Guid.NewGuid()), 0);
    private readonly IRulesEngine rules;
    private readonly IViewProjector projector;
    private readonly Func<PlayerView, Digest> hashView;
    private readonly StartSnapshot start;
    private readonly RngStart rng;
    private readonly RequestLimits limits;
    private readonly Seat[] seats;
    private MatchState state;
    private bool closed;

    private LocalMatch(IRulesEngine rules, IViewProjector projector, Func<PlayerView, Digest> hashView,
        StartSnapshot start, RngStart rng, RequestLimits limits, MatchState state)
    {
        this.rules = rules;
        this.projector = projector;
        this.hashView = hashView;
        this.start = start;
        this.rng = rng;
        this.limits = limits;
        this.state = state;
        seats = start.Mission.Seats.OrderBy(seat => seat.Id.Value, StringComparer.Ordinal)
            .Select(seat => new Seat(seat.Id)).ToArray();
    }

    public MatchId MatchId { get; } = new(Guid.NewGuid());

    public static HostStartResult Start(IRulesEngine rules, IViewProjector projector, Func<PlayerView, Digest> hashView,
        StartSnapshot start, RngStart rng, RequestLimits limits)
    {
        try
        {
            if (RequestSize.Exceeds(start, limits, host: true) || RequestSize.Exceeds(rng, limits, host: true))
                return new HostStartResult.RefusedCase(HostControlRefusalCode.HostLimitExceeded);
        }
        catch (ContractValidationException ex)
        {
            return Invalid(limits, new Seq<ValidationIssue>([ex.Issue]));
        }
        catch (Exception ex) when (RequestSize.IsInvalidShape(ex))
        {
            return Invalid(limits, new Seq<ValidationIssue>([
                new(ValidationCode.InvalidValue, Seq<PathPart>.Empty, Option<IdText>.None, Option<RuleRef>.None)
            ]));
        }

        if (start.Profile.Clock is ClockPolicy.PerActivationCase)
            return Invalid(limits, new Seq<ValidationIssue>([
                new(ValidationCode.UnsupportedProfile, new([new PathPart.FieldCase("profile"), new PathPart.FieldCase("clock")]),
                    Option<IdText>.None, Option<RuleRef>.None)
            ]));

        var result = rules.CreateMatch(start, rng);
        if (result is StartResult.StartRejectedCase invalid)
            return Invalid(limits, invalid.Issues);

        var created = (StartResult.CreatedCase)result;
        var match = new LocalMatch(rules, projector, hashView, start, rng, limits, created.State);
        return new HostStartResult.CreatedCase(match, match.Status);
    }

    private static HostStartResult Invalid(RequestLimits limits, Seq<ValidationIssue> issues) =>
        issues.Count > limits.MaximumValidationIssues
            ? new HostStartResult.RefusedCase(HostControlRefusalCode.HostLimitExceeded)
            : new HostStartResult.InvalidCase(issues);

    /// <summary>Called by the trusted local owner to grant one seat context.</summary>
    public IGameSession BindSeat(SeatId id)
    {
        lock (gate)
        {
            ObjectDisposedException.ThrowIf(closed, this);
            return new Session(this, seats.Single(seat => seat.Id == id));
        }
    }

    /// <summary>Creates a new match from the same validated inputs and retires this match.</summary>
    public HostStartResult Restart()
    {
        lock (gate)
        {
            if (closed)
                return new HostStartResult.RefusedCase(HostControlRefusalCode.MatchUnavailable);

            var result = Start(rules, projector, hashView, start, rng, limits);
            if (result is HostStartResult.CreatedCase)
                Close(StreamEndReason.MatchUnavailable);
            return result;
        }
    }

    public void Dispose()
    {
        lock (gate)
            Close(StreamEndReason.Disposed);
    }

    private void Close(StreamEndReason reason)
    {
        closed = true;
        foreach (var seat in seats)
            foreach (var subscriber in seat.Subscribers.ToArray())
                subscriber.End(reason);
    }

    private ulong Version => rules.Summarize(state).StateVersion;
    private RuntimeStatus Status => new(stamp, Version, false, Seq<AgentRuntimeStatus>.Empty);

    private sealed class Seat(SeatId id)
    {
        public SeatId Id { get; } = id;
        public Cursor Cursor { get; set; } = new(new EpochId(Guid.NewGuid()), 0);
        public WriterBindingId? Writer { get; set; }
        public bool Connected { get; set; }
        public ulong NextSequence { get; set; } = 1;
        public Dictionary<ulong, ReceiptLogEntry> Receipts { get; } = [];
        public Queue<(ulong Position, StreamItem Item)> Replay { get; } = [];
        public List<Subscription> Subscribers { get; } = [];
        public SessionStatus Status => new(Id, Connected ? SeatConnection.Connected : SeatConnection.Disconnected,
            Writer is null ? WriterStatus.ReadOnly : WriterStatus.ActiveWriter);

        public void Publish(StreamItem item)
        {
            Replay.Enqueue((Cursor.Position, item));
            if (Replay.Count > ReplayCapacity)
                Replay.Dequeue();
            foreach (var subscriber in Subscribers.ToArray())
                subscriber.Push(item);
        }
    }

    private static SessionStatus ProjectStatus(SessionStatus status, Seat seat, WriterBindingId? writer) =>
        status.SeatId != seat.Id ? status : status with
        {
            Writer = writer is null ? WriterStatus.ReadOnly
                : writer == seat.Writer ? WriterStatus.ActiveWriter : WriterStatus.Replaced
        };

    private Snapshot SnapshotFor(Seat seat, WriterBindingId? writer)
    {
        var view = projector.Project(state, MatchId, seat.Id);
        var resume = Option<WriterResumeInfo>.None;
        if (writer is { } binding && seat.Writer == writer)
        {
            var last = seat.NextSequence == 1 ? Option<SubmitReceipt>.None :
                Option<SubmitReceipt>.Some(seat.Receipts[seat.NextSequence - 1].Receipt);
            resume = Option<WriterResumeInfo>.Some(new(binding, seat.NextSequence, last, stamp.Epoch));
        }

        return new(seat.Cursor, view, hashView(view), NoClock, resume,
            new(seats.Select(entry => ProjectStatus(entry.Status, seat, writer))), Status);
    }

    private void PublishStatus(Seat changed)
    {
        foreach (var recipient in seats)
        {
            recipient.Cursor = recipient.Cursor with { Position = checked(recipient.Cursor.Position + 1) };
            recipient.Publish(new StreamItem.StatusCase(new(recipient.Cursor, changed.Status)));
        }
    }

    private Cursor Commit(Seat actor, RuleStep step)
    {
        var updates = seats.Select(seat =>
        {
            var projected = projector.Filter(state, step, MatchId, seat.Id);
            var cursor = seat.Cursor with { Position = checked(seat.Cursor.Position + 1) };
            return new ViewUpdate(cursor, projected.FromVersion, projected.ToVersion, projected.ViewAfter,
                projected.ViewHash, projected.Events);
        }).ToArray();

        state = step.Next;
        for (var index = 0; index < seats.Length; index++)
        {
            seats[index].Cursor = updates[index].Cursor;
            seats[index].Publish(new StreamItem.UpdateCase(updates[index]));
        }

        return actor.Cursor;
    }
}
