using Goblin.Contracts;

namespace Goblin.Rules.Geometry;

/// <summary>Caller-derived traversal facts, not another terrain/occupancy rule matrix.</summary>
internal sealed record PathCell(Hex Hex, uint EntryCost, bool Blocked = false, bool StopsMovement = false);
internal sealed record PathSuggestion(Seq<Hex> Path, ulong Cost);

/// <summary>C1-PATH Dijkstra priority: total cost, then the complete neighbour-index sequence.</summary>
internal static class PathFinder
{
    internal static PathSuggestion? Suggest(IEnumerable<PathCell> cells, Hex start, Hex target, ulong budget)
    {
        ArgumentNullException.ThrowIfNull(target);
        return Search(cells, start, budget, target).GetValueOrDefault(target);
    }

    /// <summary>One search for a complete nominal movement area, using the same cost/index ordering.</summary>
    internal static IReadOnlyDictionary<Hex, PathSuggestion> Reachable(IEnumerable<PathCell> cells, Hex start, ulong budget) =>
        Search(cells, start, budget, null);

    private static Dictionary<Hex, PathSuggestion> Search(IEnumerable<PathCell> cells, Hex start, ulong budget, Hex? target)
    {
        ArgumentNullException.ThrowIfNull(cells); ArgumentNullException.ThrowIfNull(start);
        var map = new Dictionary<Hex, PathCell>();
        foreach (var cell in cells)
        {
            ArgumentNullException.ThrowIfNull(cell); ArgumentNullException.ThrowIfNull(cell.Hex);
            if (cell.EntryCost == 0) throw new ArgumentException("C1-PATH requires positive entry costs.", nameof(cells));
            if (!map.TryAdd(cell.Hex, cell)) throw new ArgumentException("Duplicate traversal cell.", nameof(cells));
        }
        if (!map.ContainsKey(start) || target is not null && !map.ContainsKey(target)) return [];
        // The start's own occupancy/stop does not prevent leaving or a zero-step proposal.
        var initial = new Node(start, 0, [], []);
        var best = new Dictionary<Hex, Node> { [start] = initial };
        var frontier = new PriorityQueue<Node, Node>(NodeOrder.Instance);
        frontier.Enqueue(initial, initial);
        while (frontier.TryDequeue(out var current, out _))
        {
            if (!ReferenceEquals(current, best[current.Hex])) continue;
            if (current.Hex == target) return new() { [current.Hex] = new PathSuggestion(new Seq<Hex>(current.Path), current.Cost) };
            if (current.Hex != start && map[current.Hex].StopsMovement) continue;
            foreach (var (index, hex) in HexCoordinates.Neighbours(current.Hex))
            {
                if (!map.TryGetValue(hex, out var next) || (next.Blocked && hex != start)) continue;
                // Subtract before adding: exact strict budget, no overflow and no guaranteed minimum step.
                if ((ulong)next.EntryCost > budget - current.Cost) continue;
                var candidate = new Node(hex, current.Cost + next.EntryCost, [.. current.Indices, index], [.. current.Path, hex]);
                if (best.TryGetValue(hex, out var known) && NodeOrder.Instance.Compare(candidate, known) >= 0) continue;
                best[hex] = candidate;
                frontier.Enqueue(candidate, candidate);
            }
        }
        if (target is not null) return [];
        return best.ToDictionary(p => p.Key, p => new PathSuggestion(new Seq<Hex>(p.Value.Path), p.Value.Cost));
    }

    private sealed record Node(Hex Hex, ulong Cost, int[] Indices, Hex[] Path);
    private sealed class NodeOrder : IComparer<Node>
    {
        internal static readonly NodeOrder Instance = new();
        public int Compare(Node? a, Node? b)
        {
            ArgumentNullException.ThrowIfNull(a); ArgumentNullException.ThrowIfNull(b);
            var cost = a.Cost.CompareTo(b.Cost);
            return cost != 0 ? cost : a.Indices.AsSpan().SequenceCompareTo(b.Indices);
        }
    }
}
