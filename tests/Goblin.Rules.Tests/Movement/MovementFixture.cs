using Goblin.Contracts;
using Goblin.Rules.Missions;
using Goblin.Rules.Movement;
using Goblin.Rules.Randomness;
using Goblin.Rules.State;
using Goblin.Rules.Tests.Validation;
using Xunit;

namespace Goblin.Rules.Tests.Movement;

internal static class MovementFixture
{
    internal static readonly UnitId Mover = new("mover");
    internal static readonly Hex Origin = new(0, 0), Target = new(1, 0);
    internal static StartSnapshot Start(int type = 5, GroundKind ground = GroundKind.Open, bool road = false)
    {
        var s = StartFixture.Create();
        return StartFixture.Mission(s, s.Mission with
        {
            InitialUnits = StartFixture.S(StartFixture.Unit("mover", type, StartFixture.A, 0, squads: type is 4 or 15 ? 3u : null),
                StartFixture.Unit("support", 5, StartFixture.A, 7, 4), StartFixture.Unit("defender", 5, StartFixture.B, 7, 5), StartFixture.Unit("core", 23, StartFixture.B, 6, 5)),
            Cells = new(s.Mission.Cells.Select(c => c.Hex == Target ? c with { TerrainId = new(ground.ToString()), Road = road } : c))
        });
    }
    internal static RulesState Create(StartSnapshot s) => Assert.IsType<RulesState>(Assert.IsType<StartResult.CreatedCase>(new MatchFactory(StartFixture.Bind(s)).CreateMatch(s,
        new(Pcg32.Algorithm, Pcg32.Initialization, Pcg32.DieMapping, 42, 54))).State);
    internal static RulesState Create(int type = 5, GroundKind ground = GroundKind.Open, bool road = false) => Create(Start(type, ground, road));
    internal static RuleUnit Unit(RulesState state) => state.Data.Units.Single(u => u.Id == Mover);
    internal static RulesState Change(RulesState state, Func<RuleUnit, RuleUnit> change) => state.With(state.Data with { Units = new(state.Data.Units.Select(u => u.Id == Mover ? change(u) : u)) });
    internal static RuleStep Applied(ApplyResult r) => Assert.IsType<ApplyResult.AppliedCase>(r).Step;
    internal static RulesState Next(RuleStep step) => Assert.IsType<RulesState>(step.Next);
    internal static RuleStep Move(RulesState s, params Hex[] path) => Applied(MoveRules.Apply(s, StartFixture.A, Mover, new(path)));
    internal static RulesState End(RulesState s) => Next(Applied(TurnFlow.EndPhase(s, s.Stamp.ActiveSeat)));
    internal static byte[] Image(RulesState s) => new StateCodec(s.Binding).Serialize(s).CanonicalState.ToArray();
    internal static AreaResult.MovementCase Area(RulesState s, MovementStage stage = MovementStage.Movement) =>
        Assert.IsType<AreaResult.MovementCase>(Assert.IsType<AreaQueryResult.Success>(MoveRules.Areas(s, StartFixture.A, Mover, stage)).Result);
    internal static RulesState Face(RulesState s, uint face)
    {
        var rng = StateFixtureRng();
        for (var n = 0; n < 1000; n++)
        {
            if (DieRoller.Roll(rng).Face == face) return s.With(s.Data with { Rng = rng.Capture() });
            rng = rng.NextUInt32().Next;
        }
        throw new InvalidOperationException("Missing die face in fixture.");
    }
    private static Pcg32 StateFixtureRng() => ((RngCreation.Ready)Pcg32.Create(new(Pcg32.Algorithm, Pcg32.Initialization, Pcg32.DieMapping, 42, 54))).Generator;
    internal static void Denied(RulesState s, RuleFailureCode code, Seq<Hex> path, SeatId? seat = null, UnitId? actor = null)
    {
        var image = Image(s); var id = actor ?? Mover; var who = seat ?? StartFixture.A;
        var validation = Assert.IsType<MovementLegality.IllegalCase>(MoveRules.Validate(s, who, id, path));
        var apply = Assert.IsType<ApplyResult.RejectedCase>(MoveRules.Apply(s, who, id, path));
        Assert.Equal(code, validation.Rejection.Code); Assert.Equal(validation.Rejection, apply.Rejection); Assert.Equal(image, Image(s));
    }
}
