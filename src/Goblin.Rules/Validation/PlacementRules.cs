using Goblin.Contracts;

namespace Goblin.Rules.Validation;

internal static class PlacementRules
{
    // Placement is not movement: NoMove and movement-entry costs do not forbid standing.
    // Roads never grant water access. Start validation and current wave entry share this predicate.
    internal static bool CanStand(UnitDefinition type, TerrainDefinition terrain) =>
        terrain.Ground is not (GroundKind.Water or GroundKind.River) || type.TerrainAccess is TerrainAccess.Amphibious or TerrainAccess.Skimmer;
}
