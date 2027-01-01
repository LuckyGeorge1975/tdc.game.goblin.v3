using Goblin.Contracts;

namespace Goblin.Client.Tests;

internal static class GameFlowExtensions
{
    /// <summary>Delivers an item of the current subscription.</summary>
    public static void Apply(this Core.GameFlow flow, StreamItem item) => flow.Apply(flow.Subscription, item);
}

/// <summary>Scripted session without rules: records requests and returns what the test queued.</summary>
internal sealed class FakeSession : IGameSession
{
    public static readonly MatchId Match = new(new Guid("00000000-0000-4000-8000-000000000001"));
    public static readonly SeatId Seat = new("a");
    public static readonly UnitId Tank = new("tank-a");
    public static readonly UnitId Enemy = new("tank-b");
    public static readonly RuntimeEpochId Runtime = new(new Guid("00000000-0000-4000-8000-000000001001"));
    public static readonly RuntimeEpochId Runtime2 = new(new Guid("00000000-0000-4000-8000-000000001002"));
    public static readonly EpochId Stream = new(new Guid("00000000-0000-4000-8000-000000002001"));

    public List<CommandEnvelope> Submitted { get; } = [];
    public List<QueryEnvelope> Queried { get; } = [];
    public Snapshot Joined { get; set; } = Snapshot(7);
    public Func<CommandEnvelope, Task<SubmitResult>> OnSubmit { get; set; } =
        envelope => Task.FromResult(Accepted(envelope));
    public Func<QueryEnvelope, Task<QueryResult>> OnQuery { get; set; } =
        envelope => Task.FromResult(Legal(envelope));

    public ValueTask<JoinResult> JoinAsync(JoinRequest request, CancellationToken cancellationToken = default) =>
        new(new JoinResult.JoinedCase(Joined, request.ContractVersion));

    public ValueTask<SubmitResult> SubmitAsync(CommandEnvelope envelope, CancellationToken cancellationToken = default)
    {
        Submitted.Add(envelope);
        return new(OnSubmit(envelope));
    }

    public ValueTask<QueryResult> QueryAsync(QueryEnvelope envelope, CancellationToken cancellationToken = default)
    {
        Queried.Add(envelope);
        return new(OnQuery(envelope));
    }

    public ValueTask<SubscribeResult> SubscribeAsync(Option<Cursor> afterCursor, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException();

    public static SubmitResult Accepted(CommandEnvelope envelope) => new SubmitResult.ReceiptCase(new SubmitReceipt.AcceptedCase(
        Ref(envelope), envelope.ExpectedStateVersion + 1, new Cursor(Stream, 1)));

    public static ReceiptRef Ref(CommandEnvelope envelope) =>
        new(envelope.MatchId, envelope.RuntimeEpoch, envelope.SeatId, envelope.ClientSeq);

    public static Rejection Reject(RuleFailureCode code) => new(code, Option<RuleRef>.None, new FailureDetails.NoneCase());

    public static QueryResult Legal(QueryEnvelope envelope)
    {
        QueryPayload payload = envelope.Query is Query.ValidateMoveCase move
            ? new QueryPayload.MovementLegalityCase(new MovementLegality.LegalCase(
                new PathPreview(move.Path, 1, move.Path[^1], new MovementStop.ChosenEndCase(), Seq<TerrainRiskPreview>.Empty)))
            : new QueryPayload.AttackLegalityCase(new AttackLegality.LegalCase(new AttackPreview(Seq<AttackPreviewTarget>.Empty)));
        return new QueryResult.SuccessCase(envelope.StateVersion, Hash(envelope.StateVersion), payload, envelope.Runtime);
    }

    public static Digest Hash(ulong version) => new(version.ToString("x64"));

    public static RuntimeStatus Status(ulong version, ulong revision = 0, bool paused = false, RuntimeEpochId? epoch = null) =>
        new(new RuntimeStamp(epoch ?? Runtime, revision), version, paused, Seq<AgentRuntimeStatus>.Empty);

    public static PlayerView View(ulong version, Phase phase = Phase.Movement) => new(Match, Seat, version, new ProfileId("p"),
        new TurnState.RunningCase(new TurnStamp(Seat, phase, 1, 1)), Seq<TerrainCell>.Empty,
        new Seq<UnitView>([Unit(Tank, Seat), Unit(Enemy, new SeatId("b"))]),
        Seq<WreckView>.Empty, Seq<WaveView>.Empty, new Fact<Option<TurnLimitView>>.UnknownCase(),
        new GoalView(new Fact<GoalDefinition>.UnknownCase(), new Fact<GoalProgress>.UnknownCase()), Seq<RuinView>.Empty);

    public static Snapshot Snapshot(ulong version, ulong nextSeq = 3, RuntimeEpochId? epoch = null) => new(
        new Cursor(Stream, 0), View(version), Hash(version), Option<ClockSample>.None,
        Option<WriterResumeInfo>.Some(new WriterResumeInfo(new WriterBindingId(new Guid("00000000-0000-4000-8000-000000003001")),
            nextSeq, Option<SubmitReceipt>.None, epoch ?? Runtime)),
        Seq<SessionStatus>.Empty, Status(version, epoch: epoch));

    public static StreamItem Synchronized(ulong version, ulong revision = 0, RuntimeEpochId? epoch = null) =>
        new StreamItem.SynchronizedCase(new Cursor(Stream, 0), Status(version, revision, epoch: epoch), Option<ClockSample>.None);

    public static StreamItem Update(ulong from, Phase phase = Phase.Movement) => new StreamItem.UpdateCase(new ViewUpdate(
        new Cursor(Stream, from), from, from + 1, View(from + 1, phase), Hash(from + 1), Seq<PlayerEvent>.Empty));

    private static UnitView Unit(UnitId id, SeatId owner) => new(id, Unknown<UnitTypeId>(), new Fact<SeatId>.KnownCase(owner),
        Unknown<UnitLocation>(), Unknown<UnitCondition>(), Unknown<Seq<WeaponUse>>(), Unknown<TransportTiming>(), Unknown<uint>(),
        Unknown<UnitActivity>(), Unknown<Seq<MovementUse>>(), Unknown<EngineeringUse>(), Unknown<UnitStatsView>(), Unknown<CarrierUse>());

    private static Fact<T> Unknown<T>() => new Fact<T>.UnknownCase();
}
