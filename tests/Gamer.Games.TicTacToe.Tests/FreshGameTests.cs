using Gamer.Games.TicTacToe;
using Xunit;

namespace Gamer.Games.TicTacToe.Tests;

/// <summary>AC-01, AC-04 and coordinate parsing.</summary>
public class FreshGameTests
{
    [Fact(DisplayName = "AC-01: before starting, an attempt is rejected; starting yields nine empty cells, X active, no result")]
    public void BeforeStartingAttemptsAreRejectedThenStartInitializes()
    {
        var game = new TicTacToeGame();

        var attempt = game.Play(Mark.X, "A1");

        Assert.False(attempt.Accepted);
        Assert.Equal(RejectionReason.NoActiveGame, attempt.Reason);
        Assert.False(game.IsFinished);
        Assert.Null(game.ResultText);

        game.NewGame();

        Assert.Equal(Mark.X, game.ActiveMark);
        Assert.Null(game.ResultText);
        for (var column = 0; column < CellCoordinate.Size; column++)
        {
            for (var row = 0; row < CellCoordinate.Size; row++)
            {
                Assert.Equal(Mark.None, game.At(new CellCoordinate(column, row)));
            }
        }
    }

    [Theory(DisplayName = "AC-04: coordinates outside the board are rejected and X can still make the first move")]
    [InlineData("D1")]
    [InlineData("A0")]
    [InlineData("A4")]
    [InlineData("D4")]
    [InlineData("1A")]
    [InlineData("")]
    [InlineData("A")]
    [InlineData("A12")]
    public void InvalidCoordinatesAreRejected(string coordinate)
    {
        var game = new TicTacToeGame();
        game.NewGame();

        var attempt = game.Play(Mark.X, coordinate);

        Assert.False(attempt.Accepted);
        Assert.Equal(RejectionReason.InvalidCoordinate, attempt.Reason);
        Assert.Equal(Mark.X, game.ActiveMark);

        Assert.True(game.Play(Mark.X, "A1").Accepted);
    }

    [Theory(DisplayName = "Canonical coordinates parse case-insensitively and round-trip")]
    [InlineData("A1", 0, 0)]
    [InlineData("C3", 2, 2)]
    [InlineData("a1", 0, 0)]
    [InlineData("B2", 1, 1)]
    public void CoordinateParsing(string text, int column, int row)
    {
        Assert.True(CellCoordinate.TryParse(text, out var coordinate));
        Assert.Equal(column, coordinate.Column);
        Assert.Equal(row, coordinate.Row);
        Assert.Equal($"{(char)('A' + column)}{row + 1}", coordinate.ToText());
    }
}
