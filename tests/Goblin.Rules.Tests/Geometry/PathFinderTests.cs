using Goblin.Contracts;
using Goblin.Rules.Geometry;
using Xunit;

namespace Goblin.Rules.Tests.Geometry;

public sealed class PathFinderTests
{
    [Fact] // CT-63 distinguishing case; (cost,r,q) would select the wrong route.
    public void EqualCostUsesFullNeighbourIndexSequenceRegardlessOfMapEnumeration()
    {
        PathCell[] map = [new(new(0, 0), 1), new(new(0, 1), 1), new(new(-1, 1), 1), new(new(-1, 2), 1)];
        foreach (var order in new[] { map, map.Reverse().ToArray(), new[] { map[2], map[3], map[1], map[0] } })
        {
            var result = Assert.IsType<PathSuggestion>(PathFinder.Suggest(order, new(0, 0), new(-1, 2), 2));
            Assert.Equal(2UL, result.Cost);
            Assert.Equal(new Hex[] { new(0, 1), new(-1, 2) }, result.Path); // [1,2], not [2,1]
        }
    }

    [Fact]
    public void CheaperWeightedRouteWinsBeforeLexicographicPreference()
    {
        PathCell[] map = [new(new(0, 0), 1), new(new(0, 1), 9), new(new(-1, 1), 1), new(new(-1, 2), 1)];
        var result = Assert.IsType<PathSuggestion>(PathFinder.Suggest(map, new(0, 0), new(-1, 2), 20));
        Assert.Equal(2UL, result.Cost);
        Assert.Equal(new Hex[] { new(-1, 1), new(-1, 2) }, result.Path);
    }

    [Fact]
    public void EnteredStopIsReachableButCannotBeExpandedAndStoppedOccupiedStartCanLeave()
    {
        PathCell[] map = [new(new(0, 0), 1, Blocked: true, StopsMovement: true), new(new(1, 0), 1, StopsMovement: true), new(new(2, 0), 1)];
        Assert.IsType<PathSuggestion>(PathFinder.Suggest(map, new(0, 0), new(1, 0), 2));
        Assert.Null(PathFinder.Suggest(map, new(0, 0), new(2, 0), 20));
        Assert.IsType<PathSuggestion>(PathFinder.Suggest(map, new(1, 0), new(2, 0), 1));
        Assert.Null(PathFinder.Suggest(map, new(2, 0), new(0, 0), 20));
    }

    [Fact]
    public void BudgetIsStrictZeroStepIsEmptyAndCostsDoNotOverflowUInt32()
    {
        PathCell[] map = [new(new(0, 0), 1), new(new(1, 0), uint.MaxValue), new(new(2, 0), uint.MaxValue)];
        var start = new Hex(0, 0); var end = new Hex(2, 0);
        Assert.Null(PathFinder.Suggest(map, start, new(1, 0), 0));
        Assert.Null(PathFinder.Suggest(map, start, end, uint.MaxValue));
        var result = Assert.IsType<PathSuggestion>(PathFinder.Suggest(map, start, end, ulong.MaxValue));
        Assert.Equal(8589934590UL, result.Cost);
        Assert.Null(PathFinder.Suggest(map, start, end, result.Cost - 1));
        Assert.Equal(result, PathFinder.Suggest(map, start, end, result.Cost));
        var zero = Assert.IsType<PathSuggestion>(PathFinder.Suggest(map, start, start, 0));
        Assert.Equal(0UL, zero.Cost); Assert.Empty(zero.Path);
    }

    [Fact]
    public void MissingBlockedAndOutOfI32NeighboursAreNeverInvented()
    {
        PathCell[] map = [new(new(int.MaxValue, 0), 1), new(new(int.MinValue, 0), 1)];
        Assert.Null(PathFinder.Suggest(map, map[0].Hex, map[1].Hex, ulong.MaxValue));
        Assert.Null(PathFinder.Suggest(map, new(0, 0), map[1].Hex, 10));
        PathCell[] occupied = [new(new(0, 0), 1), new(new(1, 0), 1, Blocked: true)];
        Assert.Null(PathFinder.Suggest(occupied, new(0, 0), new(1, 0), 10));
    }

    [Fact]
    public void ZeroCostsAndDuplicateCellsAreExplicitCallerErrors()
    {
        Assert.Throws<ArgumentException>(() => PathFinder.Suggest([new(new(0, 0), 0)], new(0, 0), new(0, 0), 1));
        Assert.Throws<ArgumentException>(() => PathFinder.Suggest([new(new(0, 0), 1), new(new(0, 0), 2)], new(0, 0), new(0, 0), 1));
    }

    [Fact]
    public void WeightedSmallGraphsAgreeWithIndependentExhaustiveSimplePaths()
    {
        for (var pattern = 0; pattern < 12; pattern++)
        {
            var cells = (from r in Enumerable.Range(0, 3) from q in Enumerable.Range(0, 3)
                select new PathCell(new(q, r), (uint)(1 + (q + 2 * r + pattern) % 3),
                    Blocked: (q + 4 * r + pattern) % 7 == 0, StopsMovement: (2 * q + r + pattern) % 6 == 0)).ToArray();
            var start = new Hex(0, 0); var target = new Hex(2, 2);
            var expected = Exhaustive(cells, start, target, 12);
            Assert.Equal(expected, PathFinder.Suggest(cells, start, target, 12));
            Assert.Equal(expected, PathFinder.Suggest(cells.Reverse(), start, target, 12));
        }
    }

    [Fact]
    public void Complete_reachable_map_agrees_with_independent_exhaustive_paths_including_blocked_stopped_start()
    {
        for (var pattern = 0; pattern < 12; pattern++)
        {
            var cells = (from r in Enumerable.Range(0, 3) from q in Enumerable.Range(0, 3)
                select new PathCell(new(q, r), (uint)(1 + (q + 2 * r + pattern) % 3),
                    Blocked: (q + 4 * r + pattern) % 7 == 0, StopsMovement: (2 * q + r + pattern) % 6 == 0)).ToArray();
            var start = new Hex(0, 0);
            var reachable = PathFinder.Reachable(cells.Reverse(), start, 8);
            foreach (var target in cells.Select(c => c.Hex))
                Assert.Equal(Exhaustive(cells, start, target, 8), reachable.GetValueOrDefault(target));
        }
    }

    // No production pathfinder, priority queue or neighbour helper is used by this reference.
    private static PathSuggestion? Exhaustive(PathCell[] cells, Hex start, Hex target, ulong budget)
    {
        (int Q, int R)[] directions = [(1, 0), (0, 1), (-1, 1), (-1, 0), (0, -1), (1, -1)];
        PathSuggestion? best = null; string? bestIndices = null;
        var visited = new HashSet<Hex> { start };
        void Visit(Hex current, ulong cost, List<Hex> path, string indices)
        {
            if (current == target)
            {
                if (best is null || cost < best.Cost || cost == best.Cost && string.CompareOrdinal(indices, bestIndices) < 0)
                { best = new PathSuggestion(new Seq<Hex>(path), cost); bestIndices = indices; }
                return;
            }
            if (current != start && cells.Single(c => c.Hex == current).StopsMovement) return;
            for (var i = 0; i < directions.Length; i++)
            {
                var next = new Hex(current.Q + directions[i].Q, current.R + directions[i].R);
                var cell = cells.SingleOrDefault(c => c.Hex == next);
                if (cell is null || cell.Blocked || visited.Contains(next) || cost + cell.EntryCost > budget) continue;
                visited.Add(next); path.Add(next);
                Visit(next, cost + cell.EntryCost, path, indices + (char)('0' + i));
                path.RemoveAt(path.Count - 1); visited.Remove(next);
            }
        }
        Visit(start, 0, [], "");
        return best;
    }
}
