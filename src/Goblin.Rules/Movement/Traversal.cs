using Goblin.Contracts;
using Goblin.Rules.Geometry;
using Goblin.Rules.State;

namespace Goblin.Rules.Movement;

internal sealed record TraversalCell(Hex Hex, uint? Cost, bool Occupied, MovementStop Stop, RuleRef? HazardRule)
{
    internal bool Enterable => Cost is not null && !Occupied;
    internal bool Stops => Stop is not MovementStop.ChosenEndCase;
}

/// <summary>One current-state traversal model shared by concrete validation and nominal geometric previews.</summary>
internal sealed class Traversal
{
    internal IReadOnlyDictionary<Hex, TraversalCell> Cells { get; }
    internal Traversal(RulesState state, RuleUnit unit)
    {
        var type = state.Definition(unit);
        var occupied = state.Data.Units.Where(u => u.Id != unit.Id && state.Activity(u) != UnitActivity.Destroyed)
            .Select(u => u.Location).OfType<UnitLocation.MapCellCase>().Select(m => m.Hex).ToHashSet();
        var wrecks = state.Data.Wrecks.Select(w => w.Hex).ToHashSet();
        var ruins = state.Data.Ruins.Select(r => r.Hex).ToHashSet();
        Cells = state.Data.Cells.ToDictionary(c => c.Hex, c =>
        {
            var terrain = state.Binding.Terrain[c.TerrainId];
            var entry = terrain.EntryCosts.Single(e => e.Kind == type.MovementKind).Cost;
            uint? cost = entry is EntryCost.CostCase price ? c.Road ? 1u : price.Value : null;
            var vehicle = type.Category is UnitCategory.Vehicle or UnitCategory.System;
            var hazard = !c.Road && type.Category == UnitCategory.Vehicle &&
                (type.MovementKind == MovementKind.Tracked && terrain.Ground is GroundKind.Marsh or GroundKind.Rubble ||
                 type.MovementKind == MovementKind.Skimmer && terrain.Ground is GroundKind.Forest or GroundKind.Marsh or GroundKind.Rubble);
            var groundStop = hazard || !c.Road && type.MovementKind == MovementKind.Skimmer && terrain.Ground == GroundKind.Urban;
            // Only a representative end reason: no semantic priority between coincident stop causes.
            MovementStop stop = vehicle && ruins.Contains(c.Hex) ? new MovementStop.RuinCase(c.Hex) :
                vehicle && wrecks.Contains(c.Hex) ? new MovementStop.WreckCase(c.Hex) :
                groundStop ? new MovementStop.GroundCase(c.Hex) : new MovementStop.ChosenEndCase();
            RuleRef? rule = hazard ? terrain.EntryEffect is Option<RuleRef>.SomeCase effect ? effect.Value :
                throw new InvalidOperationException("Hazard ground has no bound entry rule.") : null;
            return new TraversalCell(c.Hex, cost, occupied.Contains(c.Hex), stop, rule);
        });
    }
    internal IEnumerable<PathCell> PathCells(Hex origin) => Cells.Values.Where(c => c.Enterable || c.Hex == origin && c.Cost is not null)
        .Select(c => new PathCell(c.Hex, c.Cost!.Value, StopsMovement: c.Stops));
    internal PathPreview Preview(Seq<Hex> path)
    {
        var cost = checked((uint)path.Aggregate(0UL, (sum, hex) => checked(sum + Cells[hex].Cost!.Value)));
        var last = Cells[path[^1]];
        return new(path, cost, last.Hex, last.Stop,
            new(path.Where(hex => Cells[hex].HazardRule is not null).Select(hex => new TerrainRiskPreview(hex, false, new([1u, 2u])))));
    }
}
