using Gamer.Games.TicTacToe;
using Xunit;

namespace Gamer.Games.TicTacToe.Tests;

/// <summary>AC-07, AC-08, AC-09: wins, precedence over draw, multiple lines yield one win.</summary>
public class WinTests
{
    [Theory(DisplayName = "AC-07: each listed line wins on move five when X takes its cells in order")]
    [InlineData(0)] // row 1: A1 B1 C1
    [InlineData(1)] // row 2: A2 B2 C2
    [InlineData(2)] // row 3: A3 B3 C3
    [InlineData(3)] // column A: A1 A2 A3
    [InlineData(4)] // column B: B1 B2 B3
    [InlineData(5)] // column C: C1 C2 C3
    [InlineData(6)] // diagonal: A1 B2 C3
    [InlineData(7)] // diagonal: C1 B2 A3
    public void EveryWinningLineWinsOnMoveFive(int lineIndex)
    {
        var game = new TicTacToeGame();
        game.NewGame();
        var line = WinningLines.All[lineIndex];
        var xCells = line.Select(c => c.ToText()).ToArray();
        var oCells = FirstTwoOutside(line);

        // X takes its line cells in order on moves 1, 3, 5; O takes two cells outside the line on moves 2, 4.
        MoveAttempt last = default;
        for (var i = 0; i < 3; i++)
        {
            last = game.Play(Mark.X, xCells[i]);
            Assert.True(last.Accepted, $"X move {i + 1} at {xCells[i]}");
            if (i < 2)
            {
                Assert.True(game.Play(Mark.O, oCells[i]).Accepted, $"O move at {oCells[i]}");
            }
        }

        Assert.True(last.Accepted);
        Assert.True(game.IsFinished);
        Assert.Equal(Mark.X, last.Result.Winner);
        Assert.Equal(ResultKind.Win, last.Result.Kind);
        Assert.Single(last.Result.Lines);
        Assert.Equal(Mark.X, last.Result.Lines[0].Mark);
        Assert.Equal(Mark.None, game.ActiveMark);
    }

    [Fact(DisplayName = "AC-07: A1 A2 B1 B2 C3 C2 gives O a win on move six along A2 B2 C2")]
    public void OWinsMiddleRowOnMoveSix()
    {
        var game = new TicTacToeGame();
        var last = Sequences.PlayFromNewGame(game, "A1", "A2", "B1", "B2", "C3", "C2");

        Assert.True(last.Accepted);
        Assert.True(game.IsFinished);
        Assert.Equal(Mark.O, last.Result.Winner);
        Assert.Single(last.Result.Lines);
        Assert.Equal(new[] { "A2", "B2", "C2" }, last.Result.Lines[0].Cells.Select(c => c.ToText()).ToArray());
        Assert.Equal(Mark.None, game.ActiveMark);
    }

    [Fact(DisplayName = "AC-08: A1 B1 C1 A2 B2 C2 B3 A3 C3 wins on move nine along A1 B2 C3 with no draw")]
    public void XWinsDiagonalOnMoveNine()
    {
        var game = new TicTacToeGame();
        var last = Sequences.PlayFromNewGame(game, "A1", "B1", "C1", "A2", "B2", "C2", "B3", "A3", "C3");

        Assert.True(last.Accepted);
        Assert.True(game.IsFinished);
        Assert.Equal(Mark.X, last.Result.Winner);
        Assert.Equal(ResultKind.Win, last.Result.Kind);
        Assert.Single(last.Result.Lines);
        Assert.Equal(new[] { "A1", "B2", "C3" }, last.Result.Lines[0].Cells.Select(c => c.ToText()).ToArray());
    }

    [Fact(DisplayName = "AC-09: X completing both diagonals on move nine shows both lines and a single X win")]
    public void BothDiagonalsYieldOneWin()
    {
        var game = new TicTacToeGame();
        var last = Sequences.PlayFromNewGame(game, "A1", "B1", "C1", "A2", "A3", "C2", "C3", "B3", "B2");

        Assert.True(last.Accepted);
        Assert.True(game.IsFinished);
        Assert.Equal(Mark.X, last.Result.Winner);
        Assert.Equal(2, last.Result.Lines.Count);
        Assert.All(last.Result.Lines, line => Assert.Equal(Mark.X, line.Mark));
        var texts = last.Result.Lines.Select(l => string.Join(" ", l.Cells.Select(c => c.ToText()))).OrderBy(t => t, StringComparer.Ordinal).ToArray();
        Assert.Equal(new[] { "A1 B2 C3", "C1 B2 A3" }, texts);
    }

    private static string[] FirstTwoOutside(IReadOnlyList<CellCoordinate> line)
    {
        var chosen = new List<string>();
        for (var column = 0; column < CellCoordinate.Size && chosen.Count < 2; column++)
        {
            for (var row = 0; row < CellCoordinate.Size && chosen.Count < 2; row++)
            {
                var coordinate = new CellCoordinate(column, row);
                if (!line.Contains(coordinate))
                {
                    chosen.Add(coordinate.ToText());
                }
            }
        }

        return chosen.ToArray();
    }
}
