using Goblin.Contracts;
using Goblin.Rules.Missions;
using Goblin.Rules.Randomness;
using Goblin.Rules.State;
using Goblin.Rules.Tests.State;
using Goblin.Rules.Tests.Validation;
using Xunit;

namespace Goblin.Rules.Tests.Missions;

public sealed class MatchStartTests
{
    private static RngStart Random(ulong seed = 42) => new(Pcg32.Algorithm, Pcg32.Initialization, Pcg32.DieMapping, seed, 54);
    private static StartResult.CreatedCase Create(StartSnapshot s, ulong seed = 42) => Assert.IsType<StartResult.CreatedCase>(new MatchFactory(StartFixture.Bind(s)).CreateMatch(s, Random(seed)));
    private static RulesState State(StartResult.CreatedCase c) => Assert.IsType<RulesState>(c.State);
    private static MissionTrigger Trigger(string id, Seq<TriggerAction> actions, params TriggerCondition[] conditions) =>
        new(new TriggerId(id), ConditionMode.All, new(conditions.Length == 0 ? [new TriggerCondition.AtActivationCase(new(StartFixture.A, 1), Boundary.BeforeActivation)] : conditions), actions, StartFixture.Rule("triggers.once"), TriggerRepeat.Once);
    private static TriggerAction Activate(string id) => new TriggerAction.ActivateWaveCase(new WaveId(id));
    private static TriggerAction Terrain(int q, MissionTerrainTransition transition) => new TriggerAction.ChangeTerrainCase(new(q, 0), transition);
    private static StartSnapshot Mission(StartSnapshot s, Seq<ReinforcementWave>? waves = null, Seq<MissionTrigger>? triggers = null, params int[] bridges) =>
        StartFixture.Mission(s, s.Mission with
        {
            Waves = waves ?? s.Mission.Waves,
            Triggers = triggers ?? s.Mission.Triggers,
            Cells = new(s.Mission.Cells.Select(c => bridges.Contains(c.Hex.Q) && c.Hex.R == 0 ? c with { TerrainId = new("Bridge") } : c))
        });
    private static ReinforcementWave Wave(string id, string unit, int type = 5, params Hex[] cells) =>
        StartFixture.Wave(id, unit, type) with { Release = new WaveRelease.AutomaticCase(), Units = StartFixture.S(new WaveUnit(StartFixture.Unit(unit, type, StartFixture.A, 0) with { Placement = new InitialPlacement.WaveEntryCase() }, new(cells.Length == 0 ? [new Hex(6, 0)] : cells))) };
    private static RulesState OwnBegin(RulesState state, ulong number)
    {
        // Technical boundary-driver, not a claim that EndPhase/TimeExpired (#87) is implemented.
        state = Assert.IsType<RulesState>(ActivationBegin.Resolve(state, new(StartFixture.B, Phase.Movement, number - 1, number - 1)).Next);
        return Assert.IsType<RulesState>(ActivationBegin.Resolve(state.With(state.Data with { CompletedRounds = number - 1 }), new(StartFixture.A, Phase.Movement, number, number)).Next);
    }

    [Theory]
    [InlineData("Core", false)]
    [InlineData("Core", true)]
    [InlineData("CoreAndDefenders", false)]
    [InlineData("Elimination", false)]
    public void Actual_start_has_version_zero_full_projection_and_current_rng(string goal, bool secondStarts)
    {
        var s = StateFixture.Start(complete: true);
        GoalDefinition selected = goal switch
        {
            "CoreAndDefenders" => new GoalDefinition.CoreAndDefendersCase(new("goal"), StartFixture.A, StartFixture.B, new("core")),
            "Elimination" => new GoalDefinition.EliminationCase(new("goal"), StartFixture.S(StartFixture.A, StartFixture.B)),
            _ => s.Mission.Goal
        };
        if (goal == "Elimination") s = StartFixture.Mission(s, s.Mission with { InitialUnits = new(s.Mission.InitialUnits.Select(u => u.TypeId == StartFixture.Type(5) ? u with { Owner = StartFixture.B } : u)) });
        s = StartFixture.Mission(s, s.Mission with { Goal = selected, StartingSeat = secondStarts ? StartFixture.B : StartFixture.A });
        var created = Create(s); var state = State(created);
        Assert.Equal(0UL, state.Version); Assert.True(state.Data.BoundaryComplete); Assert.Empty(created.InitialEvents);
        Assert.Equal(StateFixture.Rng().Capture(), state.Data.Rng); Assert.Equal(0UL, state.Data.Counters.RawDraws);
        Assert.Equal(1UL, state.Activation(s.Mission.StartingSeat)); Assert.Equal(0UL, state.Activation(secondStarts ? StartFixture.A : StartFixture.B));
        Assert.Equal(26, StateProjection.Project(state, StateFixture.Match, StartFixture.A).Units.Count);
        var image = new StateCodec(state.Binding).Serialize(state);
        var loaded = Assert.IsType<StartResult.CreatedCase>(new MatchFactory(state.Binding).Deserialize(image, s));
        Assert.Empty(loaded.InitialEvents); Assert.Equal(image, new StateCodec(state.Binding).Serialize(State(loaded)));
    }

    [Fact]
    public void Invalid_start_or_rng_yields_only_existing_rejection_issues_without_partial_state()
    {
        var s = StateFixture.Start(); var factory = new MatchFactory(StartFixture.Bind(s));
        var bad = StartFixture.Mission(s, s.Mission with { InitialUnits = new(s.Mission.InitialUnits.Where(u => u.Owner != StartFixture.A)) });
        var rejected = Assert.IsType<StartResult.StartRejectedCase>(factory.CreateMatch(bad, Random()));
        Assert.Contains(rejected.Issues, i => i.Code == ValidationCode.InvalidRoster);
        foreach (var rng in new[] { Random() with { Algorithm = new("unknown") }, Random() with { Initialization = new("unknown") }, Random() with { DieMapping = new("unknown") }, Random() with { StreamId = ulong.MaxValue } })
            Assert.NotEmpty(Assert.IsType<StartResult.StartRejectedCase>(factory.CreateMatch(s, rng)).Issues);
        var a = Create(s); var b = Create(s); Assert.Equal(new StateCodec(State(a).Binding).Serialize(State(a)), new StateCodec(State(b).Binding).Serialize(State(b)));
        Assert.Empty(a.InitialEvents); Assert.Equal(StateFixture.Rng().Capture(), State(a).Data.Rng);
    }

    [Fact]
    public void Begin_release_enters_now_but_window_release_waits_and_duplicate_release_does_not_reset()
    {
        var s = StateFixture.Start(); var first = StartFixture.Wave("first", "one"); var late = StartFixture.Wave("late", "two");
        s = Mission(s, StartFixture.S(first, late), StartFixture.S(
            Trigger("begin", StartFixture.S(Activate("first"), Activate("first"))),
            Trigger("resolved", StartFixture.S(Activate("late")), new TriggerCondition.AtActivationCase(new(StartFixture.A, 1), Boundary.BeforeActivation), new TriggerCondition.WaveResolvedCase(first.Id, WaveTerminalStatus.Entered))));
        var created = Create(s); var state = State(created);
        Assert.Equal(new[] { "begin", "resolved" }, created.InitialEvents.OfType<GameEvent.TriggerFiredCase>().Select(t => t.TriggerId.Value));
        Assert.Equal("first", Assert.Single(created.InitialEvents.OfType<GameEvent.WaveEnteredCase>()).WaveId.Value);
        Assert.Equal(1u, state.Data.Waves[0].Attempts); Assert.Equal(0u, state.Data.Waves[1].Attempts);
        Assert.Equal(new ActivationRef(StartFixture.A, 2), Assert.IsType<Option<ActivationRef>.SomeCase>(state.Data.Waves[1].NextAttempt).Value);
        Assert.DoesNotContain(state.Data.Units, u => u.Id == new UnitId("two"));
        var image = new StateCodec(state.Binding).Serialize(state); var loaded = Assert.IsType<StartResult.CreatedCase>(new MatchFactory(state.Binding).Deserialize(image, s));
        Assert.Empty(loaded.InitialEvents); Assert.Equal(image, new StateCodec(state.Binding).Serialize(State(loaded)));
        var next = OwnBegin(State(loaded), 2); Assert.Equal(WaveStatus.Entered, next.Data.Waves[1].Status); Assert.All(next.Data.Triggers, t => Assert.True(t.Fired));
    }

    [Fact]
    public void Wave_search_backtracks_to_first_complete_vector_and_keeps_mission_wave_priority()
    {
        var x = Wave("z-first", "x"); x = x with
        {
            Units = StartFixture.S(
            x.Units[0] with { EntryCandidates = StartFixture.S(new Hex(6, 0), new Hex(7, 0)) },
            new WaveUnit(StartFixture.Unit("y", 5, StartFixture.A, 0) with { Placement = new InitialPlacement.WaveEntryCase() }, StartFixture.S(new Hex(6, 0))))
        };
        var y = Wave("a-second", "z", 5, new Hex(7, 0));
        var s = Mission(StateFixture.Start(), StartFixture.S(x, y)); var created = Create(s); var state = State(created);
        Assert.Equal(new Hex(7, 0), Assert.IsType<UnitLocation.MapCellCase>(state.Data.Units.Single(u => u.Id == new UnitId("x")).Location).Hex);
        Assert.Equal(new Hex(6, 0), Assert.IsType<UnitLocation.MapCellCase>(state.Data.Units.Single(u => u.Id == new UnitId("y")).Location).Hex);
        Assert.Equal(new[] { "z-first", "a-second" }, created.InitialEvents.OfType<GameEvent.WaveAttemptedCase>().Select(e => e.WaveId.Value));
        Assert.Equal(WaveStatus.Pending, state.Data.Waves[1].Status); Assert.Equal(1u, state.Data.Waves[1].Attempts);
        Assert.DoesNotContain(state.Data.Units, u => u.Id == new UnitId("z"));
    }

    [Fact]
    public void Blocked_wave_never_partly_enters_and_is_discarded_after_three_real_windows()
    {
        var wave = Wave("blocked", "x"); wave = wave with { Units = StartFixture.S(wave.Units[0], new WaveUnit(StartFixture.Unit("y", 5, StartFixture.A, 0) with { Placement = new InitialPlacement.WaveEntryCase() }, StartFixture.S(new Hex(0, 0)))) };
        var state = State(Create(Mission(StateFixture.Start(), StartFixture.S(wave))));
        Assert.Equal(1u, state.Data.Waves[0].Attempts); Assert.DoesNotContain(state.Data.Units, u => u.Id == new UnitId("x"));
        state = OwnBegin(state, 2); Assert.Equal(2u, state.Data.Waves[0].Attempts);
        state = OwnBegin(state, 3); Assert.Equal(3u, state.Data.Waves[0].Attempts); Assert.Equal(WaveStatus.Discarded, state.Data.Waves[0].Status); Assert.IsType<Option<ActivationRef>.NoneCase>(state.Data.Waves[0].NextAttempt);
        state = OwnBegin(state, 4); Assert.Equal(3u, state.Data.Waves[0].Attempts);
    }

    [Fact]
    public void No_attempt_before_release_or_earliest_and_wave_cargo_is_initialized_together()
    {
        var later = Wave("later", "later") with { Earliest = new(StartFixture.A, 3) };
        var carrier = Wave("carrier", "transport", 12);
        carrier = carrier with { Units = new(new[] { new WaveUnit(StartFixture.Carried("passenger", 4, "transport", 3), Seq<Hex>.Empty), carrier.Units[0] }) };
        var dormant = StartFixture.Wave("dormant", "dormant");
        var state = State(Create(Mission(StateFixture.Start(), StartFixture.S(later, carrier, dormant))));
        Assert.Equal(0u, state.Data.Waves[0].Attempts); Assert.Equal(0u, state.Data.Waves[2].Attempts); Assert.False(state.Data.Waves[2].Released);
        var passenger = state.Data.Units.Single(u => u.Id == new UnitId("passenger")); Assert.IsType<UnitLocation.CarriedByCase>(passenger.Location); Assert.Equal(3u, Assert.IsType<UnitCondition.SquadsCase>(passenger.Condition).Current);
        Assert.All(passenger.WeaponUse, w => Assert.Equal(0u, w.UsesConsumed)); Assert.IsType<Readiness.ReadyCase>(passenger.TransportTiming.PassengerFireReadiness);
        Assert.Equal(0UL, state.Data.Counters.RawDraws);
    }

    [Theory]
    [InlineData(5, false)]
    [InlineData(12, true)]
    public void Wave_checks_the_current_map_after_begin_bridge_collapse_without_entry_hazard(int type, bool enters)
    {
        var s = Mission(StateFixture.Start(), StartFixture.S(Wave("wave", "reserve", type)), StartFixture.S(Trigger("collapse", StartFixture.S(Terrain(6, MissionTerrainTransition.BridgeToRiver)))), 6);
        var created = Create(s); var state = State(created);
        Assert.Equal(enters ? WaveStatus.Entered : WaveStatus.Pending, state.Data.Waves[0].Status);
        Assert.Equal(enters, state.Data.Units.Any(u => u.Id == new UnitId("reserve"))); Assert.Empty(created.InitialEvents.OfType<GameEvent.TerrainHazardCheckedCase>()); Assert.Equal(0UL, state.Data.Counters.RawDraws);
        Assert.IsType<GameEvent.TriggerFiredCase>(created.InitialEvents[0]); Assert.IsType<GameEvent.TerrainChangedCase>(created.InitialEvents[1]);
    }

    [Fact]
    public void Goal_waits_for_entire_begin_including_reinforcements_after_loss_of_last_attacker()
    {
        var s = Mission(StateFixture.Start(), StartFixture.S(Wave("rescue", "reserve")), StartFixture.S(Trigger("collapse", StartFixture.S(Terrain(0, MissionTerrainTransition.BridgeToRiver)))), 0);
        var created = Create(s); var state = State(created);
        Assert.IsType<TurnState.RunningCase>(state.Data.Turn); Assert.Equal(UnitActivity.Destroyed, state.Activity(state.Data.Units.Single(u => u.Id == new UnitId("attacker"))));
        Assert.Contains(state.Data.Units, u => u.Id == new UnitId("reserve")); Assert.Empty(created.InitialEvents.OfType<GameEvent.MatchEndedCase>());
    }

    [Theory]
    [InlineData("Core")]
    [InlineData("CoreAndDefenders")]
    [InlineData("Elimination")]
    public void Initial_terminal_result_uses_survival_priority_after_all_effects(string goal)
    {
        var s = StateFixture.Start(); GoalDefinition selected = goal switch
        {
            "CoreAndDefenders" => new GoalDefinition.CoreAndDefendersCase(new("goal"), StartFixture.A, StartFixture.B, new("core")),
            "Elimination" => new GoalDefinition.EliminationCase(new("goal"), StartFixture.S(StartFixture.A, StartFixture.B)),
            _ => s.Mission.Goal
        };
        s = StartFixture.Mission(s, s.Mission with { Goal = selected });
        s = Mission(s, triggers: StartFixture.S(Trigger("collapse", StartFixture.S(Terrain(0, MissionTerrainTransition.BridgeToRiver), Terrain(2, MissionTerrainTransition.BridgeToRiver), Terrain(4, MissionTerrainTransition.BridgeToRiver)))), bridges: [0, 2, 4]);
        var created = Create(s); var ended = Assert.IsType<TurnState.FinishedCase>(State(created).Data.Turn);
        if (goal == "Elimination") Assert.IsType<MatchOutcome.DrawCase>(ended.Outcome); else Assert.Equal(StartFixture.B, Assert.IsType<MatchOutcome.WinnerCase>(ended.Outcome).SeatId);
        Assert.IsType<GameEvent.MatchEndedCase>(created.InitialEvents.Last()); Assert.Single(created.InitialEvents.OfType<GameEvent.MatchEndedCase>()); Assert.Equal(0UL, State(created).Version);
    }

    [Theory]
    [InlineData(12)]
    [InlineData(18)]
    public void Bridge_collapse_keeps_skimmer_cargo_but_destroys_forge_and_loaded_drones(int type)
    {
        var s = StateFixture.Start(); var carrier = StartFixture.Unit("carrier", type, StartFixture.A, 0);
        var cargo = type == 12 ? StartFixture.Carried("cargo", 4, "carrier", 3) : StartFixture.Carried("cargo", 14, "carrier", bay: "bay-0");
        s = StartFixture.Mission(s, s.Mission with { InitialUnits = new(s.Mission.InitialUnits.Where(u => u.Id != new UnitId("attacker")).Concat([carrier, cargo, StartFixture.Unit("survivor", 5, StartFixture.A, 1)])) });
        s = Mission(s, triggers: StartFixture.S(Trigger("collapse", StartFixture.S(Terrain(0, MissionTerrainTransition.BridgeToRiver)))), bridges: [0]);
        var created = Create(s); var state = State(created); var root = state.Data.Units.Single(u => u.Id == carrier.Id);
        Assert.Equal(type == 12 ? UnitActivity.Active : UnitActivity.Destroyed, state.Activity(root));
        Assert.Equal(type == 12 ? UnitActivity.Active : UnitActivity.Destroyed, state.Activity(state.Data.Units.Single(u => u.Id == cargo.Id)));
        if (type == 18)
        {
            var condition = Assert.IsType<UnitCondition.SystemCase>(root.Condition); Assert.Equal(45u, condition.Treads); Assert.IsType<Option<EnvironmentLoss>.SomeCase>(condition.EnvironmentLoss);
            Assert.All(condition.Modules.OfType<ComponentState.WeaponCase>(), w => Assert.Equal(ModuleLife.Intact, w.Life)); Assert.Empty(created.InitialEvents.OfType<GameEvent.WeaponDestroyedCase>());
            Assert.Equal(2, created.InitialEvents.OfType<GameEvent.UnitDestroyedCase>().Count());
        }
        Assert.Empty(state.Data.Wrecks); Assert.Empty(state.Data.Ruins); Assert.Equal(0UL, state.Data.Counters.RawDraws);
    }

    [Fact]
    public void All_26_standard_models_have_the_chosen_bridge_survival_without_fabricated_slot_damage()
    {
        var s = StateFixture.Start(complete: true);
        s = StartFixture.Mission(s, s.Mission with { Cells = new(s.Mission.Cells.Select(c => c with { TerrainId = new("Bridge") })), Triggers = StartFixture.S(Trigger("collapse", new(s.Mission.InitialUnits.Select(u => (TriggerAction)new TriggerAction.ChangeTerrainCase(((InitialPlacement.MapCellCase)u.Placement).Hex, MissionTerrainTransition.BridgeToRiver))))) });
        var created = Create(s); var state = State(created); var survivors = new[] { 2, 10, 11, 12, 15, 26 }.Select(StartFixture.Type).ToHashSet();
        Assert.All(state.Data.Units, u => Assert.Equal(survivors.Contains(u.TypeId) ? UnitActivity.Active : UnitActivity.Destroyed, state.Activity(u)));
        Assert.Empty(state.Data.Wrecks); Assert.Empty(state.Data.Ruins); Assert.Empty(created.InitialEvents.OfType<GameEvent.TreadsLostCase>()); Assert.Equal(0UL, state.Data.Counters.RawDraws);
        Assert.Equal(StartFixture.A, Assert.IsType<MatchOutcome.WinnerCase>(Assert.IsType<TurnState.FinishedCase>(state.Data.Turn).Outcome).SeatId);
        var image = new StateCodec(state.Binding).Serialize(state); Assert.Empty(Assert.IsType<StartResult.CreatedCase>(new MatchFactory(state.Binding).Deserialize(image, s)).InitialEvents);
    }

    [Fact]
    public void Wrong_from_skips_only_that_action_consumes_once_and_continues_without_rng_or_material()
    {
        var s = StateFixture.Start(); s = StartFixture.Mission(s, s.Mission with { TurnLimit = Option<MissionTurnLimit>.Some(new(5)) });
        s = Mission(s, triggers: StartFixture.S(Trigger("skip", StartFixture.S(Terrain(0, MissionTerrainTransition.ForestToOpen), new TriggerAction.RemoveTurnLimitCase(), Terrain(0, MissionTerrainTransition.OpenToRubble)))));
        var created = Create(s); var state = State(created);
        Assert.Equal(0u, Assert.Single(created.InitialEvents.OfType<GameEvent.TriggerActionSkippedCase>()).ActionIndex);
        Assert.IsType<Option<MissionTurnLimit>.NoneCase>(state.Data.Limit); Assert.True(state.Data.Triggers[0].Fired); Assert.Equal(new TerrainId("Rubble"), state.Data.Cells.Single(c => c.Hex == new Hex(0, 0)).TerrainId);
        Assert.Equal(0UL, state.Data.Counters.RawDraws); Assert.Equal(UnitActivity.Active, state.Activity(state.Data.Units.Single(u => u.Id == new UnitId("attacker"))));
        Assert.Single(created.InitialEvents.OfType<GameEvent.TriggerFiredCase>());
    }

    [Fact]
    public void Unentered_unit_is_not_destroyed_and_begin_time_does_not_latch_after_the_boundary()
    {
        var wave = StartFixture.Wave("sleeping", "not-there");
        var trigger = Trigger("not-destroyed", StartFixture.S<TriggerAction>(new TriggerAction.RemoveTurnLimitCase()), new TriggerCondition.UnitDestroyedCase(new("not-there")));
        var end = Trigger("wrong-time", StartFixture.S<TriggerAction>(new TriggerAction.RemoveTurnLimitCase()), new TriggerCondition.AtActivationCase(new(StartFixture.A, 1), Boundary.AfterActivation));
        var s = Mission(StateFixture.Start(), StartFixture.S(wave), StartFixture.S(trigger, end)); var state = State(Create(s));
        Assert.All(state.Data.Triggers, t => Assert.False(t.Fired)); Assert.Equal(0u, state.Data.Waves[0].Attempts);
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Core_and_core_with_defenders_remain_distinct_at_start(bool requireDefenders)
    {
        var s = StateFixture.Start();
        if (requireDefenders) s = StartFixture.Mission(s, s.Mission with { Goal = new GoalDefinition.CoreAndDefendersCase(new("goal"), StartFixture.A, StartFixture.B, new("core")) });
        s = Mission(s, triggers: StartFixture.S(Trigger("core-loss", StartFixture.S(Terrain(4, MissionTerrainTransition.BridgeToRiver)))), bridges: [4]);
        var created = Create(s);
        if (requireDefenders) Assert.IsType<TurnState.RunningCase>(State(created).Data.Turn);
        else Assert.Equal(StartFixture.A, Assert.IsType<MatchOutcome.WinnerCase>(Assert.IsType<TurnState.FinishedCase>(State(created).Data.Turn).Outcome).SeatId);
    }

    [Theory]
    [InlineData(0UL)]
    [InlineData(1UL)]
    [InlineData(42UL)]
    public void Recovery_is_automatic_first_then_terrain_by_id_and_preserves_other_rights(ulong seed)
    {
        var start = StateFixture.Start(); start = StartFixture.Mission(start, start.Mission with
        {
            InitialUnits = StartFixture.S(
            StartFixture.Unit("z-auto", 5, StartFixture.A, 0), StartFixture.Unit("b-terrain", 6, StartFixture.A, 1), StartFixture.Unit("a-terrain", 5, StartFixture.A, 2), StartFixture.Unit("core", 23, StartFixture.B, 4))
        });
        var state = State(Create(start, seed));
        state = state.With(state.Data with
        {
            Units = new(state.Data.Units.Select(u => u.Owner != StartFixture.A ? u : u with
            {
                Condition = new UnitCondition.DisablingCase(UnitActivity.Disabled, Option<RecoveryState>.Some(u.Id.Value == "z-auto" ? new RecoveryState.CombatCase(new(StartFixture.A, 2)) : new RecoveryState.TerrainCase(new(StartFixture.A, 2)))),
                WeaponUse = new(u.WeaponUse.Select(w => w with { UsesConsumed = 1 })),
                TransportTiming = u.TransportTiming with { PassengerFireReadiness = new Readiness.FromCase(new(StartFixture.A, 3)) }
            }))
        });
        state = Assert.IsType<RulesState>(ActivationBegin.Resolve(state, new(StartFixture.B, Phase.Movement, 1, 1)).Next);
        var before = new StateCodec(state.Binding).Serialize(state);
        var step = ActivationBegin.Resolve(state.With(state.Data with { CompletedRounds = 1 }), new(StartFixture.A, Phase.Movement, 2, 2));
        var after = Assert.IsType<RulesState>(step.Next);
        Assert.Equal(before, new StateCodec(state.Binding).Serialize(state));
        Assert.Equal("z-auto", Assert.IsType<GameEvent.UnitRecoveredCase>(step.Events[0]).UnitId.Value);
        var hazards = step.Events.OfType<GameEvent.TerrainHazardCheckedCase>().ToArray(); Assert.Equal(new[] { "a-terrain", "b-terrain" }, hazards.Select(h => h.UnitId.Value));
        var rng = ((RngCreation.Ready)Pcg32.Create(Random(seed))).Generator;
        var first = DieRoller.Roll(rng); var second = DieRoller.Roll(first.Next);
        Assert.Equal(new[] { first.Face, second.Face }, hazards.Select(h => h.Die)); Assert.Equal(second.Next.Capture(), after.Data.Rng);
        Assert.Equal(first.RawDraws + second.RawDraws, after.Data.Counters.RawDraws); Assert.Equal(2UL, after.Data.Counters.LogicalRolls);
        foreach (var h in hazards)
        {
            var u = after.Data.Units.Single(u => u.Id == h.UnitId);
            Assert.Equal(h.Die <= 2 ? UnitActivity.Disabled : UnitActivity.Active, after.Activity(u));
            if (h.Die <= 2) Assert.Equal(new ActivationRef(StartFixture.A, 3), Assert.IsType<RecoveryState.TerrainCase>(Assert.IsType<Option<RecoveryState>.SomeCase>(Assert.IsType<UnitCondition.DisablingCase>(u.Condition).Recovery).Value).NextCheck);
        }
        Assert.All(after.Data.Units.Where(u => u.Owner == StartFixture.A), u =>
        {
            Assert.All(u.WeaponUse, w => Assert.Equal(0u, w.UsesConsumed));
            Assert.False(after.Ready(u.Owner, u.TransportTiming.PassengerFireReadiness));
        });
    }

    [Fact]
    public void Begin_conditions_are_rechecked_within_chain_but_never_latched_into_later_begins()
    {
        var s = StateFixture.Start();
        var notYet = Trigger("not-latched", StartFixture.S<TriggerAction>(new TriggerAction.RemoveTurnLimitCase()), new TriggerCondition.AtActivationCase(new(StartFixture.A, 1), Boundary.BeforeActivation), new TriggerCondition.UnitDestroyedCase(new("core")));
        var later = Trigger("later-collapse", StartFixture.S(Terrain(4, MissionTerrainTransition.BridgeToRiver)), new TriggerCondition.AtActivationCase(new(StartFixture.A, 2), Boundary.BeforeActivation));
        s = StartFixture.Mission(s, s.Mission with { Goal = new GoalDefinition.CoreAndDefendersCase(new("goal"), StartFixture.A, StartFixture.B, new("core")), TurnLimit = Option<MissionTurnLimit>.Some(new(5)) });
        s = Mission(s, triggers: StartFixture.S(notYet, later), bridges: [4]);
        var state = State(Create(s)); Assert.False(state.Data.Triggers[0].Fired);
        state = OwnBegin(state, 2); Assert.False(state.Data.Triggers[0].Fired); Assert.True(state.Data.Triggers[1].Fired); Assert.IsType<Option<MissionTurnLimit>.SomeCase>(state.Data.Limit);
        // Same loss inside A1's complete chain does satisfy the earlier array entry on the next rescan.
        later = later with { Conditions = StartFixture.S<TriggerCondition>(new TriggerCondition.AtActivationCase(new(StartFixture.A, 1), Boundary.BeforeActivation)) };
        var created = Create(Mission(s, triggers: StartFixture.S(notYet, later)));
        Assert.Equal(new[] { "later-collapse", "not-latched" }, created.InitialEvents.OfType<GameEvent.TriggerFiredCase>().Select(t => t.TriggerId.Value));
        Assert.IsType<Option<MissionTurnLimit>.NoneCase>(State(created).Data.Limit);
    }

    [Theory]
    [InlineData(GroundKind.Forest, MissionTerrainTransition.ForestToOpen, GroundKind.Open)]
    [InlineData(GroundKind.Rubble, MissionTerrainTransition.RubbleToOpen, GroundKind.Open)]
    [InlineData(GroundKind.Crater, MissionTerrainTransition.CraterToOpen, GroundKind.Open)]
    [InlineData(GroundKind.Open, MissionTerrainTransition.OpenToRubble, GroundKind.Rubble)]
    public void Nonbridge_transitions_change_only_terrain_without_damage_hazard_or_road_changes(GroundKind from, MissionTerrainTransition transition, GroundKind to)
    {
        var s = StateFixture.Start();
        s = StartFixture.Mission(s, s.Mission with { Cells = new(s.Mission.Cells.Select(c => c.Hex == new Hex(0, 0) ? c with { TerrainId = new(from.ToString()), Road = true } : c)) });
        s = Mission(s, triggers: StartFixture.S(Trigger("terrain", StartFixture.S(Terrain(0, transition)))));
        var created = Create(s); var state = State(created); var cell = state.Data.Cells.Single(c => c.Hex == new Hex(0, 0));
        Assert.Equal(new TerrainId(to.ToString()), cell.TerrainId); Assert.True(cell.Road); Assert.Equal(0UL, state.Data.Counters.RawDraws);
        Assert.Equal(UnitActivity.Active, state.Activity(state.Data.Units.Single(u => u.Id == new UnitId("attacker"))));
        Assert.Collection(created.InitialEvents, e => Assert.IsType<GameEvent.TriggerFiredCase>(e), e => Assert.IsType<GameEvent.TerrainChangedCase>(e));
    }

    [Fact]
    public void Trusted_transition_binding_rejects_ambiguous_ground_definitions()
    {
        var reference = StateFixture.Start(); var open = reference.Terrain.Single(t => t.Ground == GroundKind.Open);
        reference = reference with { Terrain = new(reference.Terrain.Append(open with { Id = new("another-open") })) };
        Assert.Throws<ArgumentException>(() => StartFixture.Bind(reference));
    }

    [Fact]
    public void Existing_wrecks_and_ruins_sink_once_without_reward_or_recreation_on_load()
    {
        var s = StateFixture.Start(); s = StartFixture.Mission(s, s.Mission with
        {
            InitialUnits = new(s.Mission.InitialUnits.Append(StartFixture.Unit("ruin-source", 19, StartFixture.A, 3)).Append(StartFixture.Unit("survivor", 5, StartFixture.A, 1)))
        });
        s = Mission(s, triggers: StartFixture.S(Trigger("collapse", StartFixture.S(Terrain(0, MissionTerrainTransition.BridgeToRiver), Terrain(3, MissionTerrainTransition.BridgeToRiver)), new TriggerCondition.AtActivationCase(new(StartFixture.A, 2), Boundary.BeforeActivation))), bridges: [0, 3]);
        var state = State(Create(s));
        state = state.With(state.Data with
        {
            Units = new(state.Data.Units.Select(u => u.Id.Value is "attacker" or "ruin-source" ? u with { Condition = new UnitCondition.DisablingCase(UnitActivity.Destroyed, Option<RecoveryState>.None) } : u)),
            Wrecks = StartFixture.S(new RuleWreck(new("wreck:1"), new(0, 0), new("attacker"), StartFixture.Type(5))),
            Ruins = StartFixture.S(new RuleRuin(new("ruin:1"), new(3, 0), new("ruin-source"), StartFixture.Type(19)))
        });
        state = Assert.IsType<RulesState>(ActivationBegin.Resolve(state, new(StartFixture.B, Phase.Movement, 1, 1)).Next);
        var step = ActivationBegin.Resolve(state.With(state.Data with { CompletedRounds = 1 }), new(StartFixture.A, Phase.Movement, 2, 2));
        state = Assert.IsType<RulesState>(step.Next); Assert.Empty(state.Data.Wrecks); Assert.Empty(state.Data.Ruins);
        Assert.Single(step.Events.OfType<GameEvent.WreckRemovedCase>()); Assert.Single(step.Events.OfType<GameEvent.RuinRemovedCase>());
        Assert.Empty(step.Events.OfType<GameEvent.MaterialChangedCase>()); Assert.Empty(step.Events.OfType<GameEvent.WreckCreatedCase>()); Assert.Empty(step.Events.OfType<GameEvent.RuinCreatedCase>());
        var image = new StateCodec(state.Binding).Serialize(state); var restored = Assert.IsType<StartResult.CreatedCase>(new MatchFactory(state.Binding).Deserialize(image, s));
        Assert.Empty(restored.InitialEvents); Assert.Equal(image, new StateCodec(state.Binding).Serialize(State(restored)));
    }

    [Fact]
    public void Begin_cannot_repeat_an_activation_restore_its_rights_or_skip_a_seat()
    {
        var state = State(Create(StateFixture.Start())); var codec = new StateCodec(state.Binding); var image = codec.Serialize(state);
        Assert.Throws<ArgumentException>(() => ActivationBegin.Resolve(state, state.Stamp));
        Assert.Throws<ArgumentException>(() => ActivationBegin.Resolve(state, new(StartFixture.B, Phase.Movement, 2, 2)));
        Assert.Throws<ArgumentException>(() => ActivationBegin.Resolve(state, new(StartFixture.B, Phase.Movement, 2, 1)));
        Assert.Equal(image, codec.Serialize(state));
    }

    [Theory]
    [InlineData("blocked-last")]
    [InlineData("hall-bottleneck")]
    [InlineData("dense-feasible")]
    public async Task Large_valid_waves_finish_without_enumerating_permutations(string kind)
    {
        var cells = Enumerable.Range(0, 13).Select(i => new Hex(i % 8, 3 + i / 8)).ToArray();
        WaveUnit Entry(string id, Hex[] choices) => new(StartFixture.Unit(id, 5, StartFixture.A, 0) with { Placement = new InitialPlacement.WaveEntryCase() }, new(choices));
        var entries = Enumerable.Range(0, 12).Select(i => Entry($"reserve-{i}", kind == "hall-bottleneck" ? (i < 10 ? cells.Take(9).ToArray() : cells.Skip(9).Take(3).ToArray()) : cells)).ToList();
        if (kind == "blocked-last") entries.Add(Entry("blocked", [new(0, 0)]));
        var wave = Wave("large", "unused") with { Units = new(entries) };
        var s = Mission(StateFixture.Start(), StartFixture.S(wave));
        // Timeout is a generous regression guard, not a millisecond performance claim or a new game limit.
        var created = await Task.Run(() => Create(s), TestContext.Current.CancellationToken).WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
        var state = State(created); var entered = kind == "dense-feasible";
        Assert.Equal(entered ? WaveStatus.Entered : WaveStatus.Pending, state.Data.Waves[0].Status); Assert.Equal(1u, state.Data.Waves[0].Attempts);
        Assert.Equal(entered ? 12 : 0, state.Data.Units.Count(u => u.Id.Value.StartsWith("reserve-", StringComparison.Ordinal)));
        if (entered)
            for (var index = 0; index < 12; index++) Assert.Equal(cells[index], Assert.IsType<UnitLocation.MapCellCase>(state.Data.Units.Single(u => u.Id == new UnitId($"reserve-{index}")).Location).Hex);
        Assert.Equal(0UL, state.Data.Counters.RawDraws);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Remnants_do_not_occupy_wave_entry_or_turn_placement_into_movement(bool ruin)
    {
        var s = StateFixture.Start(); var source = StartFixture.Unit("source", ruin ? 19 : 6, StartFixture.A, 6);
        s = StartFixture.Mission(s, s.Mission with { InitialUnits = new(s.Mission.InitialUnits.Append(source)) });
        s = Mission(s, StartFixture.S(Wave("entry", "reserve") with { Earliest = new(StartFixture.A, 2) }));
        var state = State(Create(s));
        state = state.With(state.Data with { Units = new(state.Data.Units.Select(u => u.Id == source.Id ? u with { Condition = new UnitCondition.DisablingCase(UnitActivity.Destroyed, Option<RecoveryState>.None) } : u)) });
        state = ruin ? state.With(state.Data with { Ruins = StartFixture.S(new RuleRuin(new("ruin:1"), new(6, 0), source.Id, source.TypeId)) }) :
            state.With(state.Data with { Wrecks = StartFixture.S(new RuleWreck(new("wreck:1"), new(6, 0), source.Id, source.TypeId)) });
        state = OwnBegin(state, 2);
        Assert.Equal(WaveStatus.Entered, state.Data.Waves[0].Status);
        var reserve = state.Data.Units.Single(u => u.Id == new UnitId("reserve")); Assert.Equal(new Hex(6, 0), Assert.IsType<UnitLocation.MapCellCase>(reserve.Location).Hex);
        Assert.All(reserve.MovementUse, m => { Assert.Equal(0u, m.ActionsConsumed); Assert.Equal(0u, m.CostSpent); });
        Assert.Equal(1, state.Data.Ruins.Count + state.Data.Wrecks.Count); Assert.Equal(0UL, state.Data.Counters.RawDraws);
    }

    [Fact]
    public void Living_emergency_survivors_block_wave_entry_even_when_their_carrier_is_dead()
    {
        var s = StateFixture.Start(); s = StartFixture.Mission(s, s.Mission with
        {
            InitialUnits = new(s.Mission.InitialUnits.Concat([
            StartFixture.Unit("carrier", 12, StartFixture.A, 6), StartFixture.Carried("inf-a", 4, "carrier", 1), StartFixture.Carried("inf-b", 15, "carrier", 2)]))
        });
        s = Mission(s, StartFixture.S(Wave("entry", "reserve") with { Earliest = new(StartFixture.A, 2) }));
        var state = State(Create(s));
        // Technical post-loss boundary fixture; full combat/transport execution belongs to M2.
        state = state.With(state.Data with
        {
            Units = new(state.Data.Units.Select(u => u.Id.Value switch
            {
                "carrier" => u with { Condition = new UnitCondition.DisablingCase(UnitActivity.Destroyed, Option<RecoveryState>.None) },
                "inf-a" or "inf-b" => u with { Location = new UnitLocation.MapCellCase(new(6, 0)) },
                _ => u
            })),
            EmergencyStacks = StartFixture.S(new EmergencyStack(new(6, 0), new("carrier"), StartFixture.S(new UnitId("inf-a"), new UnitId("inf-b"))))
        });
        new StateCodec(state.Binding).Serialize(state);
        state = OwnBegin(state, 2); Assert.Equal(WaveStatus.Pending, state.Data.Waves[0].Status); Assert.Equal(1u, state.Data.Waves[0].Attempts);
        Assert.DoesNotContain(state.Data.Units, u => u.Id == new UnitId("reserve")); Assert.Equal(2, state.Data.EmergencyStacks[0].Members.Count);
    }

}
