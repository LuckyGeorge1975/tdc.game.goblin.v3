using System.Globalization;
using Goblin.Contracts;
using Goblin.Rules.Geometry;
using Goblin.Rules.Missions;
using Goblin.Rules.Randomness;
using Goblin.Rules.State;

namespace Goblin.Rules.Movement;

/// <summary>Concrete M2 movement, not an incomplete IRulesEngine adapter.</summary>
internal static class MoveRules
{
    internal static MovementLegality Validate(RulesState state, SeatId seat, UnitId unitId, Seq<Hex> path)
    {
        Stable(state); ArgumentNullException.ThrowIfNull(path);
        Rejection Failure(RuleFailureCode code, FailureDetails? details = null) => new(code, Option<RuleRef>.None, details ?? new FailureDetails.ActorCase(unitId));
        MovementLegality No(RuleFailureCode code, FailureDetails? details = null) => new MovementLegality.IllegalCase(Failure(code, details));
        if (state.Data.Turn is TurnState.FinishedCase) return No(RuleFailureCode.MatchEnded, new FailureDetails.NoneCase());
        if (seat != state.Stamp.ActiveSeat) return No(RuleFailureCode.InactiveSeat, new FailureDetails.NoneCase());
        if (state.Stamp.Phase == Phase.Fire) return No(RuleFailureCode.WrongPhase, new FailureDetails.NoneCase());
        if (!state.Start.Profile.CommandKinds.Contains(CommandKind.Move)) return No(RuleFailureCode.ProfileActionUnsupported, new FailureDetails.NoneCase());
        var unit = state.Data.Units.SingleOrDefault(u => u.Id == unitId);
        if (!MapActor(state, seat, unit)) return No(RuleFailureCode.ActorUnavailable);
        var type = state.Definition(unit!);
        var stage = state.Stamp.Phase == Phase.Gev ? MovementStage.Gev : MovementStage.Movement;
        if (stage == MovementStage.Gev && !type.GevEligible) return No(RuleFailureCode.ProfileActionUnsupported);
        if (state.Activity(unit!) != UnitActivity.Active) return No(RuleFailureCode.ActorUnavailable);
        var budget = StateProjection.Budget(type.Movement, unit!.Condition, stage == MovementStage.Gev);
        if (budget == 0) return No(RuleFailureCode.AbilityUnavailable);
        var traversal = new Traversal(state, unit);
        if (path.Count > 0 && (!traversal.Cells.TryGetValue(path[^1], out var destination) || !destination.Enterable))
            return No(RuleFailureCode.DestinationUnavailable, new FailureDetails.DestinationCase(path[^1]));
        if (path.Count == 0) return No(RuleFailureCode.PathUnavailable);
        var previous = ((UnitLocation.MapCellCase)unit.Location).Hex;
        ulong cost = 0;
        for (var index = 0; index < path.Count; index++)
        {
            var hex = path[index];
            if (HexCoordinates.Distance(previous, hex) != 1 || !traversal.Cells.TryGetValue(hex, out var cell) || !cell.Enterable || cell.Stops && index + 1 < path.Count)
                return No(RuleFailureCode.PathUnavailable, new FailureDetails.DestinationCase(hex));
            cost = checked(cost + cell.Cost!.Value); previous = hex;
        }
        var use = unit.MovementUse.Single(m => m.Stage == stage);
        if (use.ActionsConsumed != 0)
            return No(RuleFailureCode.BudgetExceeded, new FailureDetails.BudgetCase(unitId, 0, 1));
        if (cost > budget)
            return No(RuleFailureCode.BudgetExceeded, cost <= uint.MaxValue ? new FailureDetails.BudgetCase(unitId, budget, (uint)cost) : new FailureDetails.NoneCase());
        return new MovementLegality.LegalCase(traversal.Preview(path));
    }

    internal static ApplyResult Apply(RulesState state, SeatId seat, UnitId unitId, Seq<Hex> path)
    {
        var legality = Validate(state, seat, unitId, path);
        if (legality is MovementLegality.IllegalCase denied) return new ApplyResult.RejectedCase(denied.Rejection);
        var preview = ((MovementLegality.LegalCase)legality).Preview;
        var version = checked(state.Version + 1);
        var unit = state.Data.Units.Single(u => u.Id == unitId);
        var origin = ((UnitLocation.MapCellCase)unit.Location).Hex;
        var stage = state.Stamp.Phase == Phase.Gev ? MovementStage.Gev : MovementStage.Movement;
        var moved = unit with { Location = new UnitLocation.MapCellCase(preview.End),
            MovementUse = new(unit.MovementUse.Select(m => m.Stage == stage ? m with { ActionsConsumed = 1, CostSpent = preview.EntryCost } : m)) };
        var work = new BoundaryWork(state, boundary: null);
        work.Set(state.Data with { BoundaryComplete = false,
            Units = new(state.Data.Units.Select(u => u.Id == unitId ? moved : u)),
            EmergencyStacks = new(state.Data.EmergencyStacks.Select(s => s with
                { Members = new(s.Members.Where(id => id != unitId || s.Hex == preview.End)) }).Where(s => s.Members.Count > 0)) });
        work.Events.Add(new GameEvent.UnitMovedCase(unitId, origin, preview.End, preview.Path, state.Stamp.Phase, preview.EntryCost, preview.Stop));
        if (preview.Risks.Count > 0)
        {
            var terrain = state.Binding.Terrain[state.Data.Cells.Single(c => c.Hex == preview.End).TerrainId];
            var rule = ((Option<RuleRef>.SomeCase)terrain.EntryEffect).Value;
            var rng = ((RngCreation.Ready)Pcg32.Restore(state.Data.Rng, state.Data.StreamId)).Generator;
            var draw = DieRoller.Roll(rng); var counters = state.Data.Counters;
            work.Set(work.State.Data with { Rng = draw.Next.Capture(), Counters = counters with
                { RawDraws = checked(counters.RawDraws + draw.RawDraws), LogicalRolls = checked(counters.LogicalRolls + 1) } });
            work.Events.Add(new GameEvent.TerrainHazardCheckedCase(unitId, preview.End, draw.Face, false, draw.Face <= 2 ? HazardResult.Disabled : HazardResult.StayedActive));
            if (draw.Face <= 2)
            {
                var recovery = new RecoveryState.TerrainCase(new(unit.Owner, checked(state.Activation(unit.Owner) + 1)));
                moved = moved with { Condition = new UnitCondition.DisablingCase(UnitActivity.Disabled, Option<RecoveryState>.Some(recovery)) };
                var number = checked(work.State.Data.Counters.Effect + 1);
                work.Set(work.State.Data with { Units = new(work.State.Data.Units.Select(u => u.Id == unitId ? moved : u)), Counters = work.State.Data.Counters with { Effect = number } });
                work.Events.Add(new GameEvent.UnitDisabledCase(new EffectId("effect:" + number.ToString(CultureInfo.InvariantCulture)), unitId, recovery, new EffectCause.RuleActionCase(unitId, rule)));
            }
        }
        // Pure action context: no leaked activation boundary and no additional wave-entry window.
        work.Triggers(); work.Goal();
        var next = work.State.With(work.State.Data with { BoundaryComplete = true }, version);
        StateIntegrity.Ensure(next);
        return new ApplyResult.AppliedCase(new(next, new(work.Events)));
    }

    internal static AreaQueryResult Areas(RulesState state, SeatId seat, UnitId unitId, MovementStage stage)
    {
        Stable(state);
        if (!Enum.IsDefined(stage)) throw new ArgumentOutOfRangeException(nameof(stage));
        var unit = state.Data.Units.SingleOrDefault(u => u.Id == unitId);
        if (!MapActor(state, seat, unit)) return new AreaQueryResult.Rejected(new(RuleFailureCode.ActorUnavailable, Option<RuleRef>.None, new FailureDetails.ActorCase(unitId)));
        var type = state.Definition(unit!);
        if (stage == MovementStage.Gev && !type.GevEligible)
            return new AreaQueryResult.Rejected(new(RuleFailureCode.ProfileActionUnsupported, Option<RuleRef>.None, new FailureDetails.ActorCase(unitId)));
        var budget = StateProjection.Budget(type.Movement, unit!.Condition, stage == MovementStage.Gev);
        var origin = ((UnitLocation.MapCellCase)unit.Location).Hex;
        if (budget == 0) return new AreaQueryResult.Success(new AreaResult.MovementCase(unitId, stage, origin, 0, Seq<MovementPreviewCell>.Empty));
        var traversal = new Traversal(state, unit);
        var paths = PathFinder.Reachable(traversal.PathCells(origin), origin, budget);
        var cells = paths.Where(p => p.Key != origin).OrderBy(p => p.Key.R).ThenBy(p => p.Key.Q)
            .Select(p => new MovementPreviewCell(p.Key, traversal.Preview(p.Value.Path)));
        return new AreaQueryResult.Success(new AreaResult.MovementCase(unitId, stage, origin, budget, new(cells)));
    }
    private static bool MapActor(RulesState state, SeatId seat, RuleUnit? unit) => unit is not null && unit.Owner == seat &&
        state.Start.Mission.Seats.Any(s => s.Id == seat) && state.Activity(unit) != UnitActivity.Destroyed && unit.Location is UnitLocation.MapCellCase;
    internal static void Stable(RulesState state)
    { ArgumentNullException.ThrowIfNull(state); if (!state.Data.BoundaryComplete) throw new InvalidStateException("boundaryComplete"); }
}
