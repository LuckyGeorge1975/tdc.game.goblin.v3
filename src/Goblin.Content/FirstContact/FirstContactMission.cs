using System.Collections.Frozen;
using System.Text.Json;
using System.Text.Json.Serialization;
using Goblin.Contracts;

namespace Goblin.Content.FirstContact;

/// <summary>Terrain named by docs/first-contact.md. Sight and movement effects are decided by Rules, not here.</summary>
public enum FirstContactTerrain { Open, Forest, Ridge, City, Swamp }

/// <summary>Cell in odd-r offset coordinates (column 0..19, row 0..15).</summary>
public readonly record struct FirstContactCell(int Column, int Row)
{
    /// <summary>Axial q of the offset address: q = c − ⌊r/2⌋.</summary>
    public int Q => Column - Row / 2;

    /// <summary>Point reflection used for seat B: (c,r) → (19−c, 15−r).</summary>
    public FirstContactCell Rotated180 => new(FirstContactMission.Columns - 1 - Column, FirstContactMission.Rows - 1 - Row);
}

/// <summary>Printed stats A/R/D/M of a unit; <see cref="GevMovement"/> is set only for skimmers (M 4+3).</summary>
public readonly record struct FirstContactStats(int Attack, int Range, int Defense, int Movement, int? GevMovement = null);

public sealed record FirstContactUnit(string Id, string CatalogId, string Seat, FirstContactStats Stats, int Cost, FirstContactCell Cell);

/// <summary>
/// Mission data for <c>first-contact</c> as specified in docs/first-contact.md (draft on 1c2a0c9, issue #121).
/// Seat B is derived from the seat A list by the 180° rotation and the prefix rule from the document.
/// Contract start data requires a separately supplied trusted catalogue.
/// </summary>
public static class FirstContactMission
{
    public const int Columns = 20;
    public const int Rows = 16;
    public const int BudgetPerSeat = 33;
    public const int SeedValue = 42;
    public const int StreamValue = 54;
    public const string Goal = "eliminate-opponent";

    private static readonly MissionData Data = LoadData();

    /// <summary>First six W6 results of the reference run (seed 42, stream 54). Consumed by the later engine replay only.</summary>
    public static IReadOnlyList<int> ReferenceDice { get; } = Array.AsReadOnly(Data.ReferenceDice);

    /// <summary>Seat A units as printed in the document. Seat B is not listed here.</summary>
    public static IReadOnlyList<FirstContactUnit> SeatA { get; } = Array.AsReadOnly(Data.SeatA);

    /// <summary>Seat B units: same list as seat A, with the prefix replaced and the position rotated by 180°.</summary>
    public static IReadOnlyList<FirstContactUnit> SeatB { get; } =
        Array.AsReadOnly(SeatA.Select(unit => unit with
        {
            Id = "b-" + unit.Id["a-".Length..],
            Seat = "B",
            Cell = unit.Cell.Rotated180,
        }).ToArray());

    public static IReadOnlyList<FirstContactUnit> Units { get; } = Array.AsReadOnly(SeatA.Concat(SeatB).ToArray());

    /// <summary>Seat A terrain. Every entry also applies to its 180°-rotated cell.</summary>
    public static IReadOnlyDictionary<FirstContactCell, FirstContactTerrain> SeatATerrain { get; } =
        Data.SeatATerrain.ToFrozenDictionary(entry => entry.Cell, entry => entry.Terrain);

    /// <summary>Full board: the seat A terrain plus its rotated mirror. Every other cell is open.</summary>
    public static IReadOnlyDictionary<FirstContactCell, FirstContactTerrain> Terrain { get; } = BuildTerrain();

    public static FirstContactTerrain TerrainAt(FirstContactCell cell) =>
        Terrain.TryGetValue(cell, out var terrain) ? terrain : FirstContactTerrain.Open;

    /// <summary>Projects the embedded layout using the trusted catalogue's terrain IDs.</summary>
    public static MissionDefinition CreateDefinition(Seq<TerrainDefinition> terrain)
    {
        ArgumentNullException.ThrowIfNull(terrain);
        var terrainIds = terrain.ToDictionary(definition => definition.Ground, definition => definition.Id);
        var a = new SeatId("A");
        var b = new SeatId("B");
        var cells = from row in Enumerable.Range(0, Rows)
                    from column in Enumerable.Range(0, Columns)
                    let cell = new FirstContactCell(column, row)
                    select new TerrainCell(new Hex(cell.Q, cell.Row), terrainIds[Ground(TerrainAt(cell))], false);
        var units = Units.Select(unit => new InitialUnit(
            new UnitId(unit.Id), new UnitTypeId(unit.CatalogId), new SeatId(unit.Seat),
            new InitialPlacement.MapCellCase(new Hex(unit.Cell.Q, unit.Cell.Row)), Option<uint>.None));

        return new MissionDefinition(new MissionId("first-contact"),
            new([new(a, new RoleId("attacker")), new(b, new RoleId("defender"))]), a,
            new(cells), new(units), new GoalDefinition.EliminationCase(new GoalId(Goal), new([a, b])),
            Option<MissionTurnLimit>.None, Seq<ReinforcementWave>.Empty, Seq<MissionTrigger>.Empty,
            new([new(a, BudgetPerSeat), new(b, BudgetPerSeat)]));
    }

    /// <summary>
    /// Uses the versions, profile and definitions from a trusted reference supplied by composition.
    /// The reference mission and digest are replaced. The result still requires loader and rules validation.
    /// </summary>
    public static StartSnapshot CreateSnapshot(StartSnapshot trustedReference)
    {
        ArgumentNullException.ThrowIfNull(trustedReference);
        var candidate = trustedReference with { Mission = CreateDefinition(trustedReference.Terrain) };
        return candidate with { Digest = ContentDigest.Compute(candidate) };
    }

    private static GroundKind Ground(FirstContactTerrain terrain) => terrain switch
    {
        FirstContactTerrain.Open => GroundKind.Open,
        FirstContactTerrain.Forest => GroundKind.Forest,
        FirstContactTerrain.Ridge => GroundKind.Ridge,
        FirstContactTerrain.City => GroundKind.Urban,
        FirstContactTerrain.Swamp => GroundKind.Marsh,
        _ => throw new ArgumentOutOfRangeException(nameof(terrain)),
    };


    private static MissionData LoadData()
    {
        const string resourceName = "Goblin.Content.Levels.first-contact.json";
        using var resource = typeof(FirstContactMission).Assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Missing mission resource '{resourceName}'.");
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters = { new JsonStringEnumConverter<FirstContactTerrain>(JsonNamingPolicy.CamelCase) },
            RespectRequiredConstructorParameters = true,
        };
        var data = JsonSerializer.Deserialize<MissionData>(resource, options)
            ?? throw new InvalidOperationException($"Empty mission resource '{resourceName}'.");

        // Keep the public compile-time constants compatible with existing consumers.
        if (data.Columns != Columns || data.Rows != Rows || data.BudgetPerSeat != BudgetPerSeat ||
            data.SeedValue != SeedValue || data.StreamValue != StreamValue || data.Goal != Goal)
        {
            throw new InvalidOperationException($"Mission resource '{resourceName}' disagrees with public mission constants.");
        }

        return data;
    }

    private sealed record MissionData(
        int Columns,
        int Rows,
        int BudgetPerSeat,
        int SeedValue,
        int StreamValue,
        string Goal,
        int[] ReferenceDice,
        FirstContactUnit[] SeatA,
        TerrainEntry[] SeatATerrain);

    private sealed record TerrainEntry(FirstContactCell Cell, FirstContactTerrain Terrain);

    private static IReadOnlyDictionary<FirstContactCell, FirstContactTerrain> BuildTerrain()
    {
        var board = new Dictionary<FirstContactCell, FirstContactTerrain>();
        foreach (var (cell, terrain) in SeatATerrain)
        {
            board.Add(cell, terrain);
            board.Add(cell.Rotated180, terrain);
        }
        return board.ToFrozenDictionary();
    }
}
