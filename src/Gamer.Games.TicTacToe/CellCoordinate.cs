namespace Gamer.Games.TicTacToe;

/// <summary>
/// One board position: a column letter A–C and a row digit 1–3.
/// Columns A, B and C run left to right; rows 1, 2 and 3 run top to bottom; A1 is the upper left cell.
/// These coordinates identify positions independently of the client.
/// </summary>
public readonly record struct CellCoordinate(int Column, int Row)
{
    /// <summary>The board size on each axis.</summary>
    public const int Size = 3;

    /// <summary>Parses the canonical form (for example A1) case-insensitively.</summary>
    /// <param name="text">The coordinate text to parse.</param>
    /// <param name="coordinate">The parsed coordinate when parsing succeeds.</param>
    /// <returns>True when the text is exactly one valid column letter and one valid row digit.</returns>
    public static bool TryParse(string? text, out CellCoordinate coordinate)
    {
        coordinate = default;
        if (string.IsNullOrWhiteSpace(text) || text!.Length != 2)
        {
            return false;
        }

        char column = char.ToUpperInvariant(text[0]);
        char row = text[1];
        if (column is < 'A' or > 'C' || row is < '1' or > '3')
        {
            return false;
        }

        coordinate = new CellCoordinate(column - 'A', row - '1');
        return true;
    }

    /// <summary>The canonical text form (for example A1).</summary>
    public string ToText() => $"{(char)('A' + Column)}{Row + 1}";
}
