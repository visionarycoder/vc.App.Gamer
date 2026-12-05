namespace Gamer.Engine;

/// <summary>
/// The eight winning lines: three rows, three columns and the two main
/// diagonals, each as a triple of cells.
/// </summary>
public static class WinningLines
{
    /// <summary>All eight lines that can carry a win.</summary>
    public static readonly IReadOnlyList<CellCoordinate[]> All =
    [
        [new CellCoordinate('A', 1), new CellCoordinate('B', 1), new CellCoordinate('C', 1)],
        [new CellCoordinate('A', 2), new CellCoordinate('B', 2), new CellCoordinate('C', 2)],
        [new CellCoordinate('A', 3), new CellCoordinate('B', 3), new CellCoordinate('C', 3)],
        [new CellCoordinate('A', 1), new CellCoordinate('A', 2), new CellCoordinate('A', 3)],
        [new CellCoordinate('B', 1), new CellCoordinate('B', 2), new CellCoordinate('B', 3)],
        [new CellCoordinate('C', 1), new CellCoordinate('C', 2), new CellCoordinate('C', 3)],
        [new CellCoordinate('A', 1), new CellCoordinate('B', 2), new CellCoordinate('C', 3)],
        [new CellCoordinate('C', 1), new CellCoordinate('B', 2), new CellCoordinate('A', 3)],
    ];
}
