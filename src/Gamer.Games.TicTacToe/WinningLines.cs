namespace Gamer.Games.TicTacToe;

/// <summary>
/// The eight winning lines: three complete rows, three complete columns and two main diagonals.
/// Coordinates are supplied in reading order (left to right for rows, top to bottom for columns and diagonals).
/// </summary>
public static class WinningLines
{
    private static readonly CellCoordinate[][] Lines =
    [
        // Rows 1..3, left to right.
        [new CellCoordinate(0, 0), new CellCoordinate(1, 0), new CellCoordinate(2, 0)],
        [new CellCoordinate(0, 1), new CellCoordinate(1, 1), new CellCoordinate(2, 1)],
        [new CellCoordinate(0, 2), new CellCoordinate(1, 2), new CellCoordinate(2, 2)],
        // Columns A..C, top to bottom.
        [new CellCoordinate(0, 0), new CellCoordinate(0, 1), new CellCoordinate(0, 2)],
        [new CellCoordinate(1, 0), new CellCoordinate(1, 1), new CellCoordinate(1, 2)],
        [new CellCoordinate(2, 0), new CellCoordinate(2, 1), new CellCoordinate(2, 2)],
        // Diagonals A1 B2 C3 and C1 B2 A3.
        [new CellCoordinate(0, 0), new CellCoordinate(1, 1), new CellCoordinate(2, 2)],
        [new CellCoordinate(2, 0), new CellCoordinate(1, 1), new CellCoordinate(0, 2)],
    ];

    /// <summary>All eight lines, in the order rows, columns, diagonals.</summary>
    public static IReadOnlyList<IReadOnlyList<CellCoordinate>> All => Lines;

    /// <summary>
    /// Returns every line whose three cells all bear the given mark.
    /// A win yields one or more lines; multiple lines on one move yield one win (TTT-BR-003).
    /// </summary>
    /// <param name="mark">The mark whose completed lines are found.</param>
    /// <param name="board">The board reader.</param>
    /// <returns>The completed lines, in canonical order.</returns>
    public static IReadOnlyList<WinningLine> LinesCompletedBy(Mark mark, IBoardReader board)
    {
        ArgumentNullException.ThrowIfNull(board);
        var completed = new List<WinningLine>();
        foreach (var line in Lines)
        {
            if (board.At(line[0]) == mark && board.At(line[1]) == mark && board.At(line[2]) == mark)
            {
                completed.Add(new WinningLine(mark, line));
            }
        }

        return completed;
    }
}

/// <summary>Reads marks from a board by coordinate.</summary>
public interface IBoardReader
{
    /// <summary>The mark at one cell: None when the cell is empty.</summary>
    /// <param name="coordinate">The cell to read.</param>
    /// <returns>The mark bearing the cell.</returns>
    Mark At(CellCoordinate coordinate);
}
