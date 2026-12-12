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
        ArgumentNullException.ThrowIfNull(cells); ArgumentNullException.ThrowIfNull(start); ArgumentNullException.ThrowIfNull(target);
        var map = new Dictionary<Hex, PathCell>();
        foreach (var cell in cells)
        {
            ArgumentNullException.ThrowIfNull(cell); ArgumentNullException.ThrowIfNull(cell.Hex);
            if (cell.EntryCost == 0) throw new ArgumentException("C1-PATH requires positive entry costs.", nameof(cells));
            if (!map.TryAdd(cell.Hex, cell)) throw new ArgumentException("Duplicate traversal cell.", nameof(cells));
        }
        if (!map.ContainsKey(start) || !map.ContainsKey(target)) return null;
        // The start's own occupancy/stop does not prevent leaving or a zero-step proposal.
        var initial = new Node(start, 0, [], []);
        var best = new Dictionary<Hex, Node> { [start] = initial };
        var frontier = new PriorityQueue<Node, Node>(NodeOrder.Instance);
        frontier.Enqueue(initial, initial);
        while (frontier.TryDequeue(out var current, out _))
        {
            if (!ReferenceEquals(current, best[current.Hex])) continue;
            if (current.Hex == target) return new PathSuggestion(new Seq<Hex>(current.Path), current.Cost);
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
        return null;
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
