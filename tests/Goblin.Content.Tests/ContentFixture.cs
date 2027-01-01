using Xunit;
using System.Text;
using System.Text.RegularExpressions;
using Goblin.Content;
using Goblin.Contracts;

namespace Goblin.Content.Tests;

/// <summary>
/// Small self-contained start snapshot built only from Contracts. It is not a rules package: Content never checks
/// rule identifiers or roster legality, so the data only needs to be well-formed and referentially complete.
/// The digest is sealed by an independent text-level implementation of the baseline formula, not by product code.
/// </summary>
internal static class ContentFixture
{
    internal static readonly SeatId A = new("A"), B = new("B");
    internal static readonly RequestLimits Limits = new(1_000_000, 10_000, 1_000, 100);
    internal static RuleRef Rule(string id) => new(new RuleId(id), new VersionId("r1"));
    internal static Seq<T> S<T>(params T[] items) => new(items);

    internal static StartSnapshot Valid()
    {
        var rifle = new WeaponTypeId("rifle"); var cannon = new WeaponTypeId("cannon");
        WeaponDefinition Weapon(WeaponTypeId id, uint attack) => new(id, new Magnitude.ConstantCase(attack), 3, 1, new FireSupply.MissionUnlimitedCase(),
            Rule("fire.target"), Rule("fire.combine"), Option<uint>.None, new WeaponDelivery.DirectFireCase());
        var system = new SystemDefinition(new SystemTypeId("platform"), 6,
            S<ComponentDefinition>(new ComponentDefinition.WeaponCase(new(new ComponentId("gun"), cannon, new AbilityId("gun-ability"))),
                new ComponentDefinition.ToolCase(new(new ComponentId("tool"), Rule("engineering.standard"), 2)),
                new ComponentDefinition.BayCase(new(new ComponentId("bay"), new CargoPolicyId("deck"), 2))),
            new MovementBudget.OnePhaseCase(2), Rule("destruct.system"));
        UnitDefinition Unit(string id, UnitCategory category, MovementKind kind, DamageDefinition damage, Seq<AbilityDefinition> abilities,
            Option<CargoDefinition>? cargo = null, Option<EngineeringDefinition>? engineering = null) => new(new UnitTypeId(id), kind,
            kind == MovementKind.Fixed ? new MovementBudget.NoMoveCase() : new MovementBudget.OnePhaseCase(2), false, damage, abilities, new RepairClassId("repair"),
            cargo ?? Option<CargoDefinition>.None, new DefenseModel.ScalarCase(new Magnitude.ConstantCase(2)), engineering ?? Option<EngineeringDefinition>.None,
            category, TerrainAccess.Land, new SetupCost.PerUnitCase(3));
        var units = S(
            Unit("soldier", UnitCategory.Infantry, MovementKind.Infantry, new DamageDefinition.FixedInfantryCase(2, Rule("damage.fixed")), S(new AbilityDefinition(new AbilityId("fire"), rifle))),
            Unit("truck", UnitCategory.Vehicle, MovementKind.Tracked, new DamageDefinition.DisablingCase(Rule("damage.disable"), Rule("recover.specific")), Seq<AbilityDefinition>.Empty,
                Option<CargoDefinition>.Some(new(new CargoPolicyId("deck"), S(new UnitTypeId("soldier")), 2, Rule("cargo.cost"), Rule("cargo.mix"), Rule("cargo.transfer"), Rule("cargo.fire"), Rule("cargo.loss")))),
            Unit("engineer", UnitCategory.System, MovementKind.System, new DamageDefinition.SystemCase(system.Id), S(new AbilityDefinition(new AbilityId("gun-ability"), cannon)),
                engineering: Option<EngineeringDefinition>.Some(new(Rule("engineering.standard"), new(3, 3), new ToolRequirement.AtLeastCase(1, S(new ComponentId("tool")))))),
            Unit("core", UnitCategory.Building, MovementKind.Fixed, new DamageDefinition.DisablingCase(Rule("damage.disable"), Rule("recover.specific")), Seq<AbilityDefinition>.Empty));
        TerrainDefinition Terrain(string id, GroundKind ground, EntryCost cost) => new(new TerrainId(id),
            S(new MovementCostEntry(MovementKind.Infantry, cost), new MovementCostEntry(MovementKind.Tracked, cost)),
            S(new DefenseEntry(new UnitTypeId("soldier"), new DefenseAdjustment.UnchangedCase())), false, Option<RuleRef>.None, ground);
        var terrain = S(Terrain("Open", GroundKind.Open, new EntryCost.CostCase(1)), Terrain("River", GroundKind.River, new EntryCost.ImpassableCase()));
        var cells = from r in Enumerable.Range(0, 3) from q in Enumerable.Range(0, 5) select new TerrainCell(new(q, r), new TerrainId("Open"), false);
        InitialUnit Placed(string id, string type, SeatId owner, int q) => new(new UnitId(id), new UnitTypeId(type), owner, new InitialPlacement.MapCellCase(new Hex(q, 0)), Option<uint>.None);
        var wave = new ReinforcementWave(new WaveId("wave"), A, new ActivationRef(A, 2), new WaveRelease.ByTriggerCase(),
            S(new WaveUnit(new(new UnitId("reserve"), new UnitTypeId("soldier"), A, new InitialPlacement.WaveEntryCase(), Option<uint>.None), S(new Hex(0, 2), new Hex(1, 2)))));
        var trigger = new MissionTrigger(new TriggerId("trigger"), ConditionMode.All,
            S<TriggerCondition>(new TriggerCondition.UnitDestroyedCase(new UnitId("guard")), new TriggerCondition.AtActivationCase(new ActivationRef(A, 3), Boundary.BeforeActivation)),
            S<TriggerAction>(new TriggerAction.ActivateWaveCase(wave.Id), new TriggerAction.ChangeTerrainCase(new Hex(2, 1), MissionTerrainTransition.OpenToRubble)),
            Rule("triggers.once"), TriggerRepeat.Once);
        var mission = new MissionDefinition(new MissionId("fixture"), S(new SeatDefinition(A, new RoleId("attacker")), new SeatDefinition(B, new RoleId("defender"))), A, new(cells),
            S(Placed("scout", "soldier", A, 0), Placed("guard", "soldier", B, 2), Placed("core", "core", B, 4)),
            new GoalDefinition.CoreCase(new GoalId("goal"), A, B, new UnitId("core")), Option<MissionTurnLimit>.Some(new(8)), S(wave), S(trigger), S(new ForceBudget(A, 20)));
        var profile = new RuleProfile(new ProfileId("fixture.profile"), new VersionId("r1"), S(Rule("fire.target")), Rule("visibility.open"),
            S(Phase.Movement, Phase.Fire, Phase.Gev), Rule("los.strict"), Rule("path.cost-lex"), Rule("goal.standard"), new ClockPolicy.NoClockCase(),
            S(CommandKind.EndPhase), Rule("triggers.once"));
        var versions = new VersionSet(new("goblin.contracts.v1"), new("goblin.rules.v1"), new("goblin.rules-engine.v1"), new("goblin.content.v1"), new("goblin.replay.v1"));
        return Seal(new(versions, profile, mission, units, S(Weapon(cannon, 4), Weapon(rifle, 2)), S(system), terrain, new Digest(new string('0', 64))));
    }

    internal static StartSnapshot Seal(StartSnapshot snapshot) => snapshot with { Digest = new Digest(IndependentDigest(ContractJson.SerializeHost(snapshot))) };
    internal static StartSnapshot Mission(StartSnapshot s, Func<MissionDefinition, MissionDefinition> change) => Seal(s with { Mission = change(s.Mission) });

    /// <summary>Text-level reference: remove the leading canonical <c>"digest":"…",</c> member, prefix domain and LF, SHA-256.</summary>
    internal static string IndependentDigest(byte[] canonical)
    {
        var text = Encoding.UTF8.GetString(canonical);
        var match = Regex.Match(text, "^\\{\"digest\":\"[0-9a-f]{64}\",");
        if (!match.Success) throw new InvalidOperationException("Canonical StartSnapshot must start with the digest member.");
        var body = "{" + text[match.Length..];
        return Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes("goblin.start.v1\n" + body)));
    }

    internal static byte[] Bytes(StartSnapshot s) => ContractJson.SerializeHost(s);
    internal static ContentRequest Request(string id = "fixture", Digest? expected = null, string schema = "goblin.content.v1") =>
        new(new ContentSource.EmbeddedCase(new ContentId(id)), new VersionId(schema), expected is { } d ? Option<Digest>.Some(d) : Option<Digest>.None);
    internal static ContentLoader Loader(byte[] bytes, string id = "fixture") => new(new EmbeddedContentSources([new(id, bytes)]));
    internal static async Task<ContentResult> Load(StartSnapshot s, RequestLimits? limits = null, ContentRequest? request = null) =>
        await Loader(Bytes(s)).LoadAsync(request ?? Request(), limits ?? Limits, TestContext.Current.CancellationToken);
    internal static async Task<ContentResult> LoadBytes(byte[] bytes, RequestLimits? limits = null, ContentRequest? request = null) =>
        await Loader(bytes).LoadAsync(request ?? Request(), limits ?? Limits, TestContext.Current.CancellationToken);

    internal static string Describe(ValidationIssue issue) =>
        $"{issue.Code}@/{string.Join('/', issue.Path.Select(p => p switch { PathPart.FieldCase f => f.Name, PathPart.IndexCase i => i.Value.ToString(), _ => "?" }))}" +
        (issue.InputId is Option<IdText>.SomeCase id ? $"#{id.Value.Value}" : "");
    internal static string[] Issues(ContentResult result) => Assert.IsType<ContentResult.InvalidCase>(result).Issues.Select(Describe).ToArray();
}
