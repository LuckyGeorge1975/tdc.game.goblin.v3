using System.Text;
using System.Text.Json.Nodes;
using Goblin.Content;
using Goblin.Content.FirstContact;
using Goblin.Contracts;
using Goblin.Rules.Tests.Validation;
using Xunit;

namespace Goblin.Rules.Tests.Missions;

public sealed class FirstContactStartTests
{
    private static readonly StartSnapshot Reference = CreateTestReference();
    private static readonly StartSnapshot Candidate = FirstContactMission.CreateSnapshot(Reference);
    private static readonly FirstContactRules Rules = new(StartFixture.Bind(Reference));

    [Fact]
    public async Task EmbeddedMissionLoadsAndPassesTrustedStartValidation()
    {
        var loaded = Assert.IsType<ContentResult.LoadedCase>(
            await Load(ContractJson.SerializeHost(Candidate), Option<Digest>.Some(Candidate.Digest)));
        var snapshot = loaded.Snapshot;
        Assert.Empty(Rules.ValidateStart(snapshot));
        Assert.Equal(320, snapshot.Mission.Cells.Count);
        Assert.Equal(14, snapshot.Mission.InitialUnits.Count);
        Assert.Equal(new SeatId("A"), snapshot.Mission.StartingSeat);
        Assert.IsType<GoalDefinition.EliminationCase>(snapshot.Mission.Goal);
        Assert.All(snapshot.Mission.ForceBudgets, budget => Assert.Equal(33u, budget.Maximum));
        Assert.All(snapshot.Mission.Cells, cell => Assert.False(cell.Road));
        Assert.Equal(new TerrainId("fixture-Urban"), snapshot.Mission.Cells.Single(c => c.Hex == new Hex(6, 3)).TerrainId);
        Assert.Equal(new TerrainId("fixture-Marsh"), snapshot.Mission.Cells.Single(c => c.Hex == new Hex(10, 6)).TerrainId);

        // DP-01 / PTS, DP-04, DP-06 and MOV-REST: compare the mission's printed data to the test catalogue.
        foreach (var printed in FirstContactMission.Units)
        {
            var unit = snapshot.Mission.InitialUnits.Single(u => u.Id.Value == printed.Id);
            Assert.Equal(new Hex(printed.Cell.Q, printed.Cell.Row), Assert.IsType<InitialPlacement.MapCellCase>(unit.Placement).Hex);
            Assert.Equal(printed.Seat, unit.Owner.Value);
            Assert.Equal(printed.CatalogId, unit.TypeId.Value);
            var definition = snapshot.UnitDefinitions.Single(u => u.Id == unit.TypeId);
            Assert.IsType<DamageDefinition.DisablingCase>(definition.Damage);
            Assert.Equal((uint)printed.Cost, Assert.IsType<SetupCost.PerUnitCase>(definition.SetupCost).Points);
            var defense = Assert.IsType<DefenseModel.ScalarCase>(definition.Defense);
            Assert.Equal(new Magnitude.ConstantCase((uint)printed.Stats.Defense), defense.Value);
            MovementBudget movement = printed.Stats.GevMovement is int gev
                ? new MovementBudget.TwoPhasesCase((uint)printed.Stats.Movement, (uint)gev)
                : new MovementBudget.OnePhaseCase((uint)printed.Stats.Movement);
            Assert.Equal(movement, definition.Movement);
            var weapon = snapshot.Weapons.Single(w => w.Id == Assert.Single(definition.Weapons).WeaponTypeId);
            Assert.Equal(new Magnitude.ConstantCase((uint)printed.Stats.Attack), weapon.Attack);
            Assert.Equal((uint)printed.Stats.Range, weapon.Range);
            Assert.Equal(1u, weapon.UsesPerActivation);
            Assert.IsType<FireSupply.MissionUnlimitedCase>(weapon.Supply);
            Assert.IsType<WeaponDelivery.DirectFireCase>(weapon.Delivery);
        }
    }

    [Theory]
    [InlineData(true, "forceBudgets", "maximum")]
    [InlineData(false, "initialUnits", "hex")]
    public async Task LoaderAcceptsSealedSnapshotsWithRosterErrorsThatRulesReject(
        bool overBudget, string collection, string field)
    {
        var mission = Candidate.Mission;
        mission = overBudget
            ? mission with { ForceBudgets = new(mission.ForceBudgets.Select(b => b with { Maximum = 32 })) }
            : mission with
            {
                InitialUnits = new(mission.InitialUnits.Select((unit, index) =>
                    index == 1 ? unit with { Placement = mission.InitialUnits[0].Placement } : unit)),
            };
        var variant = StartFixture.Mission(Candidate, mission);
        var loaded = Assert.IsType<ContentResult.LoadedCase>(
            await Load(ContractJson.SerializeHost(variant), Option<Digest>.Some(variant.Digest)));
        var issues = Rules.ValidateStart(loaded.Snapshot);
        Assert.Equal(overBudget ? 2 : 1, issues.Count);
        Assert.All(issues, issue =>
        {
            Assert.Equal(ValidationCode.InvalidRoster, issue.Code);
            Assert.Equal(new PathPart.FieldCase("mission"), issue.Path[0]);
            Assert.Equal(new PathPart.FieldCase(collection), issue.Path[1]);
            Assert.Equal(new PathPart.FieldCase(field), issue.Path[^1]);
        });
    }

    [Fact]
    public async Task DuplicateUnitIdFailsStructuralValidation()
    {
        var raw = JsonNode.Parse(ContractJson.SerializeHost(Candidate))!;
        var units = raw["mission"]!["initialUnits"]!.AsArray();
        units[1]!["id"] = units[0]!["id"]!.DeepClone();
        var rejected = Assert.IsType<ContentResult.InvalidCase>(
            await Load(Encoding.UTF8.GetBytes(raw.ToJsonString()), Option<Digest>.None));
        Assert.Equal(ValidationCode.DuplicateId, Assert.Single(rejected.Issues).Code);

        var mission = Candidate.Mission;
        var duplicate = mission with
        {
            InitialUnits = new(mission.InitialUnits.Select((unit, index) =>
                index == 1 ? unit with { Id = mission.InitialUnits[0].Id } : unit)),
        };
        Assert.Equal(ValidationCode.DuplicateId, Assert.Single(Rules.ValidateStart(Candidate with { Mission = duplicate })).Code);
    }

    // Test-only catalogue. Terrain IDs deliberately differ from the ground names.
    private static StartSnapshot CreateTestReference()
    {
        var reference = StartFixture.Create();
        return StartFixture.Seal(reference with
        {
            Profile = reference.Profile with { Id = new ProfileId("fixture-first-contact") },
            Terrain = new(reference.Terrain.Select(t => t with { Id = new TerrainId($"fixture-{t.Id.Value}") })),
            Mission = reference.Mission with
            {
                Cells = new(reference.Mission.Cells.Select(c => c with { TerrainId = new TerrainId($"fixture-{c.TerrainId.Value}") })),
            },
        });
    }


    private static ValueTask<ContentResult> Load(byte[] bytes, Option<Digest> digest)
    {
        var reader = new EmbeddedContentSources([new("first-contact", bytes)]);
        var request = new ContentRequest(new ContentSource.EmbeddedCase(new("first-contact")), Candidate.Versions.Content, digest);
        return new ContentLoader(reader).LoadAsync(request, new(1_000_000, 10_000, 1_000, 100), TestContext.Current.CancellationToken);
    }
}
