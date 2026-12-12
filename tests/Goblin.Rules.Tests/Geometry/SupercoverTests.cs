using System.Numerics;
using Goblin.Contracts;
using Goblin.Rules.Geometry;
using Xunit;

namespace Goblin.Rules.Tests.Geometry;

public sealed class SupercoverTests
{
    public static TheoryData<Hex, Hex, Hex[]> ApprovedVectors => new()
    {
        { new(0, 0), new(3, 0), [new(1, 0), new(2, 0)] },
        { new(0, 0), new(1, 1), [new(1, 0), new(0, 1)] },
        { new(0, 0), new(2, 2), [new(1, 0), new(0, 1), new(1, 1), new(2, 1), new(1, 2)] },
        { new(0, -3), new(1, 1), [new(0, -2), new(1, -2), new(0, -1), new(1, -1), new(0, 0), new(1, 0)] },
        { new(0, 0), new(0, 0), [] }
    };

    [Theory] // CT-61: all baseline vectors, both directions, sorted as a set rather than ray order.
    [MemberData(nameof(ApprovedVectors))]
    public void ApprovedClosedSupercoverVectorsAndTheirReverses(Hex a, Hex b, Hex[] expected)
    {
        var board = Board(-4, 4, -5, 4).ToArray();
        Assert.Equal(expected, Supercover.IntermediateHexes(a, b, board));
        Assert.Equal(expected, Supercover.IntermediateHexes(b, a, board.Reverse().Concat(board)));
        Assert.True(Supercover.IsClear(a, b, [a, b]));
        foreach (var blocker in expected)
        {
            Assert.False(Supercover.IsClear(a, b, [blocker]));
            Assert.False(Supercover.IsClear(b, a, [blocker]));
        }
        Assert.True(Supercover.IsClear(a, b, [new Hex(4, -5)]));
    }

    [Fact] // CT-62: independent polygon-edge intersection, NOT the production half-plane clipper.
    public void SmallBoardAllSegmentsAgreeWithIndependentExactPolygonReference()
    {
        var cells = Board(-2, 2, -2, 2).ToArray();
        foreach (var a in cells)
        foreach (var b in cells)
        foreach (var h in cells)
            Assert.Equal(PolygonReference(a, b, h), Supercover.TouchesIntermediate(a, b, h));
    }

    [Theory]
    [MemberData(nameof(ApprovedVectors))]
    public void SharedValidI32TranslationsPreserveTheExactSet(Hex a, Hex b, Hex[] expected)
    {
        foreach (var shift in new[] { new Hex(int.MinValue + 16, int.MinValue + 16), new Hex(int.MaxValue - 16, int.MaxValue - 16) })
        {
            Hex Move(Hex hex) => new(checked(hex.Q + shift.Q), checked(hex.R + shift.R));
            var map = Board(-4, 4, -5, 4).Select(Move).ToArray();
            Assert.Equal(expected.Select(Move), Supercover.IntermediateHexes(Move(a), Move(b), map));
            Assert.Equal(expected.Select(Move), Supercover.IntermediateHexes(Move(b), Move(a), map));
        }
    }

    [Fact]
    public void WideI32EndpointsUseExactProductsAndOnlyTheProvidedCandidateCells()
    {
        Hex[] endpoints = [new(int.MinValue, int.MinValue), new(int.MaxValue, int.MaxValue),
            new(int.MinValue, int.MaxValue), new(int.MaxValue, int.MinValue), new(0, int.MaxValue), new(int.MinValue, 0)];
        var candidates = Board(-2, 2, -2, 2).Concat(endpoints).ToArray();
        foreach (var a in endpoints)
        foreach (var b in endpoints)
        {
            var expected = candidates.Where(h => PolygonReference(a, b, h)).Distinct().OrderBy(h => h.R).ThenBy(h => h.Q);
            Assert.Equal(expected, Supercover.IntermediateHexes(a, b, candidates));
            Assert.Equal(Supercover.IntermediateHexes(a, b, candidates), Supercover.IntermediateHexes(b, a, candidates));
        }
    }

    private static IEnumerable<Hex> Board(int minQ, int maxQ, int minR, int maxR)
    {
        for (var r = minR; r <= maxR; r++)
        for (var q = minQ; q <= maxQ; q++) yield return new Hex(q, r);
    }

    private readonly record struct Point(BigInteger X, BigInteger Y);
    private static Point Center(Hex hex) => new(2 * (BigInteger)hex.Q + hex.R, 3 * (BigInteger)hex.R);
    private static BigInteger Cross(Point a, Point b, Point c) => (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);
    private static bool OnSegment(Point a, Point b, Point p) => Cross(a, b, p) == 0 &&
        p.X >= BigInteger.Min(a.X, b.X) && p.X <= BigInteger.Max(a.X, b.X) &&
        p.Y >= BigInteger.Min(a.Y, b.Y) && p.Y <= BigInteger.Max(a.Y, b.Y);
    private static bool EdgesIntersect(Point a, Point b, Point c, Point d)
    {
        var abC = Cross(a, b, c).Sign; var abD = Cross(a, b, d).Sign;
        var cdA = Cross(c, d, a).Sign; var cdB = Cross(c, d, b).Sign;
        if (abC == 0 && OnSegment(a, b, c) || abD == 0 && OnSegment(a, b, d) ||
            cdA == 0 && OnSegment(c, d, a) || cdB == 0 && OnSegment(c, d, b)) return true;
        return abC * abD < 0 && cdA * cdB < 0;
    }

    private static bool PolygonReference(Hex a, Hex b, Hex hex)
    {
        if (a == b || hex == a || hex == b) return false;
        var center = Center(hex);
        Point[] offsets = [new(1, 1), new(0, 2), new(-1, 1), new(-1, -1), new(0, -2), new(1, -1)];
        var vertices = offsets.Select(p => new Point(p.X + center.X, p.Y + center.Y)).ToArray();
        var start = Center(a); var end = Center(b);
        bool Inside(Point p)
        {
            var signs = Enumerable.Range(0, 6).Select(i => Cross(vertices[i], vertices[(i + 1) % 6], p).Sign).ToArray();
            return signs.All(s => s >= 0) || signs.All(s => s <= 0);
        }
        return Inside(start) || Inside(end) || Enumerable.Range(0, 6).Any(i => EdgesIntersect(start, end, vertices[i], vertices[(i + 1) % 6]));
    }
}
