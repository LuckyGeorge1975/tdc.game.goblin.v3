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
/// This is not a goblin.content.v1 snapshot: unit damage models, weapon definitions and the rule profile
/// are not bound to a product catalog yet, so no digest-sealed StartSnapshot can be produced here.
/// </summary>
public static class FirstContactMission
{
    public const int Columns = 20;
    public const int Rows = 16;
    public const int BudgetPerSeat = 33;
    public const int SeedValue = 42;
    public const int StreamValue = 54;
    public const string Goal = "eliminate-opponent";

    /// <summary>First six W6 results of the reference run (seed 42, stream 54). Consumed by the later engine replay only.</summary>
    public static IReadOnlyList<int> ReferenceDice { get; } = [4, 4, 3, 2, 2, 5];

    /// <summary>Seat A units as printed in the document. Seat B is not listed here.</summary>
    public static IReadOnlyList<FirstContactUnit> SeatA { get; } =
    [
        new("a-assault-1", "U05", "A", new(4, 2, 3, 3), 6, new(3, 6)),
        new("a-assault-2", "U05", "A", new(4, 2, 3, 3), 6, new(3, 9)),
        new("a-combat-skimmer-1", "U10", "A", new(2, 2, 2, 4, 3), 6, new(2, 12)),
        new("a-light-skimmer-1", "U11", "A", new(1, 2, 1, 4, 3), 3, new(2, 2)),
        new("a-recon-1", "U06", "A", new(2, 2, 2, 3), 3, new(4, 4)),
        new("a-recon-2", "U06", "A", new(2, 2, 2, 3), 3, new(4, 11)),
        new("a-rocket-1", "U03", "A", new(3, 4, 2, 2), 6, new(1, 7)),
    ];

    /// <summary>Seat B units: same list as seat A, with the prefix replaced and the position rotated by 180°.</summary>
    public static IReadOnlyList<FirstContactUnit> SeatB { get; } =
        [.. SeatA.Select(unit => unit with
        {
            Id = "b-" + unit.Id["a-".Length..],
            Seat = "B",
            Cell = unit.Cell.Rotated180,
        })];

    public static IReadOnlyList<FirstContactUnit> Units { get; } = [.. SeatA, .. SeatB];

    /// <summary>Seat A terrain. Every entry also applies to its 180°-rotated cell.</summary>
    public static IReadOnlyDictionary<FirstContactCell, FirstContactTerrain> SeatATerrain { get; } = new Dictionary<FirstContactCell, FirstContactTerrain>
    {
        [new(5, 1)] = FirstContactTerrain.Forest, [new(6, 1)] = FirstContactTerrain.Forest, [new(5, 2)] = FirstContactTerrain.Forest,
        [new(8, 5)] = FirstContactTerrain.Forest, [new(9, 5)] = FirstContactTerrain.Forest, [new(4, 6)] = FirstContactTerrain.Forest,
        [new(4, 7)] = FirstContactTerrain.Forest, [new(14, 3)] = FirstContactTerrain.Forest, [new(15, 3)] = FirstContactTerrain.Forest,
        [new(9, 7)] = FirstContactTerrain.Ridge, [new(10, 7)] = FirstContactTerrain.Ridge, [new(10, 6)] = FirstContactTerrain.Ridge,
        [new(11, 3)] = FirstContactTerrain.Ridge, [new(11, 2)] = FirstContactTerrain.Ridge,
        [new(7, 3)] = FirstContactTerrain.City, [new(8, 3)] = FirstContactTerrain.City, [new(7, 4)] = FirstContactTerrain.City,
        [new(13, 6)] = FirstContactTerrain.Swamp, [new(14, 6)] = FirstContactTerrain.Swamp, [new(13, 7)] = FirstContactTerrain.Swamp,
        [new(2, 3)] = FirstContactTerrain.Swamp, [new(3, 3)] = FirstContactTerrain.Swamp,
    };

    /// <summary>Full board: the seat A terrain plus its rotated mirror. Every other cell is open.</summary>
    public static IReadOnlyDictionary<FirstContactCell, FirstContactTerrain> Terrain { get; } = BuildTerrain();

    public static FirstContactTerrain TerrainAt(FirstContactCell cell) =>
        Terrain.TryGetValue(cell, out var terrain) ? terrain : FirstContactTerrain.Open;

    private static IReadOnlyDictionary<FirstContactCell, FirstContactTerrain> BuildTerrain()
    {
        var board = new Dictionary<FirstContactCell, FirstContactTerrain>();
        foreach (var (cell, terrain) in SeatATerrain)
        {
            board.Add(cell, terrain);
            board.Add(cell.Rotated180, terrain);
        }
        return board;
    }
}
