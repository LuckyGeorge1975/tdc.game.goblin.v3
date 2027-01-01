using Goblin.Content.FirstContact;
using Xunit;

namespace Goblin.Content.Tests;

/// <summary>Checks the first-contact mission data against the numbers printed in docs/first-contact.md.</summary>
public sealed class FirstContactMissionTests
{
    private static int HexDistance(FirstContactCell a, FirstContactCell b)
    {
        var dq = a.Q - b.Q; var dr = a.Row - b.Row;
        return (Math.Abs(dq) + Math.Abs(dr) + Math.Abs(dq + dr)) / 2;
    }

    [Fact]
    public void Board_has_320_cells_and_every_unit_lies_on_it()
    {
        Assert.Equal(320, FirstContactMission.Columns * FirstContactMission.Rows);
        Assert.All(FirstContactMission.Units, unit =>
        {
            Assert.InRange(unit.Cell.Column, 0, FirstContactMission.Columns - 1);
            Assert.InRange(unit.Cell.Row, 0, FirstContactMission.Rows - 1);
        });
    }

    [Fact]
    public void Fourteen_units_with_unique_ids_and_unique_cells()
    {
        Assert.Equal(14, FirstContactMission.Units.Count);
        Assert.Equal(14, FirstContactMission.Units.Select(u => u.Id).Distinct().Count());
        Assert.Equal(14, FirstContactMission.Units.Select(u => u.Cell).Distinct().Count());
    }

    [Fact]
    public void Seat_b_positions_match_the_printed_table()
    {
        var expected = new Dictionary<string, FirstContactCell>
        {
            ["b-assault-1"] = new(16, 9), ["b-assault-2"] = new(16, 6), ["b-combat-skimmer-1"] = new(17, 3),
            ["b-light-skimmer-1"] = new(17, 13), ["b-recon-1"] = new(15, 11), ["b-recon-2"] = new(15, 4), ["b-rocket-1"] = new(18, 8),
        };
        var actual = FirstContactMission.SeatB.ToDictionary(u => u.Id, u => u.Cell);
        Assert.Equal(expected, actual);
        Assert.All(FirstContactMission.SeatB, unit => Assert.Equal("B", unit.Seat));
    }

    [Fact]
    public void Seat_b_mirrors_seat_a_in_type_stats_and_cost()
    {
        foreach (var (a, b) in FirstContactMission.SeatA.Zip(FirstContactMission.SeatB))
        {
            Assert.Equal("b-" + a.Id["a-".Length..], b.Id);
            Assert.Equal(a.CatalogId, b.CatalogId);
            Assert.Equal(a.Stats, b.Stats);
            Assert.Equal(a.Cost, b.Cost);
        }
    }

    [Fact]
    public void Each_seat_spends_exactly_the_budget_of_33()
    {
        Assert.Equal(FirstContactMission.BudgetPerSeat, FirstContactMission.SeatA.Sum(u => u.Cost));
        Assert.Equal(FirstContactMission.BudgetPerSeat, FirstContactMission.SeatB.Sum(u => u.Cost));
    }

    [Fact]
    public void Terrain_counts_match_the_document_and_the_mirror_doubles_them()
    {
        var seatA = FirstContactMission.SeatATerrain.Values.GroupBy(t => t).ToDictionary(g => g.Key, g => g.Count());
        Assert.Equal(9, seatA[FirstContactTerrain.Forest]);
        Assert.Equal(5, seatA[FirstContactTerrain.Ridge]);
        Assert.Equal(3, seatA[FirstContactTerrain.City]);
        Assert.Equal(5, seatA[FirstContactTerrain.Swamp]);

        Assert.Equal(44, FirstContactMission.Terrain.Count);
        Assert.Equal(276, FirstContactMission.Columns * FirstContactMission.Rows - FirstContactMission.Terrain.Count);
    }

    [Fact]
    public void Every_terrain_cell_has_a_rotated_partner_with_the_same_terrain()
    {
        foreach (var (cell, terrain) in FirstContactMission.Terrain)
            Assert.Equal(terrain, FirstContactMission.TerrainAt(cell.Rotated180));
    }

    [Fact]
    public void Seat_a_terrain_and_its_mirror_do_not_overlap()
    {
        var rotated = FirstContactMission.SeatATerrain.Keys.Select(c => c.Rotated180).ToHashSet();
        Assert.Empty(rotated.Intersect(FirstContactMission.SeatATerrain.Keys));
    }

    [Fact]
    public void Units_start_on_open_ground()
    {
        Assert.All(FirstContactMission.Units, unit => Assert.Equal(FirstContactTerrain.Open, FirstContactMission.TerrainAt(unit.Cell)));
    }

    [Fact]
    public void Closest_enemy_distance_is_eleven()
    {
        var minimum = FirstContactMission.SeatA.SelectMany(a => FirstContactMission.SeatB.Select(b => HexDistance(a.Cell, b.Cell))).Min();
        Assert.Equal(11, minimum);
    }

    [Fact]
    public void Offset_to_axial_conversion_follows_the_document_formula()
    {
        Assert.Equal(0, new FirstContactCell(3, 6).Q);
        Assert.Equal(2, new FirstContactCell(3, 2).Q);
        Assert.Equal(-1, new FirstContactCell(0, 3).Q);
    }

    [Fact]
    public void Printed_terrain_examples_are_present_in_the_mirrored_board()
    {
        Assert.Equal(FirstContactTerrain.Forest, FirstContactMission.TerrainAt(new(5, 1)));
        Assert.Equal(FirstContactTerrain.Forest, FirstContactMission.TerrainAt(new(14, 14)));
        Assert.Equal(FirstContactTerrain.City, FirstContactMission.TerrainAt(new(12, 12)));
        Assert.Equal(FirstContactTerrain.Swamp, FirstContactMission.TerrainAt(new(17, 12)));
    }

    [Fact]
    public void Reference_dice_and_seed_match_the_document()
    {
        Assert.Equal(42, FirstContactMission.SeedValue);
        Assert.Equal(54, FirstContactMission.StreamValue);
        Assert.Equal(new[] { 4, 4, 3, 2, 2, 5 }, FirstContactMission.ReferenceDice);
    }
}
