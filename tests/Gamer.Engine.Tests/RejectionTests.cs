using Gamer.Engine;
using Xunit;

namespace Gamer.Engine.Tests;

public class RejectionTests
{
    private static (GameSession Session, TicTacToeGame Game) NewGame(params string[] moves)
    {
        var session = new GameSession();
        session.StartNewGame();
        foreach (var move in moves)
        {
            Assert.True(session.TryMove(move).IsAccepted);
        }

        return (session, session.Game!);
    }

    [Fact]
    public void AC02_MovesAreAcceptedAndTurnsAlternate()
    {
        var (session, game) = NewGame("A1");
        Assert.Equal(Mark.X, game.Cell(new CellCoordinate('A', 1)));
        Assert.Equal(Mark.O, game.ActiveMark);

        Assert.True(session.TryMove("B2").IsAccepted);
        Assert.Equal(Mark.O, game.Cell(new CellCoordinate('B', 2)));
        Assert.Equal(Mark.X, game.ActiveMark);
        Assert.Null(game.Result);
    }

    [Fact]
    public void AC03_RepeatedMoveIsRejectedAndDoesNotConsumeATurn()
    {
        var (session, game) = NewGame("A1");

        var attempt = session.TryMove("A1");

        Assert.Equal(RejectionReason.OccupiedCell, attempt.Reason);
        Assert.Equal(Mark.O, game.ActiveMark);
        Assert.Equal(Mark.X, game.Cell(new CellCoordinate('A', 1)));

        Assert.True(session.TryMove("B2").IsAccepted);
        Assert.Equal(Mark.O, game.Cell(new CellCoordinate('B', 2)));
    }

    [Theory]
    [InlineData("D1")]
    [InlineData("A0")]
    [InlineData("B7")]
    [InlineData("A9")]
    public void AC04_InvalidCoordinatesAreRejectedWithoutChangingTheGame(string text)
    {
        var session = new GameSession();
        session.StartNewGame();

        var attempt = session.TryMove(text);

        Assert.Equal(RejectionReason.InvalidCoordinate, attempt.Reason);
        Assert.Equal(Mark.X, session.Game!.ActiveMark);
        Assert.All(CellCoordinate.AllCells, cell => Assert.Null(session.Game.Cell(cell)));
    }

    [Fact]
    public void AC05_AttemptAttributedToInactiveMarkIsRejected()
    {
        var (session, game) = NewGame("A1");

        var attempt = session.TryMove("B1", Mark.X);

        Assert.Equal(RejectionReason.WrongMark, attempt.Reason);
        Assert.Equal(Mark.O, game.ActiveMark);
        Assert.Null(game.Cell(new CellCoordinate('B', 1)));
    }

    [Fact]
    public void AC05_AttemptAttributedToActiveMarkIsAccepted()
    {
        var (session, game) = NewGame("A1");

        var attempt = session.TryMove("B1", Mark.O);

        Assert.True(attempt.IsAccepted);
        Assert.Equal(Mark.O, game.Cell(new CellCoordinate('B', 1)));
    }

    [Fact]
    public void AC06_PartialBoardsWithoutALineKeepTheGameOpen()
    {
        var (session, game) = NewGame("A1", "B1", "A2", "B2");

        Assert.Null(game.Result);
        Assert.Equal(Mark.X, game.ActiveMark);
        Assert.Equal(5, game.EmptyCellCount);

        Assert.True(session.TryMove("C1").IsAccepted);
    }

    [Fact]
    public void AC11_MovesAfterAWinAreRejectedWithTheWinStillShown()
    {
        var (session, game) = NewGame("A1", "A2", "B1", "B2", "C1");

        Assert.Equal(GameResult.XWon, game.Result);
        Assert.True(game.IsFinished);
        Assert.Equal(new[] { "A1", "B1", "C1" },
            game.WinningLines.SelectMany(line => line).Select(cell => cell.ToString()).ToArray());

        var attempt = session.TryMove("C3");

        Assert.Equal(RejectionReason.GameFinished, attempt.Reason);
        Assert.Null(game.Cell(new CellCoordinate('C', 3)));
        Assert.Equal(GameResult.XWon, game.Result);
    }

    [Fact]
    public void AC11_MovesAfterADrawAreRejectedWithTheDrawStillShown()
    {
        var (session, game) = NewGame("A1", "B1", "C1", "B2", "A2", "C2", "B3", "A3", "C3");

        Assert.Equal(GameResult.Draw, game.Result);

        var attempt = session.TryMove("A1");

        Assert.Equal(RejectionReason.GameFinished, attempt.Reason);
        Assert.Equal(GameResult.Draw, game.Result);
    }

    [Fact]
    public void DecisionOrderChecksWrongMarkBeforeCoordinateAndOccupancy()
    {
        var (session, _) = NewGame("A1"); // O active, A1 occupied by X

        Assert.Equal(RejectionReason.WrongMark, session.TryMove("D1", Mark.X).Reason);
        Assert.Equal(RejectionReason.InvalidCoordinate, session.TryMove("D1").Reason);
        Assert.Equal(RejectionReason.OccupiedCell, session.TryMove("A1").Reason);
        Assert.Equal(RejectionReason.OccupiedCell, session.TryMove("A1", Mark.O).Reason);
    }

    [Fact]
    public void DecisionOrderChecksFinishedGameBeforeAnythingElse()
    {
        var (session, _) = NewGame("A1", "B1", "C1", "B2", "A2", "B3"); // O wins on move 6

        Assert.Equal(RejectionReason.GameFinished, session.TryMove("A1").Reason);
        Assert.Equal(RejectionReason.GameFinished, session.TryMove("D1", Mark.X).Reason);
        Assert.Equal(RejectionReason.GameFinished, session.TryMove("A3", Mark.X).Reason);
    }
}
