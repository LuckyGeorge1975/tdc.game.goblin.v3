using Goblin.Contracts;
using Goblin.Rules.Geometry;
using Goblin.Rules.Missions;
using Goblin.Rules.Movement;
using Goblin.Rules.State;
using Goblin.Rules.Tests.Validation;
using Xunit;
using static Goblin.Rules.Tests.Movement.MovementFixture;

namespace Goblin.Rules.Tests.Movement;

public sealed class AreaAndObjectTests
{
    private static RulesState ObjectState(int type = 5, bool ruin = false, bool road = false, bool atStart = false, GroundKind ground = GroundKind.Open)
    {
        var s = Start(type, ground, road);
        s = StartFixture.Mission(s, s.Mission with { InitialUnits = new(s.Mission.InitialUnits.Append(StartFixture.Unit("source", ruin ? 19 : 5, StartFixture.B, 1))) });
        var state = Create(s); var at = atStart ? Origin : Target;
        state = state.With(state.Data with { Units = new(state.Data.Units.Select(u => u.Id.Value == "source" ? u with
            { Location = new UnitLocation.MapCellCase(at), Condition = new UnitCondition.DisablingCase(UnitActivity.Destroyed, Option<RecoveryState>.None) } : u)),
            Wrecks = ruin ? Seq<RuleWreck>.Empty : StartFixture.S(new RuleWreck(new("wreck:1"), at, new("source"), StartFixture.Type(5))),
            Ruins = ruin ? StartFixture.S(new RuleRuin(new("ruin:1"), at, new("source"), StartFixture.Type(19))) : Seq<RuleRuin>.Empty });
        StateIntegrity.Ensure(state); return state;
    }

    [Theory]
    [InlineData(5, false)] [InlineData(5, true)] [InlineData(1, false)] [InlineData(1, true)]
    [InlineData(2, false)] [InlineData(2, true)] [InlineData(4, false)] [InlineData(4, true)]
    public void Remnants_stop_vehicles_but_not_foot_infantry_even_on_roads(int type, bool ruin)
    {
        var state = ObjectState(type, ruin, road: true); var step = Move(state, Target); var after = Next(step);
        var stop = Assert.Single(step.Events.OfType<GameEvent.UnitMovedCase>()).Stop;
        if (type == 4) { Assert.IsType<MovementStop.ChosenEndCase>(stop); Move(state, Target, new Hex(2, 0)); }
        else
        {
            Assert.True(ruin ? stop is MovementStop.RuinCase : stop is MovementStop.WreckCase);
            Denied(state, RuleFailureCode.PathUnavailable, StartFixture.S(Target, new Hex(2, 0)));
        }
        Assert.Equal(state.Data.Wrecks, after.Data.Wrecks); Assert.Equal(state.Data.Ruins, after.Data.Ruins);
        Assert.Empty(step.Events.OfType<GameEvent.TerrainHazardCheckedCase>());
        var startInRest = ObjectState(type, ruin, atStart: true);
        Assert.Contains(Area(startInRest).Cells, c => c.Hex == Target); Move(startInRest, Target);
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void Coincident_remnant_and_ground_stop_causes_one_terrain_draw_and_gev_remains_separate(bool ruin)
    {
        var state = Face(ObjectState(2, ruin, ground: GroundKind.Forest), 6);
        var step = Move(state, Target); Assert.Single(step.Events.OfType<GameEvent.TerrainHazardCheckedCase>());
        var after = Next(step); Assert.IsType<MovementLegality.LegalCase>(MoveRules.Validate(End(End(after)), StartFixture.A, Mover, StartFixture.S(new Hex(2, 0))));
    }

    [Theory]
    [InlineData(true, false)] [InlineData(false, false)] [InlineData(true, true)] [InlineData(false, true)]
    public void Any_living_occupant_blocks_destination_and_transit_including_disabled(bool own, bool disabled)
    {
        var s = Start(); s = StartFixture.Mission(s, s.Mission with { InitialUnits = new(s.Mission.InitialUnits.Append(StartFixture.Unit("blocker", 5, own ? StartFixture.A : StartFixture.B, 1))) });
        var state = Create(s);
        if (disabled) state = state.With(state.Data with { Units = new(state.Data.Units.Select(u => u.Id.Value == "blocker" ? u with
            { Condition = new UnitCondition.DisablingCase(UnitActivity.Disabled, Option<RecoveryState>.Some(new RecoveryState.CombatCase(new(u.Owner, 2)))) } : u)) });
        Denied(state, RuleFailureCode.DestinationUnavailable, StartFixture.S(Target));
        Denied(state, RuleFailureCode.PathUnavailable, StartFixture.S(Target, new Hex(2, 0)));
        Assert.DoesNotContain(Area(state).Cells, c => c.Hex == Target);
        // Even a disconnected route selects the independently invalid explicit destination first (C1-CODE).
        Denied(state, RuleFailureCode.DestinationUnavailable, StartFixture.S(new Hex(7, 0), Target));
    }

    [Fact]
    public void Emergency_survivors_can_leave_and_stack_membership_follows_their_real_positions()
    {
        var s = Start(12);
        var originals = s.Mission.InitialUnits.Where(u => u.Id != Mover).Append(StartFixture.Unit("carrier", 12, StartFixture.A, 0))
            .Append(StartFixture.Carried("mover", 4, "carrier", 1)).Append(StartFixture.Carried("other", 4, "carrier", 1));
        s = StartFixture.Mission(s, s.Mission with { InitialUnits = new(originals) }); var state = Create(s);
        state = state.With(state.Data with { Units = new(state.Data.Units.Select(u => u.Id.Value switch
        {
            "carrier" => u with { Condition = new UnitCondition.DisablingCase(UnitActivity.Destroyed, Option<RecoveryState>.None) },
            "mover" or "other" => u with { Location = new UnitLocation.MapCellCase(Origin) }, _ => u
        })), EmergencyStacks = StartFixture.S(new EmergencyStack(Origin, new("carrier"), StartFixture.S(Mover, new UnitId("other")))),
            Wrecks = StartFixture.S(new RuleWreck(new("wreck:1"), Origin, new("carrier"), StartFixture.Type(12))) });
        var image = Image(state); Assert.Contains(Area(state).Cells, c => c.Hex == Target);
        var after = Next(Move(state, Target)); Assert.Equal(StartFixture.S(new UnitId("other")), Assert.Single(after.Data.EmergencyStacks).Members);
        Assert.Equal(image, Image(state)); Denied(after, RuleFailureCode.DestinationUnavailable, StartFixture.S(Origin));
        var otherStep = Applied(MoveRules.Apply(after, StartFixture.A, new("other"), StartFixture.S(new Hex(0, 1))));
        var empty = Next(otherStep); Assert.Empty(empty.Data.EmergencyStacks); Assert.Single(empty.Data.Wrecks);
    }

    [Fact]
    public void Nominal_areas_ignore_consumption_disabling_turn_phase_and_terminal_status_without_giving_actions()
    {
        var state = Create(2); var expected = Area(state); var image = Image(state);
        var disabled = Change(state, u => u with { Condition = new UnitCondition.DisablingCase(UnitActivity.Disabled, Option<RecoveryState>.Some(new RecoveryState.TerrainCase(new(StartFixture.A, 2)))),
            MovementUse = new(u.MovementUse.Select(m => m with { ActionsConsumed = 1, CostSpent = 1 })) });
        Assert.Equal(expected, Area(disabled)); Denied(disabled, RuleFailureCode.ActorUnavailable, StartFixture.S(Target));
        Assert.Equal(expected, Area(End(state)));
        var opponent = End(End(End(state))); Assert.Equal(expected, Area(opponent)); Denied(opponent, RuleFailureCode.InactiveSeat, StartFixture.S(Target));
        var finished = state.With(state.Data with { Turn = new TurnState.FinishedCase(state.Stamp, new MatchOutcome.WinnerCase(StartFixture.B, state.Start.Profile.GoalCheck, Option<GoalId>.None)) });
        Assert.Equal(expected, Area(finished)); Assert.Equal(image, Image(state));
        var ownGev = Area(state, MovementStage.Gev); Assert.Equal(2u, ownGev.NominalBudget); Assert.Equal(MovementStage.Gev, ownGev.Stage);
        Assert.Equal(ownGev, Area(opponent, MovementStage.Gev));
    }

    [Fact]
    public void Areas_require_a_live_owned_applicable_origin_before_disclosing_gev_type_and_cargo_cannot_move()
    {
        var state = Create(26);
        Assert.Equal(RuleFailureCode.ActorUnavailable, Assert.IsType<AreaQueryResult.Rejected>(MoveRules.Areas(state, StartFixture.B, Mover, MovementStage.Gev)).Rejection.Code);
        Assert.Equal(RuleFailureCode.ProfileActionUnsupported, Assert.IsType<AreaQueryResult.Rejected>(MoveRules.Areas(state, StartFixture.A, Mover, MovementStage.Gev)).Rejection.Code);
        var dead = Change(state, u => u with { Condition = new UnitCondition.DisablingCase(UnitActivity.Destroyed, Option<RecoveryState>.None) });
        Assert.Equal(RuleFailureCode.ActorUnavailable, Assert.IsType<AreaQueryResult.Rejected>(MoveRules.Areas(dead, StartFixture.A, Mover, MovementStage.Gev)).Rejection.Code);
        var s = Start(12); s = StartFixture.Mission(s, s.Mission with { InitialUnits = new(s.Mission.InitialUnits.Append(StartFixture.Carried("cargo", 4, "mover", 1))) }); state = Create(s);
        Assert.Equal(RuleFailureCode.ActorUnavailable, Assert.IsType<AreaQueryResult.Rejected>(MoveRules.Areas(state, StartFixture.A, new("cargo"), MovementStage.Movement)).Rejection.Code);
        Denied(state, RuleFailureCode.ActorUnavailable, StartFixture.S(Target), actor: new("cargo"));
    }

    [Fact]
    public void Current_changed_ground_is_used_and_previews_are_canonical_under_input_reordering()
    {
        var state = Create(2); var changed = state.With(state.Data with { Cells = new(state.Data.Cells.Reverse().Select(c => c.Hex == Target ? c with { TerrainId = new("Forest") } : c)), Units = new(state.Data.Units.Reverse()) });
        var image = Image(changed); var area = Area(changed); var destination = area.Cells.Single(c => c.Hex == Target).Preview;
        Assert.Equal(2u, destination.EntryCost); Assert.IsType<MovementStop.GroundCase>(destination.Stop); Assert.Single(destination.Risks);
        Assert.Equal(area.Cells.OrderBy(c => c.Hex.R).ThenBy(c => c.Hex.Q), area.Cells);
        foreach (var cell in area.Cells) Assert.Equal(cell.Preview, Assert.IsType<MovementLegality.LegalCase>(MoveRules.Validate(changed, StartFixture.A, Mover, cell.Preview.Path)).Preview);
        Assert.Equal(image, Image(changed));
    }

    [Fact]
    public void Movement_runs_neutral_mission_chain_before_goal_and_never_opens_a_wave_window()
    {
        var s = Start(); var afterEnd = new MissionTrigger(new("end-only"), ConditionMode.All,
            StartFixture.S<TriggerCondition>(new TriggerCondition.AtActivationCase(new(StartFixture.A, 1), Boundary.AfterActivation)),
            StartFixture.S<TriggerAction>(new TriggerAction.ChangeTerrainCase(Target, MissionTerrainTransition.OpenToRubble)), StartFixture.Rule("triggers.once"), TriggerRepeat.Once);
        s = StartFixture.Mission(s, s.Mission with { Triggers = StartFixture.S(afterEnd), Waves = StartFixture.S(StartFixture.Wave()) });
        var state = Create(s); var step = Move(state, Target); var after = Next(step);
        Assert.False(after.Data.Triggers[0].Fired); Assert.Empty(step.Events.OfType<GameEvent.TriggerFiredCase>()); Assert.Equal(state.Data.Waves, after.Data.Waves);
        Assert.Empty(step.Events.OfType<GameEvent.WaveAttemptedCase>());

        // Private stable fixture with a loss from another action, to exercise the shared non-boundary consequence chain.
        var trigger = afterEnd with { Id = new("loss"), Conditions = StartFixture.S<TriggerCondition>(new TriggerCondition.UnitDestroyedCase(new("defender"))),
            Actions = StartFixture.S<TriggerAction>(new TriggerAction.ChangeTerrainCase(new(6,5), MissionTerrainTransition.BridgeToRiver)) };
        s = StartFixture.Mission(s, s.Mission with { Triggers = StartFixture.S(afterEnd, trigger), Cells = new(s.Mission.Cells.Select(c => c.Hex == new Hex(6,5) ? c with { TerrainId = new("Bridge") } : c)) });
        state = Create(s); state = state.With(state.Data with { Units = new(state.Data.Units.Select(u => u.Id.Value == "defender" ? u with { Condition = new UnitCondition.DisablingCase(UnitActivity.Destroyed, Option<RecoveryState>.None) } : u)) });
        step = Move(state, Target); after = Next(step); Assert.Equal(state.Version+1, after.Version);
        Assert.False(after.Data.Triggers[0].Fired); Assert.True(after.Data.Triggers[1].Fired); Assert.IsType<TurnState.FinishedCase>(after.Data.Turn);
        Assert.IsType<GameEvent.UnitMovedCase>(step.Events[0]); Assert.IsType<GameEvent.MatchEndedCase>(step.Events[^1]); Assert.Empty(step.Events.OfType<GameEvent.WaveAttemptedCase>());
    }
}
