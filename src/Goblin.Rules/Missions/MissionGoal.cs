using Goblin.Contracts;
using Goblin.Rules.State;

namespace Goblin.Rules.Missions;

internal sealed partial class BoundaryWork
{
    private GoalView _lastGoal = StateProjection.Goal(state);
    internal void Goal(bool checkLimit = false)
    {
        bool Troops(SeatId seat) => State.Data.Units.Any(u => u.Owner == seat && State.Definition(u).Category != UnitCategory.Building && State.Activity(u) != UnitActivity.Destroyed);
        MatchOutcome? outcome = null;
        var goal = State.Start.Mission.Goal; var rule = State.Start.Profile.GoalCheck;
        switch (goal)
        {
            case GoalDefinition.EliminationCase e:
                var living = e.Seats.Where(Troops).ToArray();
                if (living.Length == 0) outcome = new MatchOutcome.DrawCase(rule);
                else if (living.Length == 1) outcome = new MatchOutcome.WinnerCase(living[0], rule, Option<GoalId>.Some(e.Id));
                break;
            case GoalDefinition.CoreCase c: Core(c.Id, c.Attacker, c.Defender, c.CoreId, false); break;
            case GoalDefinition.CoreAndDefendersCase c: Core(c.Id, c.Attacker, c.Defender, c.CoreId, true); break;
        }
        void Core(GoalId id, SeatId attacker, SeatId defender, UnitId core, bool defenders)
        {
            if (!Troops(attacker)) outcome = new MatchOutcome.WinnerCase(defender, rule, Option<GoalId>.Some(id));
            else if (State.Activity(State.Data.Units.Single(u => u.Id == core)) == UnitActivity.Destroyed && (!defenders || !Troops(defender)))
                outcome = new MatchOutcome.WinnerCase(attacker, rule, Option<GoalId>.Some(id));
        }
        if (outcome is null && checkLimit && State.Data.Limit is Option<MissionTurnLimit>.SomeCase limit && State.Data.CompletedRounds >= limit.Value.MaximumRounds)
        {
            outcome = goal switch
            {
                GoalDefinition.CoreCase c => new MatchOutcome.WinnerCase(c.Defender, rule, Option<GoalId>.Some(c.Id)),
                GoalDefinition.CoreAndDefendersCase c => new MatchOutcome.WinnerCase(c.Defender, rule, Option<GoalId>.Some(c.Id)),
                GoalDefinition.EliminationCase => new MatchOutcome.DrawCase(rule),
                _ => throw new InvalidOperationException()
            };
        }
        if (outcome is not null) Change(State.Data with { Turn = new TurnState.FinishedCase(State.Stamp, outcome) });
        var after = StateProjection.Goal(State);
        if (after != _lastGoal) Events.Add(new GameEvent.GoalChangedCase(after));
        _lastGoal = after;
        if (outcome is not null) Events.Add(new GameEvent.MatchEndedCase(outcome));
    }
}
