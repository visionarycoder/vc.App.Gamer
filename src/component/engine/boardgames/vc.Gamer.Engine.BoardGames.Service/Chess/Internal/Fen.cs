using System.Globalization;
using System.Text;

namespace vc.Gamer.Engine.BoardGames.Service.Chess.Internal;

internal static class Fen
{
    private const string Letters = "?pnbrqk";

    public const string StartPosition = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1";

    public static string Format(Position position) => $"{Key(position, EnPassantText(position))} {position.Halfmove.ToString(CultureInfo.InvariantCulture)} {position.Fullmove.ToString(CultureInfo.InvariantCulture)}";

    /// <summary>The four FEN fields that decide repetition; the en passant square counts only when a legal capture exists.</summary>
    public static string RepetitionKey(Position position)
    {
        bool capturable = position.EnPassant >= 0 && MoveGenerator.Legal(position).Exists(move => move.Kind == MoveKind.EnPassant);
        return Key(position, capturable ? SquareName(position.EnPassant) : "-");
    }

    public static string SquareName(int square) => $"{(char)('a' + (square & 7))}{(square >> 3) + 1}";

    public static Position? TryParse(string text)
    {
        string[] fields = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (fields.Length is < 4 or > 6)
        {
            return null;
        }

        byte[]? board = ParseBoard(fields[0]);
        int side = fields[1] switch { "w" => 0, "b" => 1, _ => -1 };
        int castling = ParseCastling(fields[2]);
        int enPassant = fields[3] == "-" ? -1 : ParseSquare(fields[3]);
        int halfmove = 0;
        int fullmove = 1;
        bool clocks = (fields.Length < 5 || int.TryParse(fields[4], NumberStyles.None, CultureInfo.InvariantCulture, out halfmove))
            && (fields.Length < 6 || int.TryParse(fields[5], NumberStyles.None, CultureInfo.InvariantCulture, out fullmove));

        return board is null || side < 0 || castling < 0 || (enPassant == -2) || !clocks || fullmove < 1
            ? null
            : new Position(board, side, castling, enPassant, halfmove, fullmove);
    }

    private static string Key(Position position, string enPassant)
    {
        StringBuilder text = new();
        for (int rank = 7; rank >= 0; rank--)
        {
            int empty = 0;
            for (int file = 0; file < 8; file++)
            {
                byte piece = position.Board[(rank * 8) + file];
                if (piece == 0)
                {
                    empty++;
                    continue;
                }

                if (empty > 0)
                {
                    text.Append(empty);
                    empty = 0;
                }

                char letter = Letters[Pieces.KindOf(piece)];
                text.Append(Pieces.SideOf(piece) == 0 ? char.ToUpperInvariant(letter) : letter);
            }

            if (empty > 0)
            {
                text.Append(empty);
            }

            if (rank > 0)
            {
                text.Append('/');
            }
        }

        text.Append(position.Side == 0 ? " w " : " b ");
        text.Append(CastlingText(position.Castling));
        text.Append(' ').Append(enPassant);
        return text.ToString();
    }

    private static string EnPassantText(Position position) => position.EnPassant < 0 ? "-" : SquareName(position.EnPassant);

    private static string CastlingText(int castling)
    {
        if (castling == 0)
        {
            return "-";
        }

        return string.Concat(
            (castling & Position.WhiteKingSide) != 0 ? "K" : string.Empty,
            (castling & Position.WhiteQueenSide) != 0 ? "Q" : string.Empty,
            (castling & Position.BlackKingSide) != 0 ? "k" : string.Empty,
            (castling & Position.BlackQueenSide) != 0 ? "q" : string.Empty);
    }

    private static int ParseCastling(string text)
    {
        if (text == "-")
        {
            return 0;
        }

        int rights = 0;
        foreach (char c in text)
        {
            int flag = c switch { 'K' => Position.WhiteKingSide, 'Q' => Position.WhiteQueenSide, 'k' => Position.BlackKingSide, 'q' => Position.BlackQueenSide, _ => 0 };
            if (flag == 0 || (rights & flag) != 0)
            {
                return -1;
            }

            rights |= flag;
        }

        return rights;
    }

    /// <summary>Returns the square index, or -2 when the text is not a square.</summary>
    private static int ParseSquare(string text) =>
        text is [>= 'a' and <= 'h', >= '1' and <= '8'] ? ((text[1] - '1') * 8) + (text[0] - 'a') : -2;

    private static byte[]? ParseBoard(string text)
    {
        string[] ranks = text.Split('/');
        if (ranks.Length != 8)
        {
            return null;
        }

        byte[] board = new byte[64];
        for (int row = 0; row < 8; row++)
        {
            int rank = 7 - row;
            int file = 0;
            foreach (char c in ranks[row])
            {
                if (c is >= '1' and <= '8')
                {
                    file += c - '0';
                    continue;
                }

                int kind = Letters.IndexOf(char.ToLowerInvariant(c), StringComparison.Ordinal);
                if (kind < 1 || file > 7)
                {
                    return null;
                }

                board[(rank * 8) + file] = Pieces.Make(char.IsUpper(c) ? 0 : 1, kind);
                file++;
            }

            if (file != 8)
            {
                return null;
            }
        }

        return board;
    }
}
