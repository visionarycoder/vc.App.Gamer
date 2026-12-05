using Gamer.Engine;
using Xunit;

namespace Gamer.Engine.Tests;

public class FreshGameTests
{
    [Fact]
    public void AC01_NewGameStartsEmptyWithXFirstAndNoResult()
    {
        var session = new GameSession();
        Assert.Equal(SessionState.NoGame, session.State);

        Assert.True(session.StartNewGame().IsAccepted);
        var game = session.Game!;

        Assert.Equal(SessionState.InProgress, session.State);
        Assert.Equal(Mark.X, game.ActiveMark);
        Assert.Null(game.Result);
        Assert.False(game.IsFinished);
        Assert.Equal(9, game.EmptyCellCount);
        Assert.All(CellCoordinate.AllCells, cell => Assert.Null(game.Cell(cell)));
    }

    [Fact]
    public void AC01_MovesBeforeStartAreRejectedAsNoGame()
    {
        var session = new GameSession();

        var attempt = session.TryMove("A1");

        Assert.Equal(RejectionReason.NoGame, attempt.Reason);
        Assert.Null(session.Game);
    }

    [Fact]
    public void AC12_PlayAgainStartsAFreshEmptyGameWithXFirst()
    {
        var session = new GameSession();
        session.StartNewGame();
        foreach (var move in new[] { "A1", "B1", "C1", "B2", "A2", "B3" })
        {
            Assert.True(session.TryMove(move).IsAccepted);
        }
        Assert.Equal(GameResult.OWon, session.Game!.Result);
        Assert.True(session.Game!.IsFinished);

        var restart = session.StartNewGame();

        Assert.True(restart.IsAccepted);
        Assert.Equal(SessionState.InProgress, session.State);
        Assert.Equal(9, session.Game!.EmptyCellCount);
        Assert.Null(session.Game.Result);
        Assert.Equal(Mark.X, session.Game.ActiveMark);
        Assert.All(CellCoordinate.AllCells, cell => Assert.Null(session.Game.Cell(cell)));
    }

    [Fact]
    public void AC12_InProgressGameCannotBeOverwritten()
    {
        var session = new GameSession();
        session.StartNewGame();
        Assert.True(session.TryMove("A1").IsAccepted);

        var restart = session.StartNewGame();

        Assert.Equal(RejectionReason.GameInProgress, restart.Reason);
        Assert.Equal(Mark.O, session.Game!.ActiveMark);
        Assert.Equal(Mark.X, session.Game.Cell(new CellCoordinate('A', 1)));
        Assert.Null(session.Game.Result);
    }

    [Fact]
    public void AC12_NewGameIsIsolatedFromThePreviousFinishedGame()
    {
        var first = TicTacToeGame.Start();
        foreach (var move in new[] { "A1", "B1", "C1", "B2", "A2", "B3" })
        {
            first.TryMove(move);
        }

        var second = TicTacToeGame.Start();

        Assert.Equal(GameResult.OWon, first.Result);
        Assert.All(CellCoordinate.AllCells, cell => Assert.Null(second.Cell(cell)));
        Assert.Equal(Mark.X, second.ActiveMark);
        Assert.False(second.IsFinished);
    }
}
