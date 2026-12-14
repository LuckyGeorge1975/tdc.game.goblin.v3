using Goblin.Contracts;
using Goblin.Rules.State;

namespace Goblin.Rules.Missions;

/// <summary>Pure M1 phase/activation operations using existing result forms; no host clock or incomplete engine shell.</summary>
internal static class TurnFlow
{
    internal static ApplyResult EndPhase(RulesState state, SeatId actor)
    {
        Stable(state);
        if (state.Data.Turn is TurnState.FinishedCase) return Rejected(RuleFailureCode.MatchEnded);
        if (actor != state.Stamp.ActiveSeat) return Rejected(RuleFailureCode.InactiveSeat);
        if (!state.Start.Profile.CommandKinds.Contains(CommandKind.EndPhase)) return Rejected(RuleFailureCode.ProfileActionUnsupported);
        if (state.Stamp.Phase == Phase.Gev) return EndActivation(state);
        var index = Array.IndexOf(state.Start.Profile.PhaseOrder.ToArray(), state.Stamp.Phase);
        if (index < 0 || index + 1 >= state.Start.Profile.PhaseOrder.Count) throw new InvalidStateException("phase");
        var next = state.Stamp with { Phase = state.Start.Profile.PhaseOrder[index + 1] };
        var work = new BoundaryWork(state.With(state.Data with { BoundaryComplete = false, Turn = new TurnState.RunningCase(next) }), boundary: null);
        work.Triggers(); work.Goal();
        work.Events.Insert(0, new GameEvent.PhaseChangedCase(state.Stamp, work.State.Data.Turn));
        return Complete(state, work);
    }

    internal static ApplyResult TimeExpired(RulesState state, TurnToken token)
    {
        Stable(state); ArgumentNullException.ThrowIfNull(token);
        if (state.Data.Turn is TurnState.FinishedCase) return Rejected(RuleFailureCode.MatchEnded);
        if (token.SeatId != state.Stamp.ActiveSeat || token.Activation != state.Stamp.Activation) return Rejected(RuleFailureCode.ExpiredTurnToken);
        if (state.Start.Profile.Clock is ClockPolicy.NoClockCase) return Rejected(RuleFailureCode.ProfileActionUnsupported);
        return EndActivation(state);
    }

    private static ApplyResult EndActivation(RulesState before)
    {
        var work = new BoundaryWork(before.With(before.Data with { BoundaryComplete = false }), Boundary.AfterActivation);
        work.Triggers();
        var completed = before.Stamp.ActiveSeat != before.Start.Mission.StartingSeat;
        if (completed)
        {
            var rounds = checked(work.State.Data.CompletedRounds + 1);
            work.Set(work.State.Data with { CompletedRounds = rounds });
            if (work.State.Data.Limit is Option<MissionTurnLimit>.SomeCase limit)
                work.Events.Add(new GameEvent.TurnLimitChangedCase(Option<TurnLimitView>.Some(new(limit.Value.MaximumRounds, rounds, checked(limit.Value.MaximumRounds - rounds)))));
        }
        // All End actions and their consequences precede normal goal, then the still-active full-round limit.
        work.Goal(checkLimit: true);
        if (work.State.Data.Turn is TurnState.RunningCase)
        {
            var nextSeat = before.Start.Mission.Seats.Single(s => s.Id != before.Stamp.ActiveSeat).Id;
            var next = new TurnStamp(nextSeat, Phase.Movement, completed ? checked(before.Stamp.Round + 1) : before.Stamp.Round, checked(before.Activation(nextSeat) + 1));
            var eventIndex = work.Events.Count;
            ActivationBegin.Run(work, next);
            // End effects first, then one logical phase/seat transition, then the complete new Begin effects.
            // After is the final TurnState; no intermediate public snapshot or extra accepted version.
            work.Events.Insert(eventIndex, new GameEvent.PhaseChangedCase(before.Stamp, work.State.Data.Turn));
        }
        return Complete(before, work);
    }

    private static ApplyResult Complete(RulesState before, BoundaryWork work)
    {
        var next = work.State.With(work.State.Data with { BoundaryComplete = true }, checked(before.Version + 1));
        StateIntegrity.Ensure(next);
        return new ApplyResult.AppliedCase(new(next, new(work.Events)));
    }
    private static void Stable(RulesState state)
    { ArgumentNullException.ThrowIfNull(state); if (!state.Data.BoundaryComplete) throw new InvalidStateException("boundaryComplete"); }
    private static ApplyResult Rejected(RuleFailureCode code) => new ApplyResult.RejectedCase(new(code, Option<RuleRef>.None, new FailureDetails.NoneCase()));
}
