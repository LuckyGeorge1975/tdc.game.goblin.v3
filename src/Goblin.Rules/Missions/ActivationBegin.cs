using Goblin.Contracts;
using Goblin.Rules.Randomness;
using Goblin.Rules.State;

namespace Goblin.Rules.Missions;

/// <summary>One complete C1-START boundary. Its caller owns the outer version/phase transition; no intermediate publication.</summary>
internal static class ActivationBegin
{
    internal static RuleStep Resolve(RulesState before, TurnStamp stamp)
    {
        if (before.Data.Turn is TurnState.FinishedCase) throw new InvalidOperationException("A finished match has no next begin.");
        if (stamp.Phase != Phase.Movement || stamp.Activation == 0 || stamp.Round == 0 || !before.Start.Mission.Seats.Any(s => s.Id == stamp.ActiveSeat))
            throw new ArgumentException("Expected a real own activation begin.", nameof(stamp));
        if (before.Data.BoundaryComplete)
        {
            var round = stamp.ActiveSeat == before.Start.Mission.StartingSeat ? checked(before.Stamp.Round + 1) : before.Stamp.Round;
            if (stamp.ActiveSeat == before.Stamp.ActiveSeat || stamp.Activation != checked(before.Activation(stamp.ActiveSeat) + 1) || stamp.Round != round)
                throw new ArgumentException("Begin must advance to the next seat and its next own activation.", nameof(stamp));
        }
        else if (before.Version != 0 || stamp != before.Stamp) throw new ArgumentException("Only the prepared first begin may be completed.", nameof(stamp));
        var work = new BoundaryWork(before);
        Run(work, stamp);
        var state = work.State.With(work.State.Data with { BoundaryComplete = true });
        StateIntegrity.Ensure(state);
        return new(state, new(work.Events));
    }
    // The full End→Begin transition uses one call-local work context, never a falsely completed intermediate state.
    internal static void Run(BoundaryWork work, TurnStamp stamp)
    {
        work.Context(Boundary.BeforeActivation);
        work.Reset(stamp);
        work.Recover();
        work.Triggers();
        work.Waves();
        work.Triggers();
        work.Goal();
    }

}

// Mutable orchestration is strictly call-local; inputs, states and returned sequences remain immutable.
internal sealed partial class BoundaryWork(RulesState state, Boundary? boundary = Boundary.BeforeActivation)
{
    internal RulesState State { get; private set; } = state;
    internal List<GameEvent> Events { get; } = [];
    private Boundary? _context = boundary;
    internal void Context(Boundary? value) { _context = value; _windowOpened = false; }
    private ActivationRef Activation => new(State.Stamp.ActiveSeat, State.Stamp.Activation);
    private void Change(StateData data) => State = State.With(data);
    internal void Set(StateData data) => Change(data);
    private void Unit(RuleUnit unit) => Change(State.Data with { Units = new(State.Data.Units.Select(u => u.Id == unit.Id ? unit : u)) });
    internal void Reset(TurnStamp stamp)
    {
        var activation = new ActivationRef(stamp.ActiveSeat, stamp.Activation);
        Change(State.Data with
        {
            BoundaryComplete = false,
            Turn = new TurnState.RunningCase(stamp),
            Activations = new(State.Data.Activations.Select(a => a.SeatId == stamp.ActiveSeat ? a with { Number = stamp.Activation } : a)),
            Units = new(State.Data.Units.Select(u => u.Owner != stamp.ActiveSeat ? u : u with
            {
                WeaponUse = new(u.WeaponUse.Select(w => w with { Activation = activation, UsesConsumed = 0, LastTarget = Option<TargetRef>.None })),
                MovementUse = new(u.MovementUse.Select(m => m with { Activation = activation, ActionsConsumed = 0, CostSpent = 0 })),
                CarrierUse = new(activation, 0)
                // LastAction/embark stamps and all readiness/recovery causes are historical facts, never erased.
            }))
        });
    }
    internal void Recover()
    {
        var due = State.Data.Units.Where(u => u.Owner == Activation.SeatId && u.Condition is UnitCondition.DisablingCase { Status: UnitActivity.Disabled }).ToArray();
        foreach (var u in due.Where(u => ((Option<RecoveryState>.SomeCase)((UnitCondition.DisablingCase)u.Condition).Recovery).Value is not RecoveryState.TerrainCase).OrderBy(u => u.Id.Value, StringComparer.Ordinal))
        {
            var recovery = ((Option<RecoveryState>.SomeCase)((UnitCondition.DisablingCase)u.Condition).Recovery).Value;
            var at = recovery switch { RecoveryState.CombatCase c => c.ReadyFrom, RecoveryState.OwnRamCase r => r.ReadyFrom, _ => throw new InvalidOperationException() };
            if (at.Number <= Activation.Number) Recovered(u);
        }
        foreach (var u in due.Where(u => ((Option<RecoveryState>.SomeCase)((UnitCondition.DisablingCase)u.Condition).Recovery).Value is RecoveryState.TerrainCase).OrderBy(u => u.Id.Value, StringComparer.Ordinal))
        {
            var at = ((RecoveryState.TerrainCase)((Option<RecoveryState>.SomeCase)((UnitCondition.DisablingCase)u.Condition).Recovery).Value).NextCheck;
            if (at.Number > Activation.Number) continue;
            var rng = ((RngCreation.Ready)Pcg32.Restore(State.Data.Rng, State.Data.StreamId)).Generator;
            var draw = DieRoller.Roll(rng); var counters = State.Data.Counters;
            Change(State.Data with { Rng = draw.Next.Capture(), Counters = counters with { RawDraws = checked(counters.RawDraws + draw.RawDraws), LogicalRolls = checked(counters.LogicalRolls + 1) } });
            var hex = u.Location is UnitLocation.MapCellCase m ? m.Hex : ((UnitLocation.MapCellCase)State.Data.Units.Single(x => x.Id == ((UnitLocation.CarriedByCase)u.Location).CarrierId).Location).Hex;
            Events.Add(new GameEvent.TerrainHazardCheckedCase(u.Id, hex, draw.Face, true, draw.Face <= 2 ? HazardResult.StillDisabled : HazardResult.Recovered));
            if (draw.Face > 2) Recovered(u);
            else Unit(u with { Condition = new UnitCondition.DisablingCase(UnitActivity.Disabled, Option<RecoveryState>.Some(new RecoveryState.TerrainCase(new(Activation.SeatId, checked(Activation.Number + 1))))) });
        }
    }
    private void Recovered(RuleUnit unit)
    {
        Unit(unit with { Condition = new UnitCondition.DisablingCase(UnitActivity.Active, Option<RecoveryState>.None) });
        Events.Add(new GameEvent.UnitRecoveredCase(unit.Id, Activation));
    }
}
