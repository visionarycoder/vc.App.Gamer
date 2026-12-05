using Gamer.Engine;
using Xunit;

namespace Gamer.Engine.Tests;

public class CoordinateTests
{
    [Theory]
    [InlineData("A1")]
    [InlineData("B2")]
    [InlineData("C3")]
    [InlineData("a1")]
    [InlineData("b2")]
    [InlineData("c3")]
    public void ParsesEveryCellCaseInsensitive(string text)
    {
        Assert.True(CellCoordinate.TryParse(text, out var coordinate));
        Assert.Equal(text.ToUpperInvariant(), coordinate.ToString());
    }

    [Theory]
    [InlineData("D1")]   // AC-04: beyond column C
    [InlineData("A0")]   // AC-04: beyond row 3 (below)
    [InlineData("B7")]   // AC-04: beyond row 3
    [InlineData("A4")]
    [InlineData("1A")]
    [InlineData("11")]
    [InlineData("AA")]
    [InlineData("A11")]
    [InlineData("AB1")]
    [InlineData("")]
    public void RejectsInvalidCoordinates(string text)
    {
        Assert.False(CellCoordinate.TryParse(text, out _));
    }

    [Fact]
    public void RejectsNullCoordinate()
    {
        Assert.False(CellCoordinate.TryParse(null, out _));
    }

    [Fact]
    public void AllNineCellsAreDistinct()
    {
        Assert.Equal(9, CellCoordinate.AllCells.Distinct().Count());
    }

    [Fact]
    public void BoardNamesAreUnique()
    {
        Assert.Equal(9, CellCoordinate.AllCells.Select(c => c.ToString()).Distinct().Count());
    }
}
