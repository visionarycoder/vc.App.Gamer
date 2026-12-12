using vc.Gamer.Engine.BoardGames.Contract.TicTacToe;

namespace vc.Gamer.Engine.BoardGames.Service.TicTacToe.Internal;

internal static class BoardLines
{
    public const int CellCount = 9;

    public static readonly IReadOnlyList<int[]> All =
    [
        [0, 1, 2], [3, 4, 5], [6, 7, 8],
        [0, 3, 6], [1, 4, 7], [2, 5, 8],
        [0, 4, 8], [2, 4, 6],
    ];

    public static TicTacToeCell CellAt(int index) => new((char)('A' + (index % 3)), (index / 3) + 1);

    public static bool TryIndexOf(TicTacToeCell cell, out int index)
    {
        bool inside = cell.Column is >= 'A' and <= 'C' && cell.Row is >= 1 and <= 3;
        index = inside ? ((cell.Row - 1) * 3) + (cell.Column - 'A') : -1;
        return inside;
    }

    public static List<int[]> CompletedBy(IReadOnlyList<TicTacToeMark?> cells, TicTacToeMark mark) =>
        [.. All.Where(line => line.All(index => cells[index] == mark))];
}
