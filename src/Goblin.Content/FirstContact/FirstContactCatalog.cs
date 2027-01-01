using System.Text.Json;
using System.Text.Json.Serialization;
using Goblin.Contracts;

namespace Goblin.Content.FirstContact;

/// <summary>Embedded, trusted catalogue for First Contact composition.</summary>
public static class FirstContactCatalog
{
    /// <summary>Approved reference for a rules binding, independent of any loaded start candidate.</summary>
    public static StartSnapshot Reference { get; } = LoadReference();

    private static RuleRef Rule(string id) => new(new RuleId(id), new VersionId("r1"));

    private static StartSnapshot LoadReference()
    {
        const string resourceName = "Goblin.Content.Rules.first-contact.json";
        using var resource = typeof(FirstContactCatalog).Assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Missing catalogue resource '{resourceName}'.");
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters = { new JsonStringEnumConverter<GroundKind>(allowIntegerValues: false) },
            RespectRequiredConstructorParameters = true,
        };
        var data = JsonSerializer.Deserialize<CatalogData>(resource, options)
            ?? throw new InvalidOperationException($"Empty catalogue resource '{resourceName}'.");

        string[] ruleIds =
        [
            "visibility.open", "los.strict", "path.cost-lex", "goal.standard", "triggers.once",
            "damage.disable", "recover.specific", "fire.target", "fire.combine",
            "round.integer", "terrain.hazard",
        ];
        var profile = new RuleProfile(new ProfileId("goblin.first-contact.v1"), new VersionId("r1"),
            new(ruleIds.Select(Rule)), Rule("visibility.open"), new([Phase.Movement, Phase.Fire, Phase.Gev]),
            Rule("los.strict"), Rule("path.cost-lex"), Rule("goal.standard"), new ClockPolicy.NoClockCase(),
            new([CommandKind.Move, CommandKind.Attack, CommandKind.EndPhase]), Rule("triggers.once"));

        var units = new Seq<UnitDefinition>(data.Units.Select(CreateUnit));
        var weapons = new Seq<WeaponDefinition>(data.Units.Select(CreateWeapon));
        var terrain = new Seq<TerrainDefinition>(data.Terrain.Select(row => CreateTerrain(row, units)));
        var versions = ContentVersions.Baseline;
        var catalogue = new StartSnapshot(
            new(versions.Contract, versions.Rules, versions.Engine, versions.Content, versions.Replay),
            profile, FirstContactMission.CreateDefinition(terrain), units, weapons, Seq<SystemDefinition>.Empty,
            terrain, new Digest(new string('0', 64)));
        return catalogue with { Digest = ContentDigest.Compute(catalogue) };
    }

    private static WeaponTypeId WeaponId(UnitData unit) => new($"first-contact-{unit.Id}-direct");

    private static WeaponDefinition CreateWeapon(UnitData unit) =>
        new(WeaponId(unit), new Magnitude.ConstantCase(unit.Attack), unit.Range, 1,
            new FireSupply.MissionUnlimitedCase(), Rule("fire.target"), Rule("fire.combine"),
            Option<uint>.None, new WeaponDelivery.DirectFireCase());

    private static UnitDefinition CreateUnit(UnitData unit)
    {
        var skimmer = unit.GevMovement.HasValue;
        MovementBudget budget = unit.GevMovement is uint gev
            ? new MovementBudget.TwoPhasesCase(unit.Movement, gev)
            : new MovementBudget.OnePhaseCase(unit.Movement);
        return new(new UnitTypeId(unit.Id), skimmer ? MovementKind.Skimmer : MovementKind.Tracked, budget, skimmer,
            new DamageDefinition.DisablingCase(Rule("damage.disable"), Rule("recover.specific")),
            new([new(new AbilityId("fire"), WeaponId(unit))]), new RepairClassId("first-contact-vehicle"),
            Option<CargoDefinition>.None, new DefenseModel.ScalarCase(new Magnitude.ConstantCase(unit.Defense)),
            Option<EngineeringDefinition>.None, UnitCategory.Vehicle, skimmer ? TerrainAccess.Skimmer : TerrainAccess.Land,
            new SetupCost.PerUnitCase(unit.Cost));
    }

    private static TerrainDefinition CreateTerrain(TerrainData row, Seq<UnitDefinition> units)
    {
        DefenseAdjustment defense = row.DefenseFactor == 1
            ? new DefenseAdjustment.UnchangedCase()
            : new DefenseAdjustment.MultiplyCase(new Rational(row.DefenseFactor, 1), Rule("round.integer"));
        return new(new TerrainId($"first-contact-{row.Ground.ToString().ToLowerInvariant()}"),
            new([
                new(MovementKind.Tracked, new EntryCost.CostCase(row.TrackedCost)),
                new(MovementKind.Skimmer, new EntryCost.CostCase(row.SkimmerCost)),
                new(MovementKind.Infantry, new EntryCost.CostCase(row.TrackedCost)),
                new(MovementKind.AmphibiousInfantry, new EntryCost.CostCase(row.TrackedCost)),
                new(MovementKind.Fixed, new EntryCost.ImpassableCase()),
                new(MovementKind.System, new EntryCost.CostCase(row.TrackedCost)),
            ]),
            new(units.Select(unit => new DefenseEntry(unit.Id, defense))), row.BlocksSight,
            row.EntryEffect ? Option<RuleRef>.Some(Rule("terrain.hazard")) : Option<RuleRef>.None, row.Ground);
    }

    private sealed record CatalogData(UnitData[] Units, TerrainData[] Terrain);
    private sealed record UnitData(string Id, uint Attack, uint Range, uint Defense, uint Movement, uint? GevMovement, uint Cost);
    private sealed record TerrainData(GroundKind Ground, uint TrackedCost, uint SkimmerCost, int DefenseFactor, bool BlocksSight, bool EntryEffect);
}
