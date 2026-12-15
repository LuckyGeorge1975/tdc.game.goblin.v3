using Goblin.Contracts;
using Goblin.Rules.Missions;
using Goblin.Rules.Movement;
using Goblin.Rules.Randomness;
using Goblin.Rules.State;
using Goblin.Rules.Tests.Validation;
using Xunit;
using static Goblin.Rules.Tests.Movement.MovementFixture;

namespace Goblin.Rules.Tests.Movement;

public sealed class MoveTests
{
    [Theory]
    [InlineData(1)] [InlineData(2)] [InlineData(3)] [InlineData(4)] [InlineData(5)] [InlineData(6)] [InlineData(7)]
    [InlineData(8)] [InlineData(9)] [InlineData(10)] [InlineData(11)] [InlineData(12)] [InlineData(13)] [InlineData(14)]
    [InlineData(15)] [InlineData(16)] [InlineData(17)] [InlineData(18)] [InlineData(19)] [InlineData(20)] [InlineData(21)]
    [InlineData(22)] [InlineData(23)] [InlineData(24)] [InlineData(25)] [InlineData(26)]
    public void All_26_types_obey_the_independent_cost_passability_and_hazard_matrix(int type)
    {
        uint[] budgets = [0,3,3,2,2,3,3,3,0,1,4,4,3,1,0,2,2,2,3,0,3,3,2,0,0,1,2];
        var system = type is 1 or 18 or 20 or 21;
        var infantry = type is 4 or 15 or 16 or 17 or 22;
        var skimmer = type is 2 or 10 or 11 or 12 or 26;
        foreach (var ground in Enum.GetValues<GroundKind>()) foreach (var road in new[] { false, true })
        {
            var state = Create(type, ground, road); var image = Image(state);
            var water = ground is GroundKind.Water or GroundKind.River;
            var passable = !water || skimmer || type == 15;
            var cost = road ? 1u : ground is GroundKind.Forest or GroundKind.Rubble or GroundKind.Mountain or GroundKind.Ridge or GroundKind.Urban ? 2u :
                ground is GroundKind.Marsh or GroundKind.Crater && !skimmer ? 2u : 1u;
            var hazard = !road && !system && !infantry && (skimmer ? ground is GroundKind.Forest or GroundKind.Marsh or GroundKind.Rubble : ground is GroundKind.Marsh or GroundKind.Rubble);
            var legal = budgets[type] > 0 && passable && cost <= budgets[type];
            var area = Area(state); Assert.Equal(budgets[type], area.NominalBudget);
            Assert.Equal(legal, area.Cells.Any(c => c.Hex == Target)); Assert.Equal(image, Image(state));
            if (!legal)
            {
                Denied(state, budgets[type] == 0 ? RuleFailureCode.AbilityUnavailable : !passable ? RuleFailureCode.DestinationUnavailable : RuleFailureCode.BudgetExceeded, StartFixture.S(Target));
                continue;
            }
            var preview = Assert.IsType<MovementLegality.LegalCase>(MoveRules.Validate(state, StartFixture.A, Mover, StartFixture.S(Target))).Preview;
            Assert.Equal(cost, preview.EntryCost); Assert.Equal(hazard, preview.Risks.Count == 1); Assert.Equal(image, Image(state));
            var step = Move(state, Target); var after = Next(step);
            Assert.Equal(image, Image(state)); Assert.Equal(state.Version + 1, after.Version); Assert.Equal(Target, Assert.IsType<UnitLocation.MapCellCase>(Unit(after).Location).Hex);
            var moved = Assert.Single(step.Events.OfType<GameEvent.UnitMovedCase>()); Assert.Equal(preview.Path, moved.Path); Assert.Equal(preview.Stop, moved.Stop); Assert.Equal(cost, moved.Cost);
            Assert.Equal(hazard ? 1 : 0, step.Events.OfType<GameEvent.TerrainHazardCheckedCase>().Count());
            Assert.Equal(hazard ? 1UL : 0UL, after.Data.Counters.LogicalRolls);
            if (!hazard) Assert.Equal(state.Data.Rng, after.Data.Rng);
            if (!road && skimmer && ground == GroundKind.Urban) Assert.IsType<MovementStop.GroundCase>(moved.Stop);
        }
    }

    [Theory]
    [InlineData(1u)] [InlineData(2u)] [InlineData(3u)] [InlineData(4u)] [InlineData(5u)] [InlineData(6u)]
    public void Terrain_draw_has_exact_disabling_faces_and_next_own_recovery_without_affecting_passengers(uint face)
    {
        var start = Start(12, GroundKind.Forest);
        start = StartFixture.Mission(start, start.Mission with { InitialUnits = new(start.Mission.InitialUnits.Append(StartFixture.Carried("cargo", 4, "mover", 1))) });
        var state = Face(Create(start), face); var image = Image(state);
        var expected = DieRoller.Roll(((RngCreation.Ready)Pcg32.Restore(state.Data.Rng, state.Data.StreamId)).Generator);
        var step = Move(state, Target); var after = Next(step); var hazard = Assert.Single(step.Events.OfType<GameEvent.TerrainHazardCheckedCase>());
        Assert.Equal(face, hazard.Die); Assert.False(hazard.Recovery); Assert.Equal(face <= 2 ? HazardResult.Disabled : HazardResult.StayedActive, hazard.Result);
        Assert.Equal(expected.Next.Capture(), after.Data.Rng); Assert.Equal(expected.RawDraws, after.Data.Counters.RawDraws); Assert.Equal(1UL, after.Data.Counters.LogicalRolls);
        Assert.Equal(Unit(state).WeaponUse, Unit(after).WeaponUse); Assert.Equal(Unit(state).CarrierUse, Unit(after).CarrierUse);
        Assert.Equal(state.Data.Units.Single(u => u.Id.Value == "cargo"), after.Data.Units.Single(u => u.Id.Value == "cargo"));
        if (face <= 2)
        {
            var disabled = Assert.Single(step.Events.OfType<GameEvent.UnitDisabledCase>()); Assert.Equal(new EffectId("effect:1"), disabled.EffectId);
            Assert.Equal(new RecoveryState.TerrainCase(new(StartFixture.A, 2)), disabled.Recovery); Assert.Equal(1UL, after.Data.Counters.Effect);
            Denied(after, RuleFailureCode.ActorUnavailable, StartFixture.S(new Hex(2, 0)));
        }
        else Assert.Empty(step.Events.OfType<GameEvent.UnitDisabledCase>());
        Assert.Equal(image, Image(state));
    }

    [Fact]
    public void Manual_legal_alternative_is_kept_and_one_move_consumes_the_entire_stage_not_fire()
    {
        var state = Create(); var image = Image(state); var target = new Hex(1, 1);
        var preferred = Area(state).Cells.Single(c => c.Hex == target).Preview; Assert.Equal(StartFixture.S(new Hex(1, 0), target), preferred.Path);
        var manual = StartFixture.S(new Hex(0, 1), target);
        var step = Applied(MoveRules.Apply(state, StartFixture.A, Mover, manual)); var after = Next(step);
        Assert.Equal(manual, Assert.Single(step.Events.OfType<GameEvent.UnitMovedCase>()).Path);
        var use = Assert.Single(Unit(after).MovementUse); Assert.Equal(1u, use.ActionsConsumed); Assert.Equal(2u, use.CostSpent);
        Assert.Equal(Unit(state).WeaponUse, Unit(after).WeaponUse); Assert.Equal(Unit(state).EngineeringUse, Unit(after).EngineeringUse); Assert.Equal(image, Image(state));
        Denied(after, RuleFailureCode.BudgetExceeded, StartFixture.S(new Hex(2, 1)));
        Assert.Contains(Area(after).Cells, c => c.Hex == new Hex(2, 1));
    }

    [Theory]
    [InlineData(2, 3u, 2u)] [InlineData(10, 4u, 3u)] [InlineData(11, 4u, 3u)] [InlineData(12, 3u, 2u)]
    public void Gev_has_its_own_budget_and_right_even_after_skipped_main_movement(int type, uint main, uint gev)
    {
        var initial = Create(type); Assert.Equal(main, Area(initial).NominalBudget); Assert.Equal(gev, Area(initial, MovementStage.Gev).NominalBudget);
        foreach (var skip in new[] { true, false })
        {
            var state = skip ? initial : Next(Move(initial, Target)); state = End(End(state));
            var origin = Assert.IsType<UnitLocation.MapCellCase>(Unit(state).Location).Hex; var end = new Hex(origin.Q, 1);
            var after = Next(Move(state, end)); Assert.Equal(skip ? 0u : 1u, Unit(after).MovementUse.Single(m => m.Stage == MovementStage.Movement).ActionsConsumed);
            Assert.Equal(1u, Unit(after).MovementUse.Single(m => m.Stage == MovementStage.Gev).ActionsConsumed);
            Denied(after, RuleFailureCode.BudgetExceeded, StartFixture.S(new Hex(end.Q + 1, end.R)));
        }
    }

    [Theory]
    [InlineData(45u,3u)] [InlineData(30u,2u)] [InlineData(15u,1u)] [InlineData(0u,0u)]
    public void Current_treads_define_both_nominal_preview_and_actual_move_budget(uint treads, uint budget)
    {
        var state = Change(Create(1), u => u with { Condition = ((UnitCondition.SystemCase)u.Condition) with { Treads = treads } });
        Assert.Equal(budget, Area(state).NominalBudget);
        if (budget == 0) Denied(state, RuleFailureCode.AbilityUnavailable, StartFixture.S(Target));
        else Assert.IsType<MovementLegality.LegalCase>(MoveRules.Validate(state, StartFixture.A, Mover, StartFixture.S(Target)));
        var rough = state.With(state.Data with { Cells = new(state.Data.Cells.Select(c => c.Hex == Target ? c with { TerrainId = new("Forest") } : c)) });
        if (budget == 1) Denied(rough, RuleFailureCode.BudgetExceeded, StartFixture.S(Target));
        if (budget >= 2) Assert.Empty(Move(rough, Target).Events.OfType<GameEvent.TerrainHazardCheckedCase>());
    }

    [Fact]
    public void Whole_route_is_rejected_without_draw_instead_of_truncation_or_an_alternate_route()
    {
        var hazard = Create(2, GroundKind.Forest); Denied(hazard, RuleFailureCode.PathUnavailable, StartFixture.S(Target, new Hex(2, 0)));
        Denied(hazard, RuleFailureCode.PathUnavailable, StartFixture.S(new Hex(1, 1), new Hex(2, 0)));
        var off = StartFixture.S(new Hex(0, -1), Target); Denied(hazard, RuleFailureCode.PathUnavailable, off);
        Denied(hazard, RuleFailureCode.PathUnavailable, Seq<Hex>.Empty);
        Denied(hazard, RuleFailureCode.PathUnavailable, StartFixture.S(Origin));
        Denied(hazard, RuleFailureCode.DestinationUnavailable, StartFixture.S(new Hex(8, 0)));
        Denied(Create(9, GroundKind.Forest), RuleFailureCode.BudgetExceeded, StartFixture.S(Target));
        // A terrain risk at the destination must not consume RNG if its full cost is unaffordable.
        var longPath = Create(13, GroundKind.Rubble); Denied(longPath, RuleFailureCode.BudgetExceeded, StartFixture.S(Target));
    }

    [Fact]
    public void Rejection_priority_is_finished_seat_phase_profile_actor_ability_destination_path_then_budget()
    {
        var state = Create(); var missing = new UnitId("absent"); var invalid = StartFixture.S(new Hex(99, 99));
        var finished = state.With(state.Data with { Turn = new TurnState.FinishedCase(state.Stamp, new MatchOutcome.WinnerCase(StartFixture.B, state.Start.Profile.GoalCheck, Option<GoalId>.None)) });
        Denied(finished, RuleFailureCode.MatchEnded, invalid, StartFixture.B, missing);
        Denied(state, RuleFailureCode.InactiveSeat, invalid, StartFixture.B, missing);
        Denied(End(state), RuleFailureCode.WrongPhase, invalid, actor: missing);
        var start = Start(); start = StartFixture.Seal(start with { Profile = start.Profile with { CommandKinds = new(start.Profile.CommandKinds.Where(c => c != CommandKind.Move)) } });
        Denied(Create(start), RuleFailureCode.ProfileActionUnsupported, invalid, actor: missing);
        Denied(state, RuleFailureCode.ActorUnavailable, invalid, actor: missing);
        Denied(End(End(Create(26))), RuleFailureCode.ProfileActionUnsupported, invalid);
        Denied(End(End(Create(26))), RuleFailureCode.ActorUnavailable, invalid, actor: missing);
        Denied(Create(14), RuleFailureCode.AbilityUnavailable, invalid);
        var spent = Change(state, u => u with { MovementUse = new(u.MovementUse.Select(m => m with { ActionsConsumed = 1, CostSpent = 1 })) });
        Denied(spent, RuleFailureCode.DestinationUnavailable, invalid);
        Denied(spent, RuleFailureCode.PathUnavailable, StartFixture.S(new Hex(2, 0)));
        Denied(spent, RuleFailureCode.BudgetExceeded, StartFixture.S(Target));
    }

    [Fact]
    public void Save_load_continues_actual_hazard_recovery_and_next_move_identically()
    {
        var state = Next(Move(Face(Create(2, GroundKind.Forest), 1), Target));
        var codec = new StateCodec(state.Binding); var image = codec.Serialize(state);
        var loaded = Next(new RuleStep(Assert.IsType<StartResult.CreatedCase>(new MatchFactory(state.Binding).Deserialize(image, state.Start)).State, Seq<GameEvent>.Empty));
        var current = state; var restored = loaded;
        for (var i = 0; i < 6; i++)
        {
            var a = Applied(TurnFlow.EndPhase(current, current.Stamp.ActiveSeat)); var b = Applied(TurnFlow.EndPhase(restored, restored.Stamp.ActiveSeat));
            Assert.Equal(a.Events, b.Events); current = Next(a); restored = Next(b); Assert.Equal(Image(current), Image(restored));
        }
        Assert.Equal(2UL, current.Activation(StartFixture.A)); Assert.Equal(2UL,current.Data.Counters.LogicalRolls);
        Assert.Equal(MoveRules.Validate(current, StartFixture.A, Mover, StartFixture.S(new Hex(2, 0))), MoveRules.Validate(restored, StartFixture.A, Mover, StartFixture.S(new Hex(2, 0)))) ;
        Assert.Equal(image.CanonicalState.ToArray(), codec.Serialize(state).CanonicalState.ToArray());
    }

    [Fact]
    public void Exact_budget_is_allowed_but_one_cost_more_is_not_and_road_is_not_a_bridge()
    {
        var state=Create(9); var step=Move(state,Target); Assert.Equal(1u,Assert.Single(step.Events.OfType<GameEvent.UnitMovedCase>()).Cost);
        Denied(Create(9,GroundKind.Forest),RuleFailureCode.BudgetExceeded,StartFixture.S(Target));
        Denied(Create(9,GroundKind.River,road:true),RuleFailureCode.DestinationUnavailable,StartFixture.S(Target));
        Assert.DoesNotContain(Area(Create(9,GroundKind.River,road:true)).Cells,c=>c.Hex==Target);
    }

    [Fact]
    public void Both_seats_have_identical_movement_and_the_next_own_begin_restores_only_movement_rights()
    {
        var start=Start(2); start=StartFixture.Mission(start,start.Mission with
        {
            InitialUnits=new(start.Mission.InitialUnits.Append(StartFixture.Unit("enemy-mover",2,StartFixture.B,4,0)))
        });
        var state=Create(start); var first=Next(Move(state,Target));
        for(var i=0;i<3;i++) first=End(first);
        Assert.Equal(StartFixture.B,first.Stamp.ActiveSeat);
        var step=Applied(MoveRules.Apply(first,StartFixture.B,new("enemy-mover"),StartFixture.S(new Hex(5,0))));
        var after=Next(step); Assert.Equal(1u,Assert.Single(step.Events.OfType<GameEvent.UnitMovedCase>()).Cost);
        for(var i=0;i<3;i++) after=End(after);
        Assert.Equal(StartFixture.A,after.Stamp.ActiveSeat); Assert.Equal(0u,Unit(after).MovementUse.Single(m=>m.Stage==MovementStage.Movement).ActionsConsumed);
        Move(after,new Hex(2,0));
    }

    [Fact]
    public void Accepted_step_overflow_is_technical_and_does_not_change_input()
    {
        var state = Create(); state = state.With(state.Data, ulong.MaxValue); var image = Image(state);
        Assert.Throws<OverflowException>(() => Move(state, Target)); Assert.Equal(image, Image(state));
    }
}
