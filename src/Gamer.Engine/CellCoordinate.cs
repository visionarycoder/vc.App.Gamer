using System.Diagnostics.CodeAnalysis;

namespace Gamer.Engine;

/// <summary>
/// One cell of the board. Columns A, B and C run left to right; rows 1, 2 and 3
/// run top to bottom. A1 is the upper left cell. Coordinates identify positions
/// independently of any client.
/// </summary>
/// <param name="Column">The column letter: A, B or C.</param>
/// <param name="Row">The row number: 1, 2 or 3.</param>
public sealed record CellCoordinate(char Column, int Row)
{
    private static readonly CellCoordinate[] All =
    [
        new('A', 1), new('B', 1), new('C', 1),
        new('A', 2), new('B', 2), new('C', 2),
        new('A', 3), new('B', 3), new('C', 3),
    ];

    /// <summary>The nine cells of the board in reading order, A1 through C3.</summary>
    public static IReadOnlyList<CellCoordinate> AllCells => All;

    /// <summary>
    /// Parses a coordinate such as <c>"A1"</c>. Matching is case-insensitive;
    /// anything else — D1, A0, B7, A4, empty, longer or shorter text — is invalid.
    /// </summary>
    public static bool TryParse(string? text, [NotNullWhen(true)] out CellCoordinate? coordinate)
    {
        if (text is not null
            && text.Length == 2)
        {
            char column = char.ToUpperInvariant(text[0]);
            if (column is 'A' or 'B' or 'C'
                && text[1] is '1' or '2' or '3')
            {
                coordinate = new CellCoordinate(column, text[1] - '0');
                return true;
            }
        }

        coordinate = null;
        return false;
    }

    /// <summary>The canonical name of this cell, for example <c>"B2"</c>.</summary>
    public override string ToString() => $"{Column}{Row}";
}
