using vc.Gamer.Engine.BoardGames.Contract.Checkers;

namespace vc.Gamer.Engine.BoardGames.Service.Checkers.Internal;

/// <summary>A plain step or one jump, by square index. <paramref name="Over"/> is the jumped square, or -1 for a plain step.</summary>
internal readonly record struct Step(int From, int To, int Over)
{
    public bool IsCapture => Over >= 0;
}

/// <summary>Square geometry and move generation over the 32 dark squares, indexed row by row from row 1.</summary>
internal static class Board
{
    public const int SquareCount = 32;
    public const int QuietPlyLimit = 80;

    public static CheckersPiece?[] Initial()
    {
        CheckersPiece?[] squares = new CheckersPiece?[SquareCount];
        for (int index = 0; index < 12; index++)
        {
            squares[index] = new CheckersPiece(CheckersSide.Red, CheckersPieceKind.Man);
            squares[SquareCount - 1 - index] = new CheckersPiece(CheckersSide.Black, CheckersPieceKind.Man);
        }

        return squares;
    }

    public static CheckersSquare SquareAt(int index)
    {
        int row = index / 4;
        int column = (2 * (index % 4)) + (row % 2);
        return new CheckersSquare((char)('A' + column), row + 1);
    }

    public static bool InBounds(CheckersSquare square) => square.Column is >= 'A' and <= 'H' && square.Row is >= 1 and <= 8;

    /// <summary>Maps a square to its index; false for squares off the board or on a light square.</summary>
    public static bool TryIndexOf(CheckersSquare square, out int index)
    {
        bool dark = InBounds(square) && ((square.Column - 'A') + (square.Row - 1)) % 2 == 0;
        index = dark ? ((square.Row - 1) * 4) + ((square.Column - 'A') / 2) : -1;
        return dark;
    }

    public static CheckersSide Other(CheckersSide side) => side == CheckersSide.Red ? CheckersSide.Black : CheckersSide.Red;

    public static int CrownRow(CheckersSide side) => side == CheckersSide.Red ? 7 : 0;

    public static IEnumerable<Step> StepsFrom(IReadOnlyList<CheckersPiece?> squares, int index, bool capturesOnly)
    {
        CheckersPiece piece = squares[index]!;
        int row = index / 4;
        int column = (2 * (index % 4)) + (row % 2);

        foreach (int rowDelta in RowDeltas(piece))
        {
            foreach (int columnDelta in new[] { -1, 1 })
            {
                int nearRow = row + rowDelta;
                int nearColumn = column + columnDelta;
                if (!Inside(nearRow, nearColumn))
                {
                    continue;
                }

                int near = IndexOf(nearRow, nearColumn);
                if (squares[near] is null)
                {
                    if (!capturesOnly)
                    {
                        yield return new Step(index, near, -1);
                    }

                    continue;
                }

                int farRow = nearRow + rowDelta;
                int farColumn = nearColumn + columnDelta;
                if (squares[near]!.Side != piece.Side && Inside(farRow, farColumn) && squares[IndexOf(farRow, farColumn)] is null)
                {
                    yield return new Step(index, IndexOf(farRow, farColumn), near);
                }
            }
        }
    }

    /// <summary>The steps the side may take: every jump when any exists, otherwise every plain step; only the chain piece's jumps mid-chain.</summary>
    public static List<Step> LegalSteps(IReadOnlyList<CheckersPiece?> squares, CheckersSide side, int? chainFrom)
    {
        if (chainFrom is int chain)
        {
            return [.. StepsFrom(squares, chain, capturesOnly: true)];
        }

        List<Step> all = [];
        for (int index = 0; index < SquareCount; index++)
        {
            if (squares[index]?.Side == side)
            {
                all.AddRange(StepsFrom(squares, index, capturesOnly: false));
            }
        }

        return all.Any(step => step.IsCapture) ? [.. all.Where(step => step.IsCapture)] : all;
    }

    private static IEnumerable<int> RowDeltas(CheckersPiece piece) =>
        piece.Kind == CheckersPieceKind.King ? [1, -1] : [piece.Side == CheckersSide.Red ? 1 : -1];

    private static bool Inside(int row, int column) => row is >= 0 and < 8 && column is >= 0 and < 8;

    private static int IndexOf(int row, int column) => (row * 4) + (column / 2);
}
