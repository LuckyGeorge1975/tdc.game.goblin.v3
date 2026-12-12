using Goblin.Contracts;

namespace Goblin.Rules.Geometry;

/// <summary>Exact C1-GEOM operations on the existing I32 axial wire coordinates.</summary>
internal static class HexCoordinates
{
    private static readonly (int Q, int R)[] Directions = [(1, 0), (0, 1), (-1, 1), (-1, 0), (0, -1), (1, -1)];

    internal static long Distance(Hex a, Hex b)
    {
        ArgumentNullException.ThrowIfNull(a); ArgumentNullException.ThrowIfNull(b);
        var dq = (long)b.Q - a.Q;
        var dr = (long)b.R - a.R;
        return Math.Max(Math.Max(Math.Abs(dq), Math.Abs(dr)), Math.Abs(dq + dr));
    }

    internal static bool TryFromOddR(int column, int row, out Hex? hex) =>
        TryHex((long)column - FloorHalf(row), row, out hex);

    internal static bool TryToOddR(Hex hex, out OddR offset)
    {
        ArgumentNullException.ThrowIfNull(hex);
        var column = hex.Q + FloorHalf(hex.R);
        if (column is < int.MinValue or > int.MaxValue) { offset = default; return false; }
        offset = new OddR((int)column, hex.R);
        return true;
    }

    internal static bool TryNeighbour(Hex hex, int index, out Hex? neighbour)
    {
        ArgumentNullException.ThrowIfNull(hex);
        if ((uint)index >= Directions.Length) throw new ArgumentOutOfRangeException(nameof(index));
        var direction = Directions[index];
        return TryHex((long)hex.Q + direction.Q, (long)hex.R + direction.R, out neighbour);
    }

    internal static IEnumerable<(int Index, Hex Hex)> Neighbours(Hex hex)
    {
        for (var index = 0; index < Directions.Length; index++)
            if (TryNeighbour(hex, index, out var neighbour)) yield return (index, neighbour!);
    }

    private static long FloorHalf(int value) => (long)value >> 1;

    private static bool TryHex(long q, long r, out Hex? hex)
    {
        if (q is < int.MinValue or > int.MaxValue || r is < int.MinValue or > int.MaxValue)
        { hex = null; return false; }
        hex = new Hex((int)q, (int)r);
        return true;
    }
}

internal readonly record struct OddR(int Column, int Row);
