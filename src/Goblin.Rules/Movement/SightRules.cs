using Goblin.Contracts;
using Goblin.Rules.Geometry;
using Goblin.Rules.State;

namespace Goblin.Rules.Movement;

internal static class SightRules
{
    internal static bool IsClear(RulesState state, Hex from, Hex to)
    {
        MoveRules.Stable(state);
        if (!state.Data.Cells.Any(c => c.Hex == from) || !state.Data.Cells.Any(c => c.Hex == to))
            throw new ArgumentException("Line endpoints must be existing map cells.");
        return Supercover.IsClear(from, to, Blockers(state));
    }
    internal static AreaQueryResult Areas(RulesState state, SeatId seat, UnitId unitId)
    {
        MoveRules.Stable(state);
        var unit = state.Data.Units.SingleOrDefault(u => u.Id == unitId);
        Hex? origin = null;
        if (unit is not null && unit.Owner == seat && state.Start.Mission.Seats.Any(s => s.Id == seat) && state.Activity(unit) != UnitActivity.Destroyed)
        {
            if (unit.Location is UnitLocation.MapCellCase map) origin = map.Hex;
            else if (unit.Location is UnitLocation.CarriedByCase carried && carried.Mount is MountRef.OpenDeckCase && state.Definition(unit).Category == UnitCategory.Infantry)
            {
                var carrier = state.Data.Units.Single(u => u.Id == carried.CarrierId);
                if (state.Activity(carrier) != UnitActivity.Destroyed && carrier.Location is UnitLocation.MapCellCase position) origin = position.Hex;
            }
        }
        if (origin is null) return new AreaQueryResult.Rejected(new(RuleFailureCode.ActorUnavailable, Option<RuleRef>.None, new FailureDetails.ActorCase(unitId)));
        var blockers = Blockers(state).ToArray();
        return new AreaQueryResult.Success(new AreaResult.LineOfSightCase(unitId, origin,
            new(state.Data.Cells.Where(c => Supercover.IsClear(origin, c.Hex, blockers)).Select(c => c.Hex))));
    }
    private static IEnumerable<Hex> Blockers(RulesState state) =>
        state.Data.Cells.Where(c => state.Binding.Terrain[c.TerrainId].BlocksLos).Select(c => c.Hex)
        .Concat(state.Data.Ruins.Select(r => r.Hex))
        .Concat(state.Data.Units.Where(u => state.Definition(u).Category == UnitCategory.Building && state.Activity(u) != UnitActivity.Destroyed)
            .Select(u => u.Location).OfType<UnitLocation.MapCellCase>().Select(m => m.Hex)).Distinct();
}
