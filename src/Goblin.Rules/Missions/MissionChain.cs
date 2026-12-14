using Goblin.Contracts;
using Goblin.Rules.State;
using Goblin.Rules.Validation;

namespace Goblin.Rules.Missions;

internal sealed partial class BoundaryWork
{
    private bool _windowOpened;
    internal void Triggers()
    {
        // Re-select the first now-eligible Once after each complete action list. No persisted time latch.
        while (true)
        {
            var trigger = State.Start.Mission.Triggers.FirstOrDefault(t => !State.Data.Triggers.Single(m => m.Id == t.Id).Fired &&
                (t.Mode == ConditionMode.All ? t.Conditions.All(Matches) : t.Conditions.Any(Matches)));
            if (trigger is null) return;
            Change(State.Data with { Triggers = new(State.Data.Triggers.Select(m => m.Id == trigger.Id ? m with { Fired = true } : m)) });
            Events.Add(new GameEvent.TriggerFiredCase(trigger.Id));
            for (var index = 0; index < trigger.Actions.Count; index++)
            {
                switch (trigger.Actions[index])
                {
                    case TriggerAction.ActivateWaveCase a: Release(a.WaveId); break;
                    case TriggerAction.RemoveTurnLimitCase:
                        if (State.Data.Limit is Option<MissionTurnLimit>.SomeCase)
                        { Change(State.Data with { Limit = Option<MissionTurnLimit>.None }); Events.Add(new GameEvent.TurnLimitChangedCase(Option<TurnLimitView>.None)); }
                        break;
                    case TriggerAction.ChangeTerrainCase c: Terrain(trigger, checked((uint)index), c); break;
                    default: throw new InvalidOperationException("Unbound mission action.");
                }
            }
        }
    }
    private bool Matches(TriggerCondition condition) => condition switch
    {
        TriggerCondition.AtActivationCase a => a.Boundary == boundary && a.Activation == Activation,
        TriggerCondition.UnitDestroyedCase u => State.Data.Units.Any(x => x.Id == u.UnitId && State.Activity(x) == UnitActivity.Destroyed),
        TriggerCondition.WaveResolvedCase w => State.Data.Waves.Any(x => x.Id == w.WaveId && (w.Result == WaveTerminalStatus.Entered ? x.Status == WaveStatus.Entered : x.Status == WaveStatus.Discarded)),
        _ => throw new InvalidOperationException("Unbound mission condition.")
    };
    private void Release(WaveId id)
    {
        var current = State.Data.Waves.Single(w => w.Id == id);
        if (current.Released) return;
        var definition = State.Start.Mission.Waves.Single(w => w.Id == id);
        var number = State.Activation(definition.Owner);
        if (_windowOpened || boundary != Boundary.BeforeActivation || definition.Owner != Activation.SeatId) number = checked(number + 1);
        var next = new ActivationRef(definition.Owner, Math.Max(definition.Earliest.Number, number));
        Wave(current with { Released = true, NextAttempt = Option<ActivationRef>.Some(next) });
    }
    private void Wave(RuleWave wave) => Change(State.Data with { Waves = new(State.Data.Waves.Select(w => w.Id == wave.Id ? wave : w)) });
    internal void Waves()
    {
        // Immutable participant cut: a release from inside this window cannot join it later.
        _windowOpened = true;
        var participants = State.Data.Waves.Where(w => w.Status == WaveStatus.Pending && w.Released &&
            w.NextAttempt is Option<ActivationRef>.SomeCase at && at.Value.SeatId == Activation.SeatId && at.Value.Number <= Activation.Number).Select(w => w.Id).ToArray();
        foreach (var id in participants)
        {
            var definition = State.Start.Mission.Waves.Single(w => w.Id == id);
            var wave = State.Data.Waves.Single(w => w.Id == id);
            var placements = Placement(definition);
            var attempt = checked(wave.Attempts + 1);
            Events.Add(new GameEvent.WaveAttemptedCase(id, Activation, attempt, placements is not null));
            if (placements is not null)
            {
                var additions = definition.Units.Select(w => StateInitializer.PrepareUnit(State.Start,
                    w.Unit.Placement is InitialPlacement.WaveEntryCase ? w.Unit with { Placement = new InitialPlacement.MapCellCase(placements[w.Unit.Id]) } : w.Unit, Activation.Number)).ToArray();
                Change(State.Data with { Units = new(State.Data.Units.Concat(additions)) });
                Wave(wave with { Attempts = attempt, Status = WaveStatus.Entered, NextAttempt = Option<ActivationRef>.None });
                Events.Add(new GameEvent.WaveEnteredCase(id, new(definition.Units.Select(w => w.Unit.Id))));
            }
            else if (attempt == 3)
            {
                Wave(wave with { Attempts = attempt, Status = WaveStatus.Discarded, NextAttempt = Option<ActivationRef>.None });
                Events.Add(new GameEvent.WaveDiscardedCase(id, State.Start.Profile.TriggerOrder));
            }
            else Wave(wave with { Attempts = attempt, NextAttempt = Option<ActivationRef>.Some(new(Activation.SeatId, checked(Activation.Number + 1))) });
            Triggers(); // losses/terrain/releases change the board for later participants, never the participant cut
        }
    }
    private Dictionary<UnitId, Hex>? Placement(ReinforcementWave wave)
    {
        var occupied = State.Data.Units.Where(u => State.Activity(u) != UnitActivity.Destroyed && u.Location is UnitLocation.MapCellCase).Select(u => ((UnitLocation.MapCellCase)u.Location).Hex).ToHashSet();
        var chosen = new Dictionary<UnitId, Hex>();
        bool Search(int index)
        {
            if (index == wave.Units.Count) return true;
            var entry = wave.Units[index];
            if (entry.Unit.Placement is InitialPlacement.CarriedByCase) return Search(index + 1);
            var type = State.Start.UnitDefinitions.Single(t => t.Id == entry.Unit.TypeId);
            foreach (var hex in entry.EntryCandidates)
            {
                var cell = State.Data.Cells.Single(c => c.Hex == hex);
                if (!PlacementRules.CanStand(type, State.Start.Terrain.Single(t => t.Id == cell.TerrainId)) || !occupied.Add(hex)) continue;
                chosen.Add(entry.Unit.Id, hex);
                if (Search(index + 1)) return true;
                chosen.Remove(entry.Unit.Id); occupied.Remove(hex);
            }
            return false;
        }
        return Search(0) ? chosen : null;
    }
}
