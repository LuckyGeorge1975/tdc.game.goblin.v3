using Goblin.Contracts;
using Goblin.Rules.Geometry;
using Xunit;

namespace Goblin.Rules.Tests.Geometry;

public sealed class HexCoordinatesTests
{
    [Theory] // CT-60: floor, including negative odd rows.
    [InlineData(0, -1, 1, -1)]
    [InlineData(0, 1, 0, 1)]
    [InlineData(0, 2, -1, 2)]
    [InlineData(0, -3, 2, -3)]
    [InlineData(int.MaxValue, 0, int.MaxValue, 0)]
    [InlineData(int.MinValue, 0, int.MinValue, 0)]
    [InlineData(0, int.MinValue, 1073741824, int.MinValue)]
    [InlineData(0, int.MaxValue, -1073741823, int.MaxValue)]
    public void ExplicitOddRRoundTrips(int column, int row, int q, int r)
    {
        Assert.True(HexCoordinates.TryFromOddR(column, row, out var hex));
        Assert.Equal(new Hex(q, r), hex);
        Assert.True(HexCoordinates.TryToOddR(hex!, out var offset));
        Assert.Equal(new OddR(column, row), offset);
    }

    [Theory]
    [InlineData(int.MaxValue, int.MinValue)]
    [InlineData(int.MinValue, int.MaxValue)]
    public void InvalidImportIsRejectedWithoutWrappedCoordinate(int column, int row)
    {
        Assert.False(HexCoordinates.TryFromOddR(column, row, out var hex));
        Assert.Null(hex);
    }

    [Theory]
    [InlineData(int.MaxValue, int.MaxValue)]
    [InlineData(int.MinValue, int.MinValue)]
    public void InvalidExportIsRejected(int q, int r) => Assert.False(HexCoordinates.TryToOddR(new Hex(q, r), out _));

    [Fact]
    public void NeighboursUseTheSixSpecifiedIndicesAndAreSymmetric()
    {
        var origin = new Hex(0, 0);
        Hex[] expected = [new(1, 0), new(0, 1), new(-1, 1), new(-1, 0), new(0, -1), new(1, -1)];
        Assert.Equal(expected, HexCoordinates.Neighbours(origin).Select(n => n.Hex));
        for (var index = 0; index < expected.Length; index++)
        {
            Assert.True(HexCoordinates.TryNeighbour(expected[index], (index + 3) % 6, out var back));
            Assert.Equal(origin, back);
            Assert.Equal(1, HexCoordinates.Distance(origin, expected[index]));
            Assert.Equal(1, HexCoordinates.Distance(expected[index], origin));
        }
    }

    [Fact]
    public void BorderNeighboursFailRatherThanWrapAndDistanceWidensBeforeSubtracting()
    {
        var edge = new Hex(int.MaxValue, 0);
        Assert.False(HexCoordinates.TryNeighbour(edge, 0, out var outside)); Assert.Null(outside);
        Assert.False(HexCoordinates.TryNeighbour(edge, 5, out outside)); Assert.Null(outside);
        Assert.Equal(new[] { 1, 2, 3, 4 }, HexCoordinates.Neighbours(edge).Select(n => n.Index));
        var a = new Hex(int.MinValue, int.MinValue); var b = new Hex(int.MaxValue, int.MaxValue);
        Assert.Equal(8589934590L, HexCoordinates.Distance(a, b));
        Assert.Equal(HexCoordinates.Distance(a, b), HexCoordinates.Distance(b, a));
        Assert.Equal(0, HexCoordinates.Distance(a, a));
        Assert.Throws<ArgumentOutOfRangeException>(() => HexCoordinates.TryNeighbour(edge, -1, out _));
        Assert.Throws<ArgumentOutOfRangeException>(() => HexCoordinates.TryNeighbour(edge, 6, out _));
    }
}
