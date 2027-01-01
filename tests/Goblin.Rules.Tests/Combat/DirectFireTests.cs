using Goblin.Contracts;
using Goblin.Rules.Combat;
using Goblin.Rules.State;
using Goblin.Rules.Tests.Validation;
using Xunit;
using static Goblin.Rules.Tests.Movement.MovementFixture;

namespace Goblin.Rules.Tests.Combat;

public class DirectFireTests
{
    private static readonly AbilityId Fire = new("fire");
    private static readonly UnitId Defender = new("defender"), Support = new("support");

    private static RulesState Setup(int type = 5, GroundKind ground = GroundKind.Open, int distance = 1, int defender = 5)
    {
        var s = Start(type, ground);
        return Create(StartFixture.Mission(s, s.Mission with
        {
            Goal = new GoalDefinition.EliminationCase(new("goal"), StartFixture.S(StartFixture.A, StartFixture.B)),
            InitialUnits = StartFixture.S(StartFixture.Unit("mover", type, StartFixture.A, 0),
                StartFixture.Unit("support", 5, StartFixture.A, 1, 1),
                StartFixture.Unit("defender", defender, StartFixture.B, distance))
        }));
    }

    private static RuleStep Shoot(RulesState state, UnitId? actor = null) =>
        Applied(DirectFire.Apply(state, StartFixture.A, actor ?? Mover, Fire, Defender));

    private static void Reject(RulesState state, RuleFailureCode code, UnitId? target = null)
    {
        var before = Image(state);
        var check = DirectFire.Validate(state, StartFixture.A, Mover, Fire, target ?? Defender);
        var result = DirectFire.Apply(state, StartFixture.A, Mover, Fire, target ?? Defender);
        var rejection = Assert.IsType<AttackLegality.IllegalCase>(check).Rejection;
        Assert.Equal(code, rejection.Code);
        Assert.Equal(rejection, Assert.IsType<ApplyResult.RejectedCase>(result).Rejection);
        Assert.Equal(before, Image(state));
    }

    [Theory]
    [InlineData(3, 10, 4, 3, 2)]
    [InlineData(5, 6, 2, 4, 2)]
    [InlineData(6, 11, 2, 2, 1)]
    [InlineData(10, 3, 2, 2, 2)]
    [InlineData(11, 5, 2, 1, 3)]
    public void Mission_vehicles_at_and_beyond_range(int shooter, int target, int range, int attack, int defense)
    {
        var state = End(Setup(shooter, distance: range, defender: target));
        var check = DirectFire.Validate(state, StartFixture.A, Mover, Fire, Defender);
        var entry = Assert.IsType<AttackLegality.LegalCase>(check).Preview.Targets.Single();
        Assert.Equal(CombatTable.Preview((ulong)attack, (uint)defense), Assert.IsType<Fact<PreviewEvaluation>.KnownCase>(entry.Evaluation).Value);
        Assert.Equal(1u, Unit(Next(Shoot(state))).WeaponUse.Single().UsesConsumed);
        Reject(End(Setup(shooter, distance: range + 1, defender: target)), RuleFailureCode.OutOfRange);
    }

    [Fact]
    public void Seeded_shots_reproduce_events_counters_and_state_without_reseeding()
    {
        var left = End(Setup());
        var right = End(Setup());
        foreach (var actor in new[] { Mover, Support })
        {
            var a = Shoot(left, actor);
            var b = Shoot(right, actor);
            Assert.Equal(a.Events, b.Events);
            left = Next(a);
            right = Next(b);
            Assert.Equal(left.Data.Counters, right.Data.Counters);
            Assert.Equal(Image(left), Image(right));
        }
        Assert.Equal(2UL, left.Data.Counters.LogicalRolls);
        Assert.Equal(2UL, left.Data.Counters.RawDraws);
        Assert.Single(left.Data.Wrecks);
    }

    [Theory]
    [InlineData(OddsBand.OneToTwo, "NNNNDX")]
    [InlineData(OddsBand.OneToOne, "NNDDXX")]
    [InlineData(OddsBand.TwoToOne, "NDDXXX")]
    [InlineData(OddsBand.ThreeToOne, "DDXXXX")]
    [InlineData(OddsBand.FourToOne, "DXXXXX")]
    public void Table(OddsBand band, string expected)
    {
        for (uint die = 1; die <= 6; die++)
            Assert.Equal(expected[(int)die - 1], CombatTable.Roll(band, die).ToString()[0]);
    }

    [Fact]
    public void Boundaries()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CombatTable.Preview(0, 0));
        Assert.Equal(Option<AutomaticReason>.Some(AutomaticReason.ZeroDefense), CombatTable.Preview(1, 0).Automatic);
        Assert.Equal(Option<AutomaticReason>.Some(AutomaticReason.HighOdds), CombatTable.Preview(15, 3).Automatic);
        Assert.Equal(Option<OddsBand>.Some(OddsBand.FourToOne), CombatTable.Preview(14, 3).Band);
        Assert.Equal(Option<OddsBand>.Some(OddsBand.OneToTwo), CombatTable.Preview(1, 2).Band);
    }

    [Fact]
    public void Rejection_preserves_state_and_rng()
    {
        Reject(Setup(), RuleFailureCode.WrongPhase);
        Reject(End(Setup()), RuleFailureCode.TargetUnavailable, Support);
        Reject(End(Setup(5, GroundKind.Forest, 3)), RuleFailureCode.OutOfRange);
        Reject(End(Setup(5, GroundKind.Forest, 2)), RuleFailureCode.LineOfSightBlocked);
    }

    [Fact]
    public void Automatic_NE_spends_only_the_weapon()
    {
        var state = End(Setup(11));
        var next = Next(Shoot(state));
        Assert.Equal(state.Data.Rng, next.Data.Rng);
        Assert.Equal(state.Data.Counters.LogicalRolls, next.Data.Counters.LogicalRolls);
        Assert.Equal(state.Data.Counters.RawDraws, next.Data.Counters.RawDraws);
        Assert.Equal(1u, Unit(next).WeaponUse.Single().UsesConsumed);
        Reject(next, RuleFailureCode.AbilityUnavailable);
    }

    [Fact]
    public void City_preview_is_pure_and_a_four_has_no_effect()
    {
        var state = Face(End(Setup(5, GroundKind.Urban)), 4);
        var before = Image(state);
        var check = DirectFire.Validate(state, StartFixture.A, Mover, Fire, Defender);
        var entry = Assert.IsType<AttackLegality.LegalCase>(check).Preview.Targets.Single();
        Assert.Equal(CombatTable.Preview(4, 6), Assert.IsType<Fact<PreviewEvaluation>.KnownCase>(entry.Evaluation).Value);
        Assert.Equal(before, Image(state));
        var step = Shoot(state);
        Assert.IsType<GameEvent.AttackResolvedCase>(Assert.Single(step.Events));
        Assert.Equal(Image(Next(step)), Image(Next(Shoot(state))));
        Assert.Equal(before, Image(state));
        Reject(Next(step), RuleFailureCode.AbilityUnavailable);
    }

    [Fact]
    public void Second_D_destroys_creates_wreck_and_ends_match()
    {
        var first = Shoot(Face(End(Setup()), 3));
        Assert.IsType<GameEvent.UnitDisabledCase>(first.Events.ElementAt(1));
        var second = Shoot(Face(Next(first), 4), Support);
        var resolution = Assert.IsType<GameEvent.AttackResolvedCase>(second.Events.First()).Resolution;
        Assert.IsType<ResolutionGroup.RolledCase>(Assert.Single(resolution.Groups));
        Assert.IsType<GameEvent.UnitDestroyedCase>(second.Events.ElementAt(1));
        Assert.IsType<GameEvent.WreckCreatedCase>(second.Events.ElementAt(2));
        var next = Next(second);
        Assert.Single(next.Data.Wrecks);
        Assert.Equal(2UL, next.Data.Counters.LogicalRolls);
        Reject(next, RuleFailureCode.MatchEnded);
    }

    [Fact]
    public void Disabled_vehicle_misses_one_own_activation()
    {
        var state = Next(Shoot(Face(End(Setup()), 3)));
        foreach (var expected in new[] { UnitActivity.Disabled, UnitActivity.Active })
        {
            do state = End(state); while (state.Stamp.ActiveSeat != StartFixture.B);
            Assert.Equal(expected, state.Activity(state.Data.Units.Single(u => u.Id == Defender)));
            do state = End(state); while (state.Stamp.ActiveSeat == StartFixture.B);
        }
    }
}
