using Gamer.Games.TicTacToe;
using Xunit;

namespace Gamer.Games.TicTacToe.Tests;

/// <summary>AC-02, AC-03, AC-05, AC-06: placement, occupancy, turn order.</summary>
public class PlacementTests
{
    [Fact(DisplayName = "AC-02: A1 then B2 places X at A1 and O at B2; turn passes to O then X")]
    public void PlayA1B2()
    {
        var game = new TicTacToeGame();
        game.NewGame();

        var first = game.Play(Mark.X, "A1");
        Assert.True(first.Accepted);
        Assert.Equal(Mark.O, first.ActiveMark);
        Assert.Equal(Mark.X, game.At(Parse("A1")));

        var second = game.Play(Mark.O, "B2");
        Assert.True(second.Accepted);
        Assert.Equal(Mark.X, second.ActiveMark);
        Assert.Equal(Mark.O, game.At(Parse("B2")));
        Assert.Equal(Mark.None, game.At(Parse("A2")));
    }

    [Fact(DisplayName = "AC-03: an occupied cell is reported and O retains the turn")]
    public void OccupiedCellKeepsTurn()
    {
        var game = new TicTacToeGame();
        game.NewGame();
        Assert.True(game.Play(Mark.X, "A1").Accepted);
        Assert.Equal(Mark.O, game.ActiveMark);

        var attempt = game.Play(Mark.O, "A1");

        Assert.False(attempt.Accepted);
        Assert.Equal(RejectionReason.OccupiedCell, attempt.Reason);
        Assert.Equal(Mark.O, game.ActiveMark);
        Assert.True(game.Play(Mark.O, "B2").Accepted);
    }

    [Fact(DisplayName = "AC-05: an explicitly attributed wrong-mark move is rejected and the board is preserved")]
    public void WrongMarkIsRejected()
    {
        var game = new TicTacToeGame();
        game.NewGame();
        Assert.True(game.Play(Mark.X, "A1").Accepted);

        var attempt = game.Play(Mark.X, "B1");

        Assert.False(attempt.Accepted);
        Assert.Equal(RejectionReason.WrongMark, attempt.Reason);
        Assert.Equal(Mark.O, game.ActiveMark);
        Assert.Equal(Mark.None, game.At(Parse("B1")));
    }

    [Fact(DisplayName = "AC-06: two marks in a column do not win and X remains able to play")]
    public void TwoInAColumnDoesNotWin()
    {
        var game = new TicTacToeGame();
        Sequences.PlayFromNewGame(game, "A1", "B1", "A2", "B2");

        Assert.False(game.IsFinished);
        Assert.Equal(Mark.X, game.ActiveMark);
        Assert.Equal(Mark.X, game.At(Parse("A1")));
        Assert.Equal(Mark.X, game.At(Parse("A2")));
        Assert.Equal(Mark.None, game.At(Parse("A3")));
    }

    [Fact(DisplayName = "TTT-BR-006: a rejected attempt preserves board, turn and result")]
    public void RejectionPreservesState()
    {
        var game = new TicTacToeGame();
        game.NewGame();
        game.Play(Mark.X, "A1");

        var before = Snapshot(game);
        game.Play(Mark.X, "B1"); // wrong mark
        game.Play(Mark.O, "ZZ"); // invalid coordinate
        game.Play(Mark.O, "A1"); // occupied
        var after = Snapshot(game);

        Assert.Equal(before, after);
        Assert.Equal(Mark.O, game.ActiveMark);
    }

    private static string Snapshot(TicTacToeGame game)
    {
        var cells = new string[9];
        for (var column = 0; column < CellCoordinate.Size; column++)
        {
            for (var row = 0; row < CellCoordinate.Size; row++)
            {
                cells[column * 3 + row] = game.At(new CellCoordinate(column, row)).ToString();
            }
        }

        return string.Join(",", cells) + "|" + game.ActiveMark + "|" + (game.ResultText ?? "-");
    }

    private static CellCoordinate Parse(string text)
    {
        Assert.True(CellCoordinate.TryParse(text, out var coordinate));
        return coordinate;
    }
}
