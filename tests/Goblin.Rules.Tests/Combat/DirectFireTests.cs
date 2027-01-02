using Goblin.Contracts;
using Goblin.Rules;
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
                StartFixture.Unit("defender", defender, StartFixture.B, distance, squads: defender is 4 or 15 ? 3u : null))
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
    public void Combined_direct_fire_checks_every_contribution_and_resolves_in_one_group()
    {
        var state = Face(End(Setup()), 1);
        IRulesEngine engine = new FirstContactRules(state.Binding);
        var target = new TargetRef.UnitCase(Defender);
        var first = new Contribution(Mover, Fire, new FireMethod.DirectCase());
        var second = new Contribution(Support, Fire, new FireMethod.DirectCase());
        var attack = new Command.AttackCase(StartFixture.S(first, second), target);
        var before = Image(state);

        var denied = attack with { Contributions = StartFixture.S(first, second with { AbilityId = new("missing") }) };
        var rejection = Assert.IsType<AttackLegality.IllegalCase>(
            engine.ValidateAttack(state, StartFixture.A, denied.Contributions, denied.Target)).Rejection;
        Assert.Equal(RuleFailureCode.AbilityUnavailable, rejection.Code);
        Assert.Equal(rejection, Assert.IsType<ApplyResult.RejectedCase>(engine.Apply(state, StartFixture.A, denied)).Rejection);

        var legal = Assert.IsType<AttackLegality.LegalCase>(
            engine.ValidateAttack(state, StartFixture.A, attack.Contributions, attack.Target));
        var evaluation = Assert.IsType<Fact<PreviewEvaluation>.KnownCase>(Assert.Single(legal.Preview.Targets).Evaluation);
        Assert.Equal(CombatTable.Preview(8, 3), evaluation.Value);
        Assert.Equal(before, Image(state));

        var step = Applied(engine.Apply(state, StartFixture.A, attack));
        var result = Assert.IsType<GameEvent.AttackResolvedCase>(Assert.Single(step.Events)).Resolution;
        Assert.Equal(attack.Contributions, result.Contributions);
        Assert.IsType<ResolutionGroup.RolledCase>(Assert.Single(result.Groups));
        var next = Next(step);
        Assert.Equal(state.Data.Counters.LogicalRolls + 1, next.Data.Counters.LogicalRolls);
        foreach (var id in new[] { Mover, Support })
        {
            var use = Assert.Single(next.Data.Units.Single(u => u.Id == id).WeaponUse);
            Assert.Equal(1u, use.UsesConsumed);
            Assert.Equal(Option<TargetRef>.Some(target), use.LastTarget);
        }
    }

    [Fact]
    public void Observed_artillery_combines_with_direct_fire_and_shares_its_fire_right()
    {
        var state = Face(End(Setup(8, GroundKind.Forest, distance: 2)), 1);
        IRulesEngine engine = new FirstContactRules(state.Binding);
        var target = new TargetRef.UnitCase(Defender);
        var direct = new Contribution(Mover, Fire, new FireMethod.DirectCase());
        var spotted = direct with { Method = new FireMethod.SpottedCase(Support) };
        var support = new Contribution(Support, Fire, new FireMethod.DirectCase());
        var blocked = Assert.IsType<AttackLegality.IllegalCase>(
            engine.ValidateAttack(state, StartFixture.A, StartFixture.S(direct), target));
        Assert.Equal(RuleFailureCode.LineOfSightBlocked, blocked.Rejection.Code);
        var self = spotted with { Method = new FireMethod.SpottedCase(Mover) };
        Assert.Equal(RuleFailureCode.ActorUnavailable, Assert.IsType<AttackLegality.IllegalCase>(
            engine.ValidateAttack(state, StartFixture.A, StartFixture.S(self), target)).Rejection.Code);

        var attack = new Command.AttackCase(StartFixture.S(spotted, support), target);
        var preview = Assert.IsType<AttackLegality.LegalCase>(
            engine.ValidateAttack(state, StartFixture.A, attack.Contributions, target)).Preview;
        Assert.Equal(CombatTable.Preview(10, 3),
            Assert.IsType<Fact<PreviewEvaluation>.KnownCase>(Assert.Single(preview.Targets).Evaluation).Value);
        var step = Applied(engine.Apply(state, StartFixture.A, attack));
        Assert.Equal(state.Data.Counters.LogicalRolls + 1, Next(step).Data.Counters.LogicalRolls);
        foreach (var contribution in new[] { direct, spotted })
            Assert.Equal(RuleFailureCode.AbilityUnavailable, Assert.IsType<AttackLegality.IllegalCase>(
                engine.ValidateAttack(step.Next, StartFixture.A, StartFixture.S(contribution), target)).Rejection.Code);
    }

    [Theory]
    [InlineData(4, 3u, 2u, 3u, 5u)]
    [InlineData(16, 2u, 1u, 2u, 3u)]
    public void Infantry_D_reduces_the_counter_without_disabling(int type, uint before, uint after, uint defense, uint face)
    {
        var state = Face(End(Setup(6, defender: type)), face);
        var check = Assert.IsType<AttackLegality.LegalCase>(DirectFire.Validate(state, StartFixture.A, Mover, Fire, Defender));
        Assert.Equal(CombatTable.Preview(2, defense), Assert.IsType<Fact<PreviewEvaluation>.KnownCase>(
            Assert.Single(check.Preview.Targets).Evaluation).Value);
        var step = Shoot(state);
        var loss = Assert.Single(step.Events.OfType<GameEvent.InfantryReducedCase>());
        Assert.Equal((before, after), (loss.Before, loss.After));
        var next = Next(step);
        Assert.Equal(UnitActivity.Active, next.Activity(next.Data.Units.Single(u => u.Id == Defender)));
        Assert.Empty(next.Data.Wrecks);
    }

    [Fact]
    public void Building_destruction_creates_a_ruin_without_a_vehicle_wreck()
    {
        var start = Start();
        var state = Create(StartFixture.Mission(start, start.Mission with
        {
            Goal = new GoalDefinition.CoreCase(new("goal"), StartFixture.A, StartFixture.B, Defender),
            InitialUnits = StartFixture.S(StartFixture.Unit("mover", 5, StartFixture.A, 0),
                StartFixture.Unit("defender", 23, StartFixture.B, 1))
        }));
        var step = Shoot(Face(End(state), 6));
        Assert.Single(step.Events.OfType<GameEvent.UnitDestroyedCase>());
        Assert.Single(step.Events.OfType<GameEvent.RuinCreatedCase>());
        Assert.Single(Next(step).Data.Ruins);
        Assert.Empty(Next(step).Data.Wrecks);
        var projector = new FirstContactComposition.OpenProjector(state.Binding);
        var projection = projector.Filter(state, step, new MatchId(Guid.Parse("00000000-0000-4000-8000-000000000001")),
            StartFixture.A);
        Assert.Equal(Assert.Single(projection.ViewAfter.Ruins), Assert.Single(projection.Events.OfType<PlayerEvent.RuinShownCase>()).Ruin);
    }

    [Fact]
    public void Siege_tank_main_guns_can_combine_but_cannot_fire_separately_at_the_same_target()
    {
        var state = Face(End(Setup(7)), 1);
        IRulesEngine engine = new FirstContactRules(state.Binding);
        var target = new TargetRef.UnitCase(Defender);
        var first = new Contribution(Mover, new("main-0"), new FireMethod.DirectCase());
        var second = first with { AbilityId = new("main-1") };
        var attack = new Command.AttackCase(StartFixture.S(first, second), target);
        var combined = Assert.IsType<AttackLegality.LegalCase>(
            engine.ValidateAttack(state, StartFixture.A, attack.Contributions, target));
        Assert.Equal(CombatTable.Preview(6, 3), Assert.IsType<Fact<PreviewEvaluation>.KnownCase>(
            Assert.Single(combined.Preview.Targets).Evaluation).Value);

        var separate = Applied(engine.Apply(state, StartFixture.A,
            attack with { Contributions = StartFixture.S(first) }));
        var rejection = Assert.IsType<AttackLegality.IllegalCase>(
            engine.ValidateAttack(separate.Next, StartFixture.A, StartFixture.S(second), target));
        Assert.Equal(RuleFailureCode.AbilityUnavailable, rejection.Rejection.Code);
        var ap = first with { AbilityId = new("ap-0") };
        Assert.Equal(RuleFailureCode.TargetUnavailable, Assert.IsType<AttackLegality.IllegalCase>(
            engine.ValidateAttack(state, StartFixture.A, StartFixture.S(ap), target)).Rejection.Code);
        var infantry = End(Setup(7, defender: 4));
        IRulesEngine infantryEngine = new FirstContactRules(infantry.Binding);
        var afterAp = Applied(infantryEngine.Apply(infantry, StartFixture.A,
            new Command.AttackCase(StartFixture.S(ap), target))).Next;
        Assert.IsType<AttackLegality.LegalCase>(infantryEngine.ValidateAttack(afterAp, StartFixture.A,
            StartFixture.S(ap with { AbilityId = new("ap-1") }), target));
    }

    [Theory]
    [InlineData(9, RuleFailureCode.ActorUnavailable)]
    [InlineData(5, RuleFailureCode.AbilityUnavailable)]
    public void Spotted_fire_checks_the_method_and_observer_before_range(int type, RuleFailureCode expected)
    {
        var state = End(Setup(type, distance: 7));
        IRulesEngine engine = new FirstContactRules(state.Binding);
        var shot = new Contribution(Mover, Fire, new FireMethod.SpottedCase(new("missing")));
        var denial = Assert.IsType<AttackLegality.IllegalCase>(engine.ValidateAttack(state, StartFixture.A,
            StartFixture.S(shot), new TargetRef.UnitCase(Defender)));
        Assert.Equal(expected, denial.Rejection.Code);
    }

    [Fact]
    public void Legal_actions_include_component_tread_and_observed_shots()
    {
        var state = End(Setup(8, defender: 1));
        IRulesEngine engine = new FirstContactRules(state.Binding);
        var result = Assert.IsType<LegalActionsQueryResult.Success>(
            engine.LegalActions(state, StartFixture.A, Option<UnitId>.Some(Mover))).Result;
        var shots = result.Actions.OfType<Command.AttackCase>().ToArray();
        Assert.Contains(shots, shot => shot.Target is TargetRef.ComponentCase);
        Assert.Contains(shots, shot => shot.Target is TargetRef.TreadsCase);
        Assert.Contains(shots, shot => shot.Contributions[0].Method == new FireMethod.SpottedCase(Support));
    }

    [Fact]
    public void Treads_require_one_contribution_and_use_the_bound_rule_and_one_roll()
    {
        var state = Face(End(Setup(7, defender: 1)), 5);
        IRulesEngine engine = new FirstContactRules(state.Binding);
        var target = new TargetRef.TreadsCase(Defender);
        var first = new Contribution(Mover, new("main-0"), new FireMethod.DirectCase());
        var second = first with { AbilityId = new("main-1") };
        var attack = new Command.AttackCase(StartFixture.S(first), target);
        var before = Image(state);
        var bad = Assert.IsType<AttackLegality.IllegalCase>(
            engine.ValidateAttack(state, StartFixture.A, StartFixture.S(first, second), target));
        Assert.Equal(RuleFailureCode.InvalidContributionSet, bad.Rejection.Code);
        var unknown = second with { UnitId = new("unknown") };
        var unresolved = Assert.IsType<AttackLegality.IllegalCase>(
            engine.ValidateAttack(state, StartFixture.A, StartFixture.S(first, unknown), target));
        Assert.Equal(RuleFailureCode.ActorUnavailable, unresolved.Rejection.Code);
        var legal = Assert.IsType<AttackLegality.LegalCase>(
            engine.ValidateAttack(state, StartFixture.A, attack.Contributions, target));
        Assert.Equal(new PreviewEvaluation.TreadsCase(3, StartFixture.Rule("fire.treads")),
            Assert.IsType<Fact<PreviewEvaluation>.KnownCase>(Assert.Single(legal.Preview.Targets).Evaluation).Value);
        Assert.Equal(before, Image(state));

        var step = Applied(engine.Apply(state, StartFixture.A, attack));
        var loss = Assert.Single(step.Events.OfType<GameEvent.TreadsLostCase>());
        Assert.Equal((45u, 42u), (loss.Before, loss.After));
        Assert.Equal(state.Data.Counters.LogicalRolls + 1, Next(step).Data.Counters.LogicalRolls);
        Assert.IsType<AttackLegality.LegalCase>(
            engine.ValidateAttack(step.Next, StartFixture.A, StartFixture.S(second), target));
    }

    [Theory]
    [InlineData(3u, false)]
    [InlineData(5u, true)]
    public void System_rocket_spends_ammunition_and_only_X_destroys_the_selected_weapon(uint face, bool destroys)
    {
        var state = Face(End(Setup(1, defender: 1)), face);
        IRulesEngine engine = new FirstContactRules(state.Binding);
        var target = new TargetRef.ComponentCase(Defender, new("main-0"));
        var rocket = new AbilityId("rocket-0");
        var attack = new Command.AttackCase(StartFixture.S(new Contribution(Mover, rocket, new FireMethod.DirectCase())), target);
        var step = Applied(engine.Apply(state, StartFixture.A, attack));
        var next = Next(step);
        var actor = Unit(next);
        Assert.Equal(new AmmunitionState.MissionRemainingCase(0), actor.WeaponUse.Single(w => w.AbilityId == rocket).Ammunition);
        Assert.Equal(ModuleLife.Spent, Assert.IsType<UnitCondition.SystemCase>(actor.Condition)
            .Modules.OfType<ComponentState.WeaponCase>().Single(w => w.Id.Value == rocket.Value).Life);
        var victim = next.Data.Units.Single(u => u.Id == Defender);
        Assert.Equal(destroys ? ModuleLife.Destroyed : ModuleLife.Intact, Assert.IsType<UnitCondition.SystemCase>(victim.Condition)
            .Modules.OfType<ComponentState.WeaponCase>().Single(w => w.Id.Value == "main-0").Life);
        Assert.Equal(destroys, step.Events.Any(e => e is GameEvent.WeaponDestroyedCase));
        Assert.Equal(UnitActivity.Active, next.Activity(victim));
    }

    [Theory]
    [InlineData(3u, false)]
    [InlineData(5u, true)]
    public void Tool_destruction_replays_and_projects_the_updated_system(uint face, bool destroys)
    {
        var state = Face(End(Setup(defender: 18)), face);
        IRulesEngine engine = new FirstContactRules(state.Binding);
        var projector = new FirstContactComposition.OpenProjector(state.Binding);
        var component = new ComponentId("tool-0");
        var attack = new Command.AttackCase(StartFixture.S(new Contribution(Mover, Fire, new FireMethod.DirectCase())),
            new TargetRef.ComponentCase(Defender, component));
        var step = Applied(engine.Apply(state, StartFixture.A, attack));
        var reloaded = Assert.IsType<StartResult.CreatedCase>(engine.Deserialize(engine.Serialize(state), state.Start)).State;
        var replay = Applied(engine.Apply(reloaded, StartFixture.A, attack));
        Assert.Equal(step.Events, replay.Events);
        Assert.Equal(engine.Serialize(step.Next).StateHash, engine.Serialize(replay.Next).StateHash);
        var projection = projector.Filter(state, step, new MatchId(Guid.Parse("00000000-0000-4000-8000-000000000001")), StartFixture.A);
        var shown = Assert.Single(projection.Events.OfType<PlayerEvent.AttackShownCase>());
        var outcomes = Assert.IsType<Fact<Seq<AttackOutcome>>.KnownCase>(shown.Attack.Outcomes).Value;
        if (destroys)
        {
            var destroyed = Assert.Single(step.Events.OfType<GameEvent.ToolDestroyedCase>());
            Assert.Equal(component, destroyed.ComponentId);
            Assert.Equal(destroyed.EffectId, Assert.Single(Assert.Single(outcomes).FinalEffects));
        }
        else Assert.Empty(step.Events.OfType<GameEvent.ToolDestroyedCase>());
        var victim = projection.ViewAfter.Units.Single(u => u.Id == Defender);
        var system = Assert.IsType<UnitCondition.SystemCase>(Assert.IsType<Fact<UnitCondition>.KnownCase>(victim.Condition).Value);
        Assert.Equal(destroys, system.Modules.OfType<ComponentState.ToolCase>().Single(t => t.Id == component).Destroyed);
    }

    [Theory]
    [InlineData(5u, false)]
    [InlineData(6u, true)]
    public void Loaded_forge_bay_and_both_drones_receive_full_attack_on_one_roll(uint face, bool destroysBay)
    {
        var state = LoadedForge(11, GroundKind.Open, face);
        IRulesEngine engine = new FirstContactRules(state.Binding);
        var shots = StartFixture.S(new Contribution(Mover, Fire, new FireMethod.DirectCase()));
        var target = new TargetRef.ComponentCase(Defender, new("bay-0"));
        var preview = Assert.IsType<AttackLegality.LegalCase>(engine.ValidateAttack(state, StartFixture.A, shots, target)).Preview;
        Assert.Equal(3, preview.Targets.Count);
        Assert.Equal(new ulong[] { 1, 1, 1 }, preview.Targets.Select(entry =>
            Assert.IsType<PreviewEvaluation.CrtCase>(Assert.IsType<Fact<PreviewEvaluation>.KnownCase>(entry.Evaluation).Value).Attack));
        Assert.IsType<AttackLegality.IllegalCase>(engine.ValidateAttack(state, StartFixture.A, shots, new TargetRef.UnitCase(new("drone-a"))));

        var step = Applied(engine.Apply(state, StartFixture.A, new Command.AttackCase(shots, target)));
        var attack = Assert.IsType<GameEvent.AttackResolvedCase>(step.Events[0]).Resolution;
        var group = Assert.IsType<ResolutionGroup.RolledCase>(Assert.Single(attack.Groups));
        Assert.Equal(face, group.Die);
        Assert.Equal(3, attack.Outcomes.Count);
        Assert.All(attack.Outcomes, outcome =>
            Assert.Equal(group.Id, Assert.IsType<Option<DirectEvaluation>.SomeCase>(outcome.Direct).Value.GroupId));
        Assert.Equal(destroysBay, step.Events.Any(e => e is GameEvent.BayDestroyedCase));
        Assert.Equal(2, step.Events.OfType<GameEvent.UnitDestroyedCase>().Count());
        Assert.All(attack.Outcomes, outcome => Assert.Empty(outcome.Consequences));
        Assert.Empty(Next(step).Data.Wrecks);
        Assert.Equal(state.Data.Counters.LogicalRolls + 1, Next(step).Data.Counters.LogicalRolls);
    }

    [Fact]
    public void Forge_tread_loss_applies_direct_drone_results_before_platform_consequences()
    {
        var state = LoadedForge(11, GroundKind.Urban, 5);
        var victim = state.Data.Units.Single(u => u.Id == Defender);
        var system = Assert.IsType<UnitCondition.SystemCase>(victim.Condition);
        victim = victim with { Condition = system with
        {
            Treads = 1,
            Modules = new(system.Modules.Select(m => m switch
            {
                ComponentState.WeaponCase w => w with { Life = ModuleLife.Destroyed },
                ComponentState.ToolCase t => t with { Destroyed = true },
                _ => m,
            })),
        }};
        state = state.With(state.Data with { Units = new(state.Data.Units.Select(u => u.Id == Defender ? victim : u)) });
        IRulesEngine engine = new FirstContactRules(state.Binding);
        var shots = StartFixture.S(new Contribution(Mover, Fire, new FireMethod.DirectCase()));
        var target = new TargetRef.TreadsCase(Defender);
        var step = Applied(engine.Apply(state, StartFixture.A, new Command.AttackCase(shots, target)));
        var attack = Assert.IsType<GameEvent.AttackResolvedCase>(step.Events[0]).Resolution;
        Assert.IsType<ResolutionGroup.RolledCase>(Assert.Single(attack.Groups));
        Assert.Collection(step.Events.Skip(1).Take(7),
            e => Assert.IsType<GameEvent.TreadsLostCase>(e),
            e => Assert.IsType<GameEvent.UnitDisabledCase>(e),
            e => Assert.IsType<GameEvent.UnitDisabledCase>(e),
            e => Assert.Equal(Defender, Assert.IsType<GameEvent.UnitDestroyedCase>(e).UnitId),
            e => Assert.IsType<GameEvent.WreckCreatedCase>(e),
            e => Assert.IsType<EffectCause.ConsequentialCase>(Assert.IsType<GameEvent.UnitDestroyedCase>(e).Cause),
            e => Assert.IsType<EffectCause.ConsequentialCase>(Assert.IsType<GameEvent.UnitDestroyedCase>(e).Cause));
        Assert.All(attack.Outcomes.Skip(1), outcome =>
            Assert.IsType<LossCause.CarrierLostCase>(Assert.Single(outcome.Consequences).Cause));
        Assert.Single(Next(step).Data.Wrecks);
        Assert.Equal(state.Data.Counters.LogicalRolls + 1, Next(step).Data.Counters.LogicalRolls);
    }

    [Theory]
    [InlineData(false, 1UL)]
    [InlineData(true, 0UL)]
    public void Forge_automatic_passenger_results_do_not_consume_a_die(bool combine, ulong expectedRolls)
    {
        var state = LoadedForge(8, GroundKind.Open, 1);
        IRulesEngine engine = new FirstContactRules(state.Binding);
        var gun = new Contribution(Mover, Fire, new FireMethod.DirectCase());
        var shots = combine ? StartFixture.S(gun, gun with { UnitId = Support }) : StartFixture.S(gun);
        var target = new TargetRef.ComponentCase(Defender, new("bay-0"));
        var step = Applied(engine.Apply(state, StartFixture.A, new Command.AttackCase(shots, target)));
        var attack = Assert.IsType<GameEvent.AttackResolvedCase>(step.Events[0]).Resolution;
        var automatic = Assert.Single(attack.Groups.OfType<ResolutionGroup.AutomaticCase>());
        Assert.Equal(AutomaticReason.HighOdds, automatic.Reason);
        Assert.All(attack.Outcomes.Skip(1), drone =>
            Assert.Equal(automatic.Id, Assert.IsType<Option<DirectEvaluation>.SomeCase>(drone.Direct).Value.GroupId));
        Assert.Equal(state.Data.Counters.LogicalRolls + expectedRolls, Next(step).Data.Counters.LogicalRolls);
        if (combine) Assert.Equal(state.Data.Rng, Next(step).Data.Rng);
    }

    private static RulesState LoadedForge(int shooter, GroundKind terrain, uint face)
    {
        var start = Start(shooter, terrain);
        var mission = start.Mission with
        {
            Goal = new GoalDefinition.EliminationCase(new("goal"), StartFixture.S(StartFixture.A, StartFixture.B)),
            InitialUnits = StartFixture.S(StartFixture.Unit("mover", shooter, StartFixture.A, 0),
                StartFixture.Unit("support", 5, StartFixture.A, 0, 1),
                StartFixture.Unit("defender", 18, StartFixture.B, 1),
                StartFixture.Carried("drone-a", 14, "defender", bay: "bay-0") with { Owner = StartFixture.B },
                StartFixture.Carried("drone-b", 14, "defender", bay: "bay-1") with { Owner = StartFixture.B }),
        };
        return Face(End(Create(StartFixture.Mission(start, mission))), face);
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
