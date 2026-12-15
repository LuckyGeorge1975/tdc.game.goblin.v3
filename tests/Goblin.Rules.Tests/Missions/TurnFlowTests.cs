using Goblin.Contracts;
using Goblin.Rules.Missions;
using Goblin.Rules.Randomness;
using Goblin.Rules.State;
using Goblin.Rules.Tests.State;
using Goblin.Rules.Tests.Validation;
using Xunit;

namespace Goblin.Rules.Tests.Missions;

public sealed class TurnFlowTests
{
    private static StartSnapshot Start(string goal = "Core", ulong? limit = null, bool clock = false, bool secondStarts = false)
    {
        var s = StartFixture.Create();
        s = s with { Profile = s.Profile with { Clock = clock ? new ClockPolicy.PerActivationCase(new(120_000), DisconnectPolicy.KeepClockRunning) : new ClockPolicy.NoClockCase() } };
        GoalDefinition selected = goal switch
        {
            "CoreAndDefenders" => new GoalDefinition.CoreAndDefendersCase(new("goal"), StartFixture.A, StartFixture.B, new("core")),
            "Elimination" => new GoalDefinition.EliminationCase(new("goal"), StartFixture.S(StartFixture.A, StartFixture.B)),
            _ => s.Mission.Goal
        };
        return StartFixture.Mission(s, s.Mission with { Goal = selected, StartingSeat = secondStarts ? StartFixture.B : StartFixture.A, TurnLimit = limit is { } n ? Option<MissionTurnLimit>.Some(new(n)) : Option<MissionTurnLimit>.None, Seats = secondStarts ? new(s.Mission.Seats.Reverse()) : s.Mission.Seats });
    }
    private static RulesState Create(StartSnapshot s) => Assert.IsType<RulesState>(Assert.IsType<StartResult.CreatedCase>(new MatchFactory(StartFixture.Bind(s)).CreateMatch(s, new(Pcg32.Algorithm, Pcg32.Initialization, Pcg32.DieMapping, 42, 54))).State);
    private static RuleStep Applied(ApplyResult result) => Assert.IsType<ApplyResult.AppliedCase>(result).Step;
    private static RulesState Next(RuleStep step) => Assert.IsType<RulesState>(step.Next);
    private static RuleStep End(RulesState state) => Applied(TurnFlow.EndPhase(state, state.Stamp.ActiveSeat));
    private static RulesState Ends(RulesState state, int count) { for (var i = 0; i < count; i++) state = Next(End(state)); return state; }
    private static HostStateImage Image(RulesState state) => new StateCodec(state.Binding).Serialize(state);
    private static void Rejected(RulesState state, RuleFailureCode code, Func<ApplyResult> action)
    { var image = Image(state); Assert.Equal(code, Assert.IsType<ApplyResult.RejectedCase>(action()).Rejection.Code); Assert.Equal(image, Image(state)); }
    private static MissionTrigger Trigger(string id, SeatId seat, ulong activation, Boundary boundary, params TriggerAction[] actions) => new(new(id), ConditionMode.All, StartFixture.S<TriggerCondition>(new TriggerCondition.AtActivationCase(new(seat, activation), boundary)), new(actions), StartFixture.Rule("triggers.once"), TriggerRepeat.Once);
    private static StartSnapshot Mission(StartSnapshot s, Seq<MissionTrigger> triggers, Seq<ReinforcementWave>? waves = null, params int[] bridges) => StartFixture.Mission(s, s.Mission with
    {
        Triggers = triggers,
        Waves = waves ?? s.Mission.Waves,
        Cells = new(s.Mission.Cells.Select(c => c.Hex.R == 0 && bridges.Contains(c.Hex.Q) ? c with { TerrainId = new("Bridge") } : c))
    });
    private static TriggerAction Collapse(int q) => new TriggerAction.ChangeTerrainCase(new(q, 0), MissionTerrainTransition.BridgeToRiver);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Both_sides_follow_all_three_phases_with_one_version_per_step_and_no_rng(bool secondStarts)
    {
        var state = Create(Start(secondStarts: secondStarts)); var first = state.Stamp.ActiveSeat; var second = first == StartFixture.A ? StartFixture.B : StartFixture.A;
        var expected = new[] { new TurnStamp(first, Phase.Fire, 1, 1), new(first, Phase.Gev, 1, 1), new(second, Phase.Movement, 1, 1), new(second, Phase.Fire, 1, 1), new(second, Phase.Gev, 1, 1), new(first, Phase.Movement, 2, 2) };
        for (var index = 0; index < expected.Length; index++)
        {
            var before = state; var image = Image(before); var step = End(state); state = Next(step);
            Assert.Equal(expected[index], state.Stamp); Assert.Equal((ulong)index + 1, state.Version); Assert.Equal(image, Image(before));
            var transition = Assert.Single(step.Events.OfType<GameEvent.PhaseChangedCase>()); Assert.Equal(before.Stamp, transition.Before); Assert.Equal(state.Data.Turn, transition.After);
            Assert.Equal(index == 5 ? 1UL : 0UL, state.Data.CompletedRounds); Assert.True(state.Data.BoundaryComplete);
        }
        Assert.Equal(0UL, state.Data.Counters.RawDraws); Assert.Equal(StateFixture.Rng().Capture(), state.Data.Rng);
    }

    [Fact]
    public void Rights_persist_between_phases_and_reset_only_on_the_owners_next_begin()
    {
        var start = StateFixture.Start(complete: true); start = StartFixture.Seal(start with { Profile = start.Profile with { Clock = new ClockPolicy.PerActivationCase(new(120_000), DisconnectPolicy.KeepClockRunning) } });
        var state = Create(start);
        state = state.With(state.Data with
        {
            Units = new(state.Data.Units.Select(u => u.TypeId.Value switch
        {
            "U05" => u with { WeaponUse = new(u.WeaponUse.Select(w => w with { UsesConsumed = 1, LastTarget = Option<TargetRef>.Some(new TargetRef.UnitCase(new("core"))) })), MovementUse = new(u.MovementUse.Select(m => m with { ActionsConsumed = 1, CostSpent = 2 })) },
            "U13" => u with { WeaponUse = new(u.WeaponUse.Select(w => w with { UsesConsumed = 1, Ammunition = new AmmunitionState.MissionRemainingCase(0) })) },
            "U12" => u with { CarrierUse = u.CarrierUse with { DroneTransfersConsumed = 1 } },
            "U16" => u with { EngineeringUse = new(new PastActivation.AtCase(new(StartFixture.A, 1))) },
            "U14" => u with { TransportTiming = u.TransportTiming with { PassengerFireReadiness = new Readiness.FromCase(new(StartFixture.A, 3)) } },
            _ => u
        }))
        });
        var fire = Next(End(state)); var tank = fire.Data.Units.Single(u => u.TypeId == StartFixture.Type(5)); Assert.Equal(1u, tank.WeaponUse[0].UsesConsumed); Assert.Equal(1u, tank.MovementUse[0].ActionsConsumed);
        var other = Next(Applied(TurnFlow.TimeExpired(fire, new(StartFixture.A, 1)))); Assert.Equal(StartFixture.B, other.Stamp.ActiveSeat); Assert.Equal(1u, other.Data.Units.Single(u => u.TypeId == StartFixture.Type(5)).WeaponUse[0].UsesConsumed);
        var next = Next(Applied(TurnFlow.TimeExpired(other, new(StartFixture.B, 1)))); Assert.Equal(2UL, next.Activation(StartFixture.A));
        tank = next.Data.Units.Single(u => u.TypeId == StartFixture.Type(5)); Assert.Equal(0u, tank.WeaponUse[0].UsesConsumed); Assert.IsType<Option<TargetRef>.NoneCase>(tank.WeaponUse[0].LastTarget); Assert.Equal(0u, tank.MovementUse[0].CostSpent);
        Assert.Equal(0u, next.Data.Units.Single(u => u.TypeId == StartFixture.Type(12)).CarrierUse.DroneTransfersConsumed);
        Assert.Equal(0u, Assert.IsType<AmmunitionState.MissionRemainingCase>(next.Data.Units.Single(u => u.TypeId == StartFixture.Type(13)).WeaponUse[0].Ammunition).Count);
        Assert.IsType<PastActivation.AtCase>(next.Data.Units.Single(u => u.TypeId == StartFixture.Type(16)).EngineeringUse.LastAction);
        var drone = next.Data.Units.Single(u => u.TypeId == StartFixture.Type(14)); Assert.False(next.Ready(drone.Owner, drone.TransportTiming.PassengerFireReadiness));
    }

    [Fact]
    public void EndPhase_rejections_preserve_state_and_follow_finished_then_seat_then_profile()
    {
        var s = Start(); s = StartFixture.Seal(s with { Profile = s.Profile with { CommandKinds = new(s.Profile.CommandKinds.Where(c => c != CommandKind.EndPhase)) } });
        var state = Create(s);
        Rejected(state, RuleFailureCode.InactiveSeat, () => TurnFlow.EndPhase(state, StartFixture.B));
        Rejected(state, RuleFailureCode.ProfileActionUnsupported, () => TurnFlow.EndPhase(state, StartFixture.A));
        s = Mission(s, StartFixture.S(Trigger("finish", StartFixture.A, 1, Boundary.BeforeActivation, Collapse(0))), bridges: [0]);
        state = Create(s); Rejected(state, RuleFailureCode.MatchEnded, () => TurnFlow.EndPhase(state, StartFixture.B));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Timeout_checks_terminal_then_exact_token_before_clock_policy(bool clock)
    {
        var state = Create(Start(clock: clock));
        Rejected(state, RuleFailureCode.ExpiredTurnToken, () => TurnFlow.TimeExpired(state, new(StartFixture.B, 1)));
        Rejected(state, RuleFailureCode.ExpiredTurnToken, () => TurnFlow.TimeExpired(state, new(StartFixture.A, 2)));
        if (!clock) Rejected(state, RuleFailureCode.ProfileActionUnsupported, () => TurnFlow.TimeExpired(state, new(StartFixture.A, 1)));
        var s = Mission(Start(clock: clock), StartFixture.S(Trigger("finish", StartFixture.A, 1, Boundary.BeforeActivation, Collapse(0))), bridges: [0]);
        state = Create(s); Rejected(state, RuleFailureCode.MatchEnded, () => TurnFlow.TimeExpired(state, new(StartFixture.B, 99)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void Matching_timeout_ends_any_current_phase_in_one_step_without_intermediate_phases(int skipped)
    {
        var state = Ends(Create(Start(clock: true)), skipped); var before = Image(state); var step = Applied(TurnFlow.TimeExpired(state, new(StartFixture.A, 1))); var after = Next(step);
        Assert.Equal(before, Image(state)); Assert.Equal(state.Version + 1, after.Version); Assert.Equal(new TurnStamp(StartFixture.B, Phase.Movement, 1, 1), after.Stamp);
        Assert.Single(step.Events.OfType<GameEvent.PhaseChangedCase>()); Assert.Equal(0UL, after.Data.Counters.RawDraws);
        if (skipped == 2)
        {
            var normal = End(state); Assert.Equal(Image(Next(normal)), Image(after)); Assert.Equal(normal.Events, step.Events);
        }
        Rejected(after, RuleFailureCode.ExpiredTurnToken, () => TurnFlow.TimeExpired(after, new(StartFixture.A, 1)));
    }

    [Theory]
    [InlineData("Core", false)]
    [InlineData("Core", true)]
    [InlineData("CoreAndDefenders", false)]
    [InlineData("CoreAndDefenders", true)]
    [InlineData("Elimination", false)]
    [InlineData("Elimination", true)]
    public void Limit_counts_full_rounds_and_finishes_before_the_next_start(string goal, bool secondStarts)
    {
        var s = Start(goal, 1, secondStarts: secondStarts); var first = s.Mission.StartingSeat;
        s = Mission(s, StartFixture.S(Trigger("too-late", first, 2, Boundary.BeforeActivation, new TriggerAction.RemoveTurnLimitCase())));
        var state = Create(s);
        for (var index = 0; index < 5; index++) { state = Next(End(state)); Assert.IsType<TurnState.RunningCase>(state.Data.Turn); Assert.Equal(0UL, state.Data.CompletedRounds); }
        var step = End(state); state = Next(step); var finish = Assert.IsType<TurnState.FinishedCase>(state.Data.Turn);
        Assert.Equal(1UL, state.Data.CompletedRounds); Assert.Equal(6UL, state.Version); Assert.Equal(1UL, state.Activation(first)); Assert.False(state.Data.Triggers[0].Fired);
        if (goal == "Elimination") Assert.IsType<MatchOutcome.DrawCase>(finish.Outcome); else Assert.Equal(StartFixture.B, Assert.IsType<MatchOutcome.WinnerCase>(finish.Outcome).SeatId);
        Assert.IsType<GameEvent.MatchEndedCase>(step.Events.Last()); Assert.Empty(step.Events.OfType<GameEvent.PhaseChangedCase>());
        Assert.Equal(0UL, Assert.IsType<Option<TurnLimitView>.SomeCase>(Assert.IsType<Fact<Option<TurnLimitView>>.KnownCase>(StateProjection.Project(state, StateFixture.Match, StartFixture.A).TurnLimit).Value).Value.RemainingRounds);
    }

    [Theory]
    [InlineData("Core")]
    [InlineData("CoreAndDefenders")]
    [InlineData("Elimination")]
    public void Normal_goal_after_full_end_effects_wins_before_round_limit(string goal)
    {
        var actions = goal == "Core" ? new[] { Collapse(4) } : goal == "CoreAndDefenders" ? new[] { Collapse(2), Collapse(4) } : new[] { Collapse(2) };
        var s = Mission(Start(goal, 1), StartFixture.S(Trigger("end-loss", StartFixture.B, 1, Boundary.AfterActivation, actions)), bridges: [2, 4]);
        var step = End(Ends(Create(s), 5)); var state = Next(step);
        Assert.Equal(StartFixture.A, Assert.IsType<MatchOutcome.WinnerCase>(Assert.IsType<TurnState.FinishedCase>(state.Data.Turn).Outcome).SeatId);
        Assert.Equal(1UL, state.Data.CompletedRounds); Assert.IsType<GameEvent.MatchEndedCase>(step.Events.Last()); Assert.Empty(step.Events.OfType<GameEvent.PhaseChangedCase>());
    }

    [Fact]
    public void End_event_can_remove_limit_before_its_check_and_next_begin_can_enter_reserves()
    {
        var wave = StartFixture.Wave() with { Earliest = new(StartFixture.A, 2), Release = new WaveRelease.AutomaticCase() };
        var s = Mission(Start(limit: 1), StartFixture.S(Trigger("remove", StartFixture.B, 1, Boundary.AfterActivation, new TriggerAction.RemoveTurnLimitCase())), StartFixture.S(wave));
        var step = End(Ends(Create(s), 5)); var state = Next(step);
        Assert.IsType<TurnState.RunningCase>(state.Data.Turn); Assert.Equal(new TurnStamp(StartFixture.A, Phase.Movement, 2, 2), state.Stamp); Assert.IsType<Option<MissionTurnLimit>.NoneCase>(state.Data.Limit);
        Assert.Equal(WaveStatus.Entered, state.Data.Waves[0].Status); Assert.Equal(6UL, state.Version); Assert.Single(step.Events.OfType<GameEvent.WaveEnteredCase>());
        Assert.IsType<GameEvent.TriggerFiredCase>(step.Events[0]); Assert.IsType<GameEvent.TurnLimitChangedCase>(step.Events[1]); Assert.IsType<GameEvent.PhaseChangedCase>(step.Events[2]);
    }

    [Fact]
    public void End_release_precedes_next_begin_window_but_end_context_does_not_leak_into_it()
    {
        var wave = StartFixture.Wave() with { Owner = StartFixture.B, Earliest = new(StartFixture.B, 1) };
        wave = wave with { Units = new(wave.Units.Select(w => w with { Unit = w.Unit with { Owner = StartFixture.B } })) };
        var release = Trigger("end-A", StartFixture.A, 1, Boundary.AfterActivation, new TriggerAction.ActivateWaveCase(wave.Id));
        var begin = Trigger("begin-B", StartFixture.B, 1, Boundary.BeforeActivation, new TriggerAction.ChangeTerrainCase(new(7, 0), MissionTerrainTransition.OpenToRubble));
        var forbidden = Trigger("end-must-not-leak", StartFixture.A, 1, Boundary.AfterActivation, new TriggerAction.RemoveTurnLimitCase());
        forbidden = forbidden with { Conditions = new(forbidden.Conditions.Append(new TriggerCondition.WaveResolvedCase(wave.Id, WaveTerminalStatus.Entered))) };
        var s = Mission(Start(limit: 5), StartFixture.S(release, begin, forbidden), StartFixture.S(wave));
        var step = End(Ends(Create(s), 2)); var state = Next(step);
        Assert.Equal(new[] { "end-A", "begin-B" }, step.Events.OfType<GameEvent.TriggerFiredCase>().Select(t => t.TriggerId.Value));
        Assert.Equal(WaveStatus.Entered, state.Data.Waves[0].Status); Assert.False(state.Data.Triggers[2].Fired); Assert.IsType<Option<MissionTurnLimit>.SomeCase>(state.Data.Limit);
        Assert.Equal(3UL, state.Version); Assert.Equal(StartFixture.B, state.Stamp.ActiveSeat);
    }

    [Fact]
    public void End_chain_completes_all_actions_before_terminal_result_and_never_opens_next_begin()
    {
        var s = Start(); var wave = StartFixture.Wave() with { Owner = StartFixture.B, Earliest = new(StartFixture.B, 1), Units = new(StartFixture.Wave().Units.Select(w => w with { Unit = w.Unit with { Owner = StartFixture.B } })) };
        s = Mission(s, StartFixture.S(Trigger("end", StartFixture.A, 1, Boundary.AfterActivation, Collapse(0), new TriggerAction.ActivateWaveCase(wave.Id), Collapse(4)), Trigger("no-begin", StartFixture.B, 1, Boundary.BeforeActivation, new TriggerAction.RemoveTurnLimitCase())), StartFixture.S(wave), 0, 4);
        var step = End(Ends(Create(s), 2)); var state = Next(step);
        Assert.Equal(StartFixture.B, Assert.IsType<MatchOutcome.WinnerCase>(Assert.IsType<TurnState.FinishedCase>(state.Data.Turn).Outcome).SeatId);
        Assert.Equal(2, step.Events.OfType<GameEvent.UnitDestroyedCase>().Count()); Assert.True(state.Data.Waves[0].Released); Assert.Equal(0u, state.Data.Waves[0].Attempts);
        Assert.False(state.Data.Triggers[1].Fired); Assert.Equal(0UL, state.Activation(StartFixture.B)); Assert.Empty(step.Events.OfType<GameEvent.PhaseChangedCase>());
    }

    [Fact]
    public void Terminal_next_begin_is_inside_the_same_accepted_step_and_has_no_running_public_state()
    {
        var s = Mission(Start(clock: true), StartFixture.S(Trigger("begin-loss", StartFixture.B, 1, Boundary.BeforeActivation, Collapse(4))), bridges: [4]);
        var before = Ends(Create(s), 2); var step = End(before); var state = Next(step);
        Assert.Equal(before.Version + 1, state.Version); Assert.True(state.Data.BoundaryComplete);
        var finish = Assert.IsType<TurnState.FinishedCase>(state.Data.Turn); Assert.Equal(new TurnStamp(StartFixture.B, Phase.Movement, 1, 1), finish.LastStamp);
        Assert.Equal(state.Data.Turn, Assert.Single(step.Events.OfType<GameEvent.PhaseChangedCase>()).After); Assert.IsType<GameEvent.MatchEndedCase>(step.Events.Last());
        Rejected(state, RuleFailureCode.MatchEnded, () => TurnFlow.TimeExpired(state, new(StartFixture.B, 1)));
    }

    [Fact]
    public void Save_load_between_phases_keeps_next_end_begin_events_and_rng_identical()
    {
        var state = Ends(Create(Start(clock: true, limit: 3)), 5); var actor = state.Data.Units.Single(u => u.Id == new UnitId("attacker"));
        var recovery = Option<RecoveryState>.Some(new RecoveryState.TerrainCase(new(StartFixture.A, 2)));
        var disabled = actor with { Condition = new UnitCondition.DisablingCase(UnitActivity.Disabled, recovery) };
        state = state.With(state.Data with { Units = new(state.Data.Units.Select(u => u.Id == actor.Id ? disabled : u)) });
        var image = Image(state); var loaded = Assert.IsType<StartResult.CreatedCase>(new MatchFactory(state.Binding).Deserialize(image, state.Start)); Assert.Empty(loaded.InitialEvents);
        var original = End(state); var restored = End(Assert.IsType<RulesState>(loaded.State));
        Assert.Equal(original.Events, restored.Events); Assert.Equal(Image(Next(original)), Image(Next(restored))); Assert.Equal(image, Image(state));
        Assert.Single(original.Events.OfType<GameEvent.TerrainHazardCheckedCase>()); Assert.Equal(1UL, Next(original).Data.Counters.LogicalRolls);
    }

    [Fact]
    public void Version_overflow_is_technical_failure_without_wrapping_or_changing_the_input()
    {
        var state = Create(Start()); state = state.With(state.Data, ulong.MaxValue); var image = Image(state);
        Assert.Throws<OverflowException>(() => TurnFlow.EndPhase(state, StartFixture.A)); Assert.Equal(image, Image(state));
    }
    [Fact]
    public void End_and_begin_goal_progress_are_both_recorded_when_reserve_replaces_a_loss()
    {
        var wave = StartFixture.Wave() with { Owner = StartFixture.B, Earliest = new(StartFixture.B, 1) };
        wave = wave with { Units = new(wave.Units.Select(w => w with { Unit = w.Unit with { Owner = StartFixture.B } })) };
        var s = Mission(Start(), StartFixture.S(Trigger("end-loss", StartFixture.A, 1, Boundary.AfterActivation, Collapse(2), new TriggerAction.ActivateWaveCase(wave.Id))), StartFixture.S(wave), 2);
        var step = End(Ends(Create(s), 2));
        var progress = step.Events.OfType<GameEvent.GoalChangedCase>().Select(e => Assert.IsType<Fact<GoalProgress>.KnownCase>(e.Goal.Progress).Value).ToArray();
        Assert.Equal(new[] { 0u, 1u }, progress.Select(p => p.Troops.Single(c => c.SeatId == StartFixture.B).Living));
        Assert.IsType<TurnState.RunningCase>(Next(step).Data.Turn); Assert.Equal(3UL, Next(step).Version);
    }

    [Fact]
    public void System_timeout_is_not_a_client_EndPhase_and_finishes_a_full_round_without_extra_steps()
    {
        var s = Start(limit: 1, clock: true); s = StartFixture.Seal(s with { Profile = s.Profile with { CommandKinds = new(s.Profile.CommandKinds.Where(c => c != CommandKind.EndPhase)) } });
        var state = Create(s);
        Rejected(state, RuleFailureCode.ProfileActionUnsupported, () => TurnFlow.EndPhase(state, StartFixture.A));
        state = Next(Applied(TurnFlow.TimeExpired(state, new(StartFixture.A, 1)))); Assert.Equal(1UL, state.Version); Assert.Equal(0UL, state.Data.CompletedRounds);
        state = Next(Applied(TurnFlow.TimeExpired(state, new(StartFixture.B, 1))));
        Assert.Equal(2UL, state.Version); Assert.Equal(1UL, state.Data.CompletedRounds); Assert.IsType<TurnState.FinishedCase>(state.Data.Turn);
    }

    [Theory]
    [InlineData("Core")]
    [InlineData("Elimination")]
    public void Pending_reserve_does_not_delay_limit_or_get_a_post_terminal_window(string goal)
    {
        var wave = StartFixture.Wave() with { Earliest = new(StartFixture.A, 2), Release = new WaveRelease.AutomaticCase() };
        var s = Mission(Start(goal, 1), Seq<MissionTrigger>.Empty, StartFixture.S(wave));
        var state = Ends(Create(s), 6); Assert.IsType<TurnState.FinishedCase>(state.Data.Turn);
        Assert.Equal(WaveStatus.Pending, state.Data.Waves[0].Status); Assert.Equal(0u, state.Data.Waves[0].Attempts);
        Assert.DoesNotContain(state.Data.Units, u => u.Id == new UnitId("reserve")); Assert.Equal(1UL, state.Activation(StartFixture.A));
    }

    [Fact]
    public void Actual_phase_steps_drive_three_wave_attempts_and_discard_trigger_without_extra_versions()
    {
        var wave = StartFixture.Wave() with { Release = new WaveRelease.AutomaticCase() };
        wave = wave with { Units = new(wave.Units.Select(w => w with { EntryCandidates = StartFixture.S(new Hex(0, 0)) })) };
        var trigger = Trigger("discard", StartFixture.A, 3, Boundary.BeforeActivation, new TriggerAction.RemoveTurnLimitCase());
        trigger = trigger with { Conditions = new(trigger.Conditions.Append(new TriggerCondition.WaveResolvedCase(wave.Id, WaveTerminalStatus.Discarded))) };
        var s = Mission(Start(limit: 3), StartFixture.S(trigger), StartFixture.S(wave));
        var state = Create(s); var replay = Create(s); Assert.Equal(1u, state.Data.Waves[0].Attempts);
        for (var index = 1; index <= 18; index++)
        {
            var a = End(state); var b = End(replay); state = Next(a); replay = Next(b);
            Assert.Equal(a.Events, b.Events); Assert.Equal(Image(state), Image(replay)); Assert.Equal((ulong)index, state.Version);
            if (index == 6) Assert.Equal(2u, state.Data.Waves[0].Attempts);
            if (index == 12)
            {
                Assert.Equal(WaveStatus.Discarded, state.Data.Waves[0].Status); Assert.Equal(3u, state.Data.Waves[0].Attempts);
                Assert.True(state.Data.Triggers[0].Fired); Assert.IsType<Option<MissionTurnLimit>.NoneCase>(state.Data.Limit);
                Assert.Single(a.Events.OfType<GameEvent.WaveDiscardedCase>()); Assert.Single(a.Events.OfType<GameEvent.TriggerFiredCase>());
            }
        }
        Assert.Equal(3u, state.Data.Waves[0].Attempts); Assert.Equal(new TurnStamp(StartFixture.A, Phase.Movement, 4, 4), state.Stamp); Assert.Equal(3UL, state.Data.CompletedRounds);
    }

}
