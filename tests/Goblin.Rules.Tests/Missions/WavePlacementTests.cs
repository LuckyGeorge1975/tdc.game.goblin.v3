using Goblin.Contracts;
using Goblin.Rules.Missions;
using Xunit;

namespace Goblin.Rules.Tests.Missions;

public sealed class WavePlacementTests
{
    [Fact]
    public void Matching_preserves_the_exact_first_vector_of_an_independent_exhaustive_oracle()
    {
        // All 3x3 incidence matrices, two candidate orders and an independently occupied field.
        // The small oracle enumerates complete vectors; production uses augmenting-path feasibility.
        for (var matrix = 0; matrix < 512; matrix++)
            foreach (var reverse in new[] { false, true })
                foreach (var occupiedFirst in new[] { false, true })
                {
                    var candidates = Enumerable.Range(0, 3).Select(unit =>
                    {
                        var cells = Enumerable.Range(0, 3).Where(cell => (matrix & (1 << (unit * 3 + cell))) != 0).Select(cell => new Hex(cell, 0));
                        return (reverse ? cells.Reverse() : cells).ToArray();
                    }).ToArray();
                    var occupied = occupiedFirst ? new HashSet<Hex> { new(0, 0) } : [];
                    var expected = Oracle(candidates, occupied); var actual = WavePlacement.Find(candidates, occupied);
                    if (expected is null) Assert.Null(actual); else Assert.Equal(expected, actual);
                }
    }

    [Fact]
    public void Empty_wave_duplicate_candidates_and_long_augmenting_paths_have_no_special_tie_break()
    {
        Assert.Empty(WavePlacement.Find([], new HashSet<Hex>())!);
        Hex[][] candidates = [[new(0, 0), new(0, 0), new(1, 0)], [new(0, 0), new(2, 0)], [new(0, 0)]];
        Assert.Equal(new[] { new Hex(1, 0), new Hex(2, 0), new Hex(0, 0) }, WavePlacement.Find(candidates, new HashSet<Hex>()));
    }

    private static Hex[]? Oracle(Hex[][] candidates, HashSet<Hex> occupied)
    {
        var used = new HashSet<Hex>(occupied); var vector = new Hex[candidates.Length];
        bool Enumerate(int unit)
        {
            if (unit == candidates.Length) return true;
            foreach (var cell in candidates[unit])
            {
                if (!used.Add(cell)) continue;
                vector[unit] = cell;
                if (Enumerate(unit + 1)) return true;
                used.Remove(cell);
            }
            return false;
        }
        return Enumerate(0) ? vector : null;
    }
}
