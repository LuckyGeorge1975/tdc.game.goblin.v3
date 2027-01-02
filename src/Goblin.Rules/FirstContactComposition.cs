using Goblin.Contracts;
using Goblin.Rules.Randomness;
using Goblin.Rules.State;
using Goblin.Rules.Validation;

namespace Goblin.Rules;

/// <summary>Composition for the open First Contact rules profile.</summary>
public static class FirstContactComposition
{
    /// <param name="approvedReference">Trusted catalogue supplied by the composition root.</param>
    public static (IRulesEngine Engine, IViewProjector Projector) Bind(StartSnapshot approvedReference)
    {
        var binding = new StartRulesBinding(approvedReference, coreType: null, droneType: null);
        return (new FirstContactRules(binding), new OpenProjector(binding));
    }

    public static RngStart CreateRng(ulong seed, ulong stream) =>
        new(Pcg32.Algorithm, Pcg32.Initialization, Pcg32.DieMapping, seed, stream);

    public static Digest HashView(PlayerView view) => StateProjection.Hash(view);

    internal sealed class OpenProjector(StartRulesBinding binding) : IViewProjector
    {
        public PlayerView Project(MatchState state, MatchId matchId, SeatId seat) =>
            VisibleUnits(ProjectOpen(state, matchId, seat));

        private PlayerView ProjectOpen(MatchState state, MatchId matchId, SeatId seat) =>
            state is RulesState rules && ReferenceEquals(rules.Binding, binding)
                ? StateProjection.Project(rules, matchId, seat)
                : throw new ArgumentException("Expected a state from the bound rules package.", nameof(state));

        private static PlayerView VisibleUnits(PlayerView view) =>
            view with { Units = new(view.Units.Where(unit => unit.Activity is not Fact<UnitActivity>.KnownCase
                { Value: UnitActivity.Destroyed })) };

        public ProjectedStep Filter(MatchState before, RuleStep step, MatchId matchId, SeatId seat)
        {
            var previous = Project(before, matchId, seat);
            var after = ProjectOpen(step.Next, matchId, seat);
            var view = VisibleUnits(after);
            var previousUnits = previous.Units.ToDictionary(unit => unit.Id);
            var events = new List<PlayerEvent>();
            foreach (var effect in step.Events)
            {
                switch (effect)
                {
                    case GameEvent.AttackResolvedCase(var attack):
                        events.Add(new PlayerEvent.AttackShownCase(new(attack.Id,
                            new Fact<TargetRef>.KnownCase(attack.Target),
                            new Fact<Seq<AttackOutcome>>.KnownCase(attack.Outcomes))));
                        break;
                    case GameEvent.PhaseChangedCase(_, var turn):
                        events.Add(new PlayerEvent.PhaseShownCase(turn));
                        break;
                    case GameEvent.MatchEndedCase(var outcome):
                        events.Add(new PlayerEvent.MatchShownCase(outcome));
                        break;
                    case GameEvent.WreckCreatedCase(var wreck):
                        events.Add(new PlayerEvent.WreckShownCase(wreck));
                        break;
                    case GameEvent.RuinCreatedCase(var ruin):
                        events.Add(new PlayerEvent.RuinShownCase(ruin));
                        break;
                    case GameEvent.GoalChangedCase(var goal):
                        events.Add(new PlayerEvent.GoalShownCase(goal));
                        break;
                    case GameEvent.TurnLimitChangedCase(var limit):
                        events.Add(new PlayerEvent.TurnLimitShownCase(new Fact<Option<TurnLimitView>>.KnownCase(limit)));
                        break;
                }
            }

            // Still report destruction of a previously visible unit before the client replaces its view.
            foreach (var unit in after.Units)
                if (previousUnits.TryGetValue(unit.Id, out var prior) ? prior != unit :
                    unit.Activity is not Fact<UnitActivity>.KnownCase { Value: UnitActivity.Destroyed })
                    events.Add(new PlayerEvent.UnitShownCase(unit));

            return new(previous.StateVersion, view.StateVersion, view, HashView(view), new(events));
        }
    }
}
