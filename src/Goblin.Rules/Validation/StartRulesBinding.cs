using System.Collections.Frozen;
using Goblin.Contracts;

namespace Goblin.Rules.Validation;

/// <summary>
/// Explicit trusted data binding supplied by composition, never inferred from the untrusted candidate.
/// This local binding describes known data; it does not register an executable engine or a plug-in API.
/// Reference definitions and rule identifiers must come from the approved rules package.
/// </summary>
internal sealed class StartRulesBinding
{
    internal StartRulesBinding(StartSnapshot approvedReference, UnitTypeId? coreType, UnitTypeId? droneType, RuleRef? treadFire = null)
    {
        ArgumentNullException.ThrowIfNull(approvedReference);
        Versions = approvedReference.Versions; Profile = approvedReference.Profile;
        Units = approvedReference.UnitDefinitions.ToFrozenDictionary(d => d.Id);
        Weapons = approvedReference.Weapons.ToFrozenDictionary(d => d.Id);
        Systems = approvedReference.Systems.ToFrozenDictionary(d => d.Id);
        Terrain = approvedReference.Terrain.ToFrozenDictionary(d => d.Id);
        // Closed mission transitions name a ground, not an arbitrary TerrainId. Reject ambiguous trusted composition.
        TerrainByGround = approvedReference.Terrain.ToFrozenDictionary(d => d.Ground);
        Rules = Profile.Rules.ToFrozenDictionary(r => r.Id);
        if (treadFire is not null && Rules.GetValueOrDefault(treadFire.Id) != treadFire)
            throw new ArgumentException("Tread fire must reference a rule of the trusted profile.", nameof(treadFire));
        TreadFire = treadFire;
        CoreType = coreType; DroneType = droneType;
        if ((coreType is { } core && !Units.ContainsKey(core)) ||
            (droneType is { } drone && !Units.ContainsKey(drone)))
            throw new ArgumentException("The trusted binding must contain each configured core and drone definition.", nameof(approvedReference));
    }

    internal VersionSet Versions { get; }
    internal RuleProfile Profile { get; }
    internal IReadOnlyDictionary<UnitTypeId, UnitDefinition> Units { get; }
    internal IReadOnlyDictionary<WeaponTypeId, WeaponDefinition> Weapons { get; }
    internal IReadOnlyDictionary<SystemTypeId, SystemDefinition> Systems { get; }
    internal IReadOnlyDictionary<TerrainId, TerrainDefinition> Terrain { get; }
    internal IReadOnlyDictionary<GroundKind, TerrainDefinition> TerrainByGround { get; }
    internal IReadOnlyDictionary<RuleId, RuleRef> Rules { get; }
    internal RuleRef? TreadFire { get; }
    internal UnitTypeId? CoreType { get; }
    internal UnitTypeId? DroneType { get; }
}
