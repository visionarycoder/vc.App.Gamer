using Gamer.Engine;
using Xunit;

namespace Gamer.Engine.Tests;

public class RuleTests
{
    [Fact]
    public void TTTBR001_BoardHasExactlyNineCells()
    {
        Assert.Equal(9, CellCoordinate.AllCells.Count);
    }

    [Fact]
    public void TTTBR002_WinningLinesAreRowsColumnsAndBothDiagonals()
    {
        Assert.Equal(8, WinningLines.All.Count);
        Assert.All(WinningLines.All, line => Assert.Equal(3, line.Length));
        Assert.All(WinningLines.All, line => Assert.Equal(3, line.Distinct().Count()));
        Assert.Equal(8, WinningLines.All.Select(line => string.Join("", line)).Distinct().Count());
    }

    [Fact]
    public void TTTBR005_FinishedGameHasExactlyOneResult()
    {
        var session = new GameSession();
        session.StartNewGame();
        foreach (var move in new[] { "A1", "B1", "C1", "B2", "A2", "B3" })
        {
            session.TryMove(move);
        }

        var game = session.Game!;
        Assert.NotNull(game.Result);
        Assert.True(game.IsFinished);
    }

    [Fact]
    public void TTTBR006_RejectedMoveChangesNothing()
    {
        var session = new GameSession();
        session.StartNewGame();
        var game = session.Game!;
        session.TryMove("A1");

        var before = Snapshot(game);
        var attempt = session.TryMove("D1", Mark.X);

        Assert.False(attempt.IsAccepted);
        Assert.Equal(before, Snapshot(game));
    }

    [Fact]
    public void TTTBR008_OnlyEmptyCellMayBeOccupied()
    {
        var session = new GameSession();
        session.StartNewGame();
        var game = session.Game!;
        Assert.True(session.TryMove("A1").IsAccepted);
        Assert.True(session.TryMove("B1").IsAccepted);

        var attempt = session.TryMove("A1");

        Assert.Equal(RejectionReason.OccupiedCell, attempt.Reason);
        Assert.Equal(Mark.X, game.Cell(new CellCoordinate('A', 1)));
    }

    [Fact]
    public void ParityInvariant_XCountIsOCountOrOCountPlusOneAfterEveryMove()
    {
        var session = new GameSession();
        session.StartNewGame();
        var game = session.Game!;

        foreach (var move in new[] { "A1", "B1", "C1", "A3", "A2", "B2", "C3", "C2", "B3" })
        {
            Assert.True(session.TryMove(move).IsAccepted);
            int x = CellCoordinate.AllCells.Count(cell => game.Cell(cell) == Mark.X);
            int o = CellCoordinate.AllCells.Count(cell => game.Cell(cell) == Mark.O);
            Assert.True(x == o || x == o + 1);
        }
    }

    private static string Snapshot(TicTacToeGame game)
        => string.Join("|", CellCoordinate.AllCells.Select(cell =>
            $"{cell}={game.Cell(cell)?.ToString() ?? "-"}"))
           + $"|active={game.ActiveMark}|finished={game.IsFinished}|result={game.Result}";
}
