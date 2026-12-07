using Gamer.Games.TicTacToe;
using Xunit;

namespace Gamer.Games.TicTacToe.Tests;

/// <summary>AC-10, AC-11: draw announcement and finished-game immutability.</summary>
public class DrawAndFinishedTests
{
    private const string DrawSequence = "A1,B1,C1,B2,A2,C2,B3,A3,C3";

    [Fact(DisplayName = "AC-10: a full board without a line announces a draw after move nine")]
    public void FullBoardWithoutALineIsADraw()
    {
        var game = new TicTacToeGame();
        game.NewGame();
        var moves = DrawSequence.Split(',');

        for (var i = 0; i < moves.Length - 1; i++)
        {
            Assert.True(game.Play(i % 2 == 0 ? Mark.X : Mark.O, moves[i]).Accepted);
        }

        Assert.Equal(Mark.X, game.ActiveMark);
        var last = game.Play(Mark.X, moves[^1]);
        Assert.True(last.Accepted);
        Assert.True(game.IsFinished);
        Assert.Equal(ResultKind.Draw, last.Result.Kind);
        Assert.Equal("Draw", game.ResultText);
        Assert.Equal(Mark.None, game.ActiveMark);
    }

    [Fact(DisplayName = "AC-11: attempts after the end are rejected and the finished board is preserved")]
    public void FinishedGameRejectsFurtherMoves()
    {
        // Game one: X wins the top row on move five.
        var game = new TicTacToeGame();
        var last = Sequences.PlayFromNewGame(game, "A1", "A2", "B1", "B2", "C1");
        Assert.True(last.Accepted);
        Assert.True(game.IsFinished);
        Assert.Equal(Mark.X, last.Result.Winner);

        Assert.False(game.Play(Mark.X, "C3").Accepted);
        Assert.False(game.Play(Mark.O, "A1").Accepted);
        Assert.Equal(RejectionReason.NoActiveGame, game.Play(Mark.X, "C3").Reason);
        Assert.Equal(Mark.X, game.At(Parse("A1")));
        Assert.Equal(Mark.None, game.At(Parse("C3")));
        Assert.Equal("X wins", game.ResultText);

        // Game two: the AC-10 draw stays a draw.
        var drawGame = new TicTacToeGame();
        Sequences.PlayFromNewGame(drawGame, DrawSequence.Split(','));
        Assert.True(drawGame.IsFinished);
        Assert.False(drawGame.Play(Mark.X, "A1").Accepted);
        Assert.Equal("Draw", drawGame.ResultText);
    }

    [Fact(DisplayName = "AC-12: an active game cannot be overwritten; completed games can be replaced by a fresh board")]
    public void NewGameRules()
    {
        var game = new TicTacToeGame();
        game.NewGame();
        Assert.True(game.Play(Mark.X, "A1").Accepted);

        // Active game preserved with O to move.
        Assert.Throws<InvalidOperationException>(() => game.NewGame());
        Assert.Equal(Mark.O, game.ActiveMark);
        Assert.Equal(Mark.X, game.At(Parse("A1")));

        // After a completed game, a fresh board with X active and no prior result.
        // Complete the top row for X: O stays off B1 and C1.
        game.Play(Mark.O, "A2");
        game.Play(Mark.X, "B1");
        game.Play(Mark.O, "A3");
        Assert.True(game.Play(Mark.X, "C1").Accepted);
        Assert.True(game.IsFinished);
        game.NewGame();
        Assert.Equal(Mark.X, game.ActiveMark);
        Assert.Null(game.ResultText);
        Assert.Equal(Mark.None, game.At(Parse("A1")));

        // After a draw, the same replacement works.
        Sequences.PlayFromNewGame(game, DrawSequence.Split(','));
        Assert.True(game.IsFinished);
        game.NewGame();
        Assert.Equal(Mark.X, game.ActiveMark);
        Assert.Null(game.ResultText);
    }

    private static CellCoordinate Parse(string text)
    {
        Assert.True(CellCoordinate.TryParse(text, out var coordinate));
        return coordinate;
    }
}
