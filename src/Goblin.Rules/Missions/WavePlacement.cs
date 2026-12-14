using Goblin.Contracts;

namespace Goblin.Rules.Missions;

/// <summary>First complete candidate-index vector using polynomial feasibility checks, never permutation search.</summary>
internal static class WavePlacement
{
    internal static Hex[]? Find(IReadOnlyList<Hex[]> candidates, IReadOnlySet<Hex> occupied)
    {
        var blocked = new HashSet<Hex>(occupied);
        if (!CanComplete(0)) return null;
        var chosen = new Hex[candidates.Count];
        for (var index = 0; index < candidates.Count; index++)
        {
            var found = false;
            // Fix the earliest prefix that still admits a complete matching. The feasibility matching's own
            // assignment/order is irrelevant; only these declared candidate indices determine the result.
            foreach (var hex in candidates[index])
            {
                if (!blocked.Add(hex)) continue;
                if (CanComplete(index + 1)) { chosen[index] = hex; found = true; break; }
                blocked.Remove(hex);
            }
            if (!found) throw new InvalidOperationException("A feasible prefix lost its completion.");
        }
        return chosen;

        bool CanComplete(int first)
        {
            var cellOwner = new Dictionary<Hex, int>();
            var unitCell = new Dictionary<int, Hex>();
            for (var unit = first; unit < candidates.Count; unit++)
            {
                // Breadth-first augmenting paths avoid both recursive depth and exponential backtracking.
                var pending = new Queue<int>(); pending.Enqueue(unit);
                var seenUnits = new HashSet<int> { unit };
                var predecessor = new Dictionary<Hex, int>();
                Hex? free = null;
                while (pending.TryDequeue(out var current) && free is null)
                {
                    foreach (var hex in candidates[current])
                    {
                        if (blocked.Contains(hex) || !predecessor.TryAdd(hex, current)) continue;
                        if (!cellOwner.TryGetValue(hex, out var owner)) { free = hex; break; }
                        if (seenUnits.Add(owner)) pending.Enqueue(owner);
                    }
                }
                if (free is null) return false;
                var cell = free;
                while (true)
                {
                    var owner = predecessor[cell];
                    var previous = unitCell.GetValueOrDefault(owner);
                    cellOwner[cell] = owner; unitCell[owner] = cell;
                    if (previous is null) break;
                    cell = previous;
                }
            }
            return true;
        }
    }
}
