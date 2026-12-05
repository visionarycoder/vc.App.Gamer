using Gamer.Engine;
using Xunit;

namespace Gamer.Engine.Tests;

public class WinningTests
{
    [Theory]
    [MemberData(nameof(EightLines))]
    public void AC07_EachOfTheEightLinesWinsForXOnTheFifthMove(CellCoordinate[] line)
    {
        var session = new GameSession();
        session.StartNewGame();
        var game = session.Game!;

        var fillers = CellCoordinate.AllCells
            .Where(cell => !line.Contains(cell))
            .Take(2)
            .ToList();

        Assert.True(session.TryMove(line[0].ToString()).IsAccepted);
        Assert.True(session.TryMove(fillers[0].ToString()).IsAccepted);
        Assert.True(session.TryMove(line[1].ToString()).IsAccepted);
        Assert.True(session.TryMove(fillers[1].ToString()).IsAccepted);
        Assert.Null(game.Result);

        var finalMove = session.TryMove(line[2].ToString());

        Assert.True(finalMove.IsAccepted);
        Assert.Equal(GameResult.XWon, game.Result);
        Assert.True(game.IsFinished);
        Assert.Contains(game.WinningLines, l => l.SequenceEqual(line));
    }

    [Theory]
    [MemberData(nameof(EightLines))]
    public void AC07_EachOfTheEightLinesWinsForOOnTheSixthMove(CellCoordinate[] line)
    {
        var session = new GameSession();
        session.StartNewGame();
        var game = session.Game!;

        var fillers = SafeFillersFor(line);

        Assert.True(session.TryMove(fillers[0].ToString()).IsAccepted);
        Assert.True(session.TryMove(line[0].ToString()).IsAccepted);
        Assert.True(session.TryMove(fillers[1].ToString()).IsAccepted);
        Assert.True(session.TryMove(line[1].ToString()).IsAccepted);
        Assert.True(session.TryMove(fillers[2].ToString()).IsAccepted);
        Assert.Null(game.Result);

        var finalMove = session.TryMove(line[2].ToString());

        Assert.True(finalMove.IsAccepted);
        Assert.Equal(GameResult.OWon, game.Result);
        Assert.True(game.IsFinished);
        Assert.Contains(game.WinningLines, l => l.SequenceEqual(line));
    }

    [Fact]
    public void AC07_OWinsOnMoveSixAlongMiddleRow()
    {
        var session = new GameSession();
        session.StartNewGame();
        var game = session.Game!;

        foreach (var move in new[] { "A1", "A2", "B1", "B2", "C3" })
        {
            Assert.True(session.TryMove(move).IsAccepted);
        }

        Assert.True(session.TryMove("C2").IsAccepted);
        Assert.Equal(GameResult.OWon, game.Result);
        Assert.True(HasLine(game, "A2", "B2", "C2"));
    }

    [Fact]
    public void AC08_XWinsOnMoveNineAlongMainDiagonalNoDraw()
    {
        var session = new GameSession();
        session.StartNewGame();
        var game = session.Game!;

        foreach (var move in new[] { "A1", "B1", "C1", "A2", "B2", "C2", "B3", "A3" })
        {
            Assert.True(session.TryMove(move).IsAccepted);
            Assert.Null(game.Result);
        }
        Assert.Equal(1, game.EmptyCellCount);
        Assert.Equal(Mark.X, game.ActiveMark);

        Assert.True(session.TryMove("C3").IsAccepted);

        Assert.Equal(GameResult.XWon, game.Result);
        Assert.Single(game.WinningLines);
        Assert.True(HasLine(game, "A1", "B2", "C3"));
    }

    [Fact]
    public void AC09_MoveCompletingBothDiagonalsIsOneWinReportingBothLines()
    {
        var session = new GameSession();
        session.StartNewGame();
        var game = session.Game!;

        foreach (var move in new[] { "A1", "B1", "C1", "A2", "A3", "C2", "C3", "B3" })
        {
            Assert.True(session.TryMove(move).IsAccepted);
        }
        Assert.Null(game.Result);

        Assert.True(session.TryMove("B2").IsAccepted);

        Assert.Equal(GameResult.XWon, game.Result);
        Assert.True(game.IsFinished);
        Assert.Equal(2, game.WinningLines.Count);
        Assert.True(HasLine(game, "A1", "B2", "C3"));
        Assert.True(HasLine(game, "A3", "B2", "C1"));
    }

    [Fact]
    public void AC10_FullBoardWithoutALineIsADraw()
    {
        var session = new GameSession();
        session.StartNewGame();
        var game = session.Game!;

        foreach (var move in new[] { "A1", "B1", "C1", "B2", "A2", "C2", "B3", "A3" })
        {
            Assert.True(session.TryMove(move).IsAccepted);
            Assert.Null(game.Result);
        }

        Assert.True(session.TryMove("C3").IsAccepted);

        Assert.Equal(GameResult.Draw, game.Result);
        Assert.True(game.IsFinished);
        Assert.Equal(0, game.EmptyCellCount);
        Assert.Empty(game.WinningLines);
    }

    [Fact]
    public void AC11_XWinsOnMoveFiveAlongTopRow()
    {
        var session = new GameSession();
        session.StartNewGame();
        var game = session.Game!;

        foreach (var move in new[] { "A1", "A2", "B1", "B2" })
        {
            Assert.True(session.TryMove(move).IsAccepted);
        }
        Assert.Null(game.Result);

        Assert.True(session.TryMove("C1").IsAccepted);
        Assert.Equal(GameResult.XWon, game.Result);
    }

    private static bool HasLine(TicTacToeGame game, string a, string b, string c)
    {
        CellCoordinate.TryParse(a, out var ca);
        CellCoordinate.TryParse(b, out var cb);
        CellCoordinate.TryParse(c, out var cc);
        return game.WinningLines.Any(line =>
            line.Contains(ca) && line.Contains(cb) && line.Contains(cc));
    }

    /// <summary>
    /// Three cells off the target line that do not themselves form a winning
    /// line, so X cannot win before O completes the target line.
    /// </summary>
    private static IReadOnlyList<CellCoordinate> SafeFillersFor(CellCoordinate[] line)
    {
        var offLine = CellCoordinate.AllCells.Where(cell => !line.Contains(cell)).ToList();
        var first = offLine.Take(3).ToList();
        if (!FormsLine(first))
        {
            return first;
        }

        var swapped = new List<CellCoordinate> { first[0], first[1], offLine[3] };
        if (FormsLine(swapped))
        {
            throw new InvalidOperationException($"No safe fillers for line {string.Join(",", line)}");
        }

        return swapped;
    }

    private static bool FormsLine(IReadOnlyList<CellCoordinate> cells)
        => WinningLines.All.Any(line => cells.All(cell => line.Contains(cell)));

    public static IEnumerable<object[]> EightLines()
        => WinningLines.All.Select(line => new object[] { line });
}
