using Goblin.Contracts;
using Goblin.Testing;

namespace Goblin.Testing.Tests;

internal sealed class SessionFixture
{
    public static readonly MatchId Match = new(new Guid("00000000-0000-4000-8000-000000000001"));
    public static readonly SeatId Seat = new("a");
    public static readonly RuntimeEpochId Runtime = new(new Guid("00000000-0000-4000-8000-000000001001"));
    public static readonly EpochId StreamEpoch = new(new Guid("00000000-0000-4000-8000-000000002001"));
    public static readonly RuntimeEpochId Runtime2 = new(new Guid("00000000-0000-4000-8000-000000001002"));
    public static readonly RuntimeEpochId Runtime3 = new(new Guid("00000000-0000-4000-8000-000000001003"));
    public static readonly EpochId Stream2 = new(new Guid("00000000-0000-4000-8000-000000002002"));
    public static readonly EpochId Stream3 = new(new Guid("00000000-0000-4000-8000-000000002003"));
    public static readonly RuntimeEpochId OtherRuntime = new(new Guid("00000000-0000-4000-8000-000000001099"));

    public ScriptedRules Rules { get; } = new();
    public InMemorySession Session { get; }

    public SessionFixture(ulong version = 7, ulong nextSeq = 8)
    {
        Session = new InMemorySession(Match, Seat, Runtime, StreamEpoch, Rules, version, nextSeq);
        Rules.ViewAfterScript = View;
        Rules.ViewHash = new(new string('a', 64));
        Rules.QueryAnswer = _ => new QueryPayload.MovementLegalityCase(new MovementLegality.IllegalCase(Reject(RuleFailureCode.PathUnavailable)));
    }

    public static ScriptedRules NewRules() => new()
    {
        ViewAfterScript = View,
        ViewHash = new(new string('a', 64)),
        QueryAnswer = _ => new QueryPayload.MovementLegalityCase(new MovementLegality.IllegalCase(Reject(RuleFailureCode.PathUnavailable)))
    };

    public static Rejection Reject(RuleFailureCode code) => new(code, Option<RuleRef>.None, new FailureDetails.NoneCase());

    public static CommandEnvelope Command(ulong seq, ulong expected, Command? command = null, RuntimeEpochId? epoch = null) =>
        new(Match, epoch ?? Runtime, Seat, seq, expected, command ?? new Command.EndPhaseCase());

    public static QueryEnvelope Query(ulong version, RuntimeStamp stamp, Query query) => new(Match, Seat, version, stamp, query);

    public static Query Areas() => new Query.AreasCase(new AreaRequest.LineOfSightCase(new UnitId("tank-a")));
    public static Query Legal() => new Query.LegalActionsCase(Option<UnitId>.None);

    public static PlayerView View(ulong version) => new(Match, Seat, version, new ProfileId("p"),
        new TurnState.RunningCase(new TurnStamp(Seat, Phase.Movement, 1, 1)), Seq<TerrainCell>.Empty, Seq<UnitView>.Empty,
        Seq<WreckView>.Empty, Seq<WaveView>.Empty, new Fact<Option<TurnLimitView>>.UnknownCase(),
        new GoalView(new Fact<GoalDefinition>.UnknownCase(), new Fact<GoalProgress>.UnknownCase()), Seq<RuinView>.Empty);
}
