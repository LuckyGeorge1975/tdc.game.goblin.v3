using Goblin.Contracts;

namespace Goblin.Rules.Geometry;

/// <summary>Exact closed-polygon supercover on a finite caller-supplied map; no ray-sized board generation.</summary>
internal static class Supercover
{
    internal static bool TouchesIntermediate(Hex start, Hex end, Hex hex)
    {
        ArgumentNullException.ThrowIfNull(start); ArgumentNullException.ThrowIfNull(end); ArgumentNullException.ThrowIfNull(hex);
        if (start == end || hex == start || hex == end) return false;
        var ax = 2L * start.Q + start.R; var ay = 3L * start.R;
        var hx = 2L * hex.Q + hex.R; var hy = 3L * hex.R;
        var dx = 2L * end.Q + end.R - ax; var dy = 3L * end.R - ay;
        var lower = new Fraction(0, 1); var upper = new Fraction(1, 1);
        ReadOnlySpan<(int X, int Y, int Limit)> planes = [(1, 0, 1), (-1, 0, 1), (1, 1, 2), (-1, -1, 2), (1, -1, 2), (-1, 1, 2)];
        foreach (var (nx, ny, limit) in planes)
        {
            var a = nx * (ax - hx) + ny * (ay - hy);
            var b = nx * dx + ny * dy;
            if (b == 0) { if (a > limit) return false; continue; }
            if (b > 0)
            {
                var bound = new Fraction(limit - a, b);
                if (Compare(bound, upper) < 0) upper = bound;
            }
            else
            {
                var bound = new Fraction(a - limit, -b);
                if (Compare(bound, lower) > 0) lower = bound;
            }
            // Equality is a valid pure corner contact. Both sides of a shared edge count.
            if (Compare(lower, upper) > 0) return false;
        }
        return true;
    }

    internal static Seq<Hex> IntermediateHexes(Hex start, Hex end, IEnumerable<Hex> mapCells)
    {
        ArgumentNullException.ThrowIfNull(mapCells);
        return new Seq<Hex>(mapCells.Where(hex => TouchesIntermediate(start, end, hex))
            .Distinct().OrderBy(hex => hex.R).ThenBy(hex => hex.Q));
    }

    /// <summary>The caller selects the actual blockers and validates map/targets; endpoints alone never block.</summary>
    internal static bool IsClear(Hex start, Hex end, IEnumerable<Hex> blockingCells)
    {
        ArgumentNullException.ThrowIfNull(blockingCells);
        return !blockingCells.Any(hex => TouchesIntermediate(start, end, hex));
    }

    // Components are bounded by widened I32 inputs. Cross products require more than 64 bits.
    private static int Compare(Fraction a, Fraction b) =>
        ((Int128)a.Numerator * b.Denominator).CompareTo((Int128)b.Numerator * a.Denominator);

    private readonly record struct Fraction(long Numerator, long Denominator);
}
