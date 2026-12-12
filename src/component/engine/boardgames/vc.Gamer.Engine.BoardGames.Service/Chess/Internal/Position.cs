namespace vc.Gamer.Engine.BoardGames.Service.Chess.Internal;

/// <summary>A position as plain arrays for fast move generation. Never mutated after construction.</summary>
internal sealed class Position(byte[] board, int side, int castling, int enPassant, int halfmove, int fullmove)
{
    public const int WhiteKingSide = 1;
    public const int WhiteQueenSide = 2;
    public const int BlackKingSide = 4;
    public const int BlackQueenSide = 8;

    public byte[] Board { get; } = board;

    /// <summary>0 for White, 1 for Black.</summary>
    public int Side { get; } = side;

    public int Castling { get; } = castling;

    public int EnPassant { get; } = enPassant;

    public int Halfmove { get; } = halfmove;

    public int Fullmove { get; } = fullmove;

    public static Position Start()
    {
        byte[] board = new byte[64];
        int[] back = [Pieces.Rook, Pieces.Knight, Pieces.Bishop, Pieces.Queen, Pieces.King, Pieces.Bishop, Pieces.Knight, Pieces.Rook];
        for (int file = 0; file < 8; file++)
        {
            board[file] = Pieces.Make(0, back[file]);
            board[8 + file] = Pieces.Make(0, Pieces.Pawn);
            board[48 + file] = Pieces.Make(1, Pieces.Pawn);
            board[56 + file] = Pieces.Make(1, back[file]);
        }

        return new Position(board, 0, WhiteKingSide | WhiteQueenSide | BlackKingSide | BlackQueenSide, -1, 0, 1);
    }

    public int KingSquare(int forSide) => Array.IndexOf(Board, Pieces.Make(forSide, Pieces.King));

    public bool InCheck() => MoveGenerator.IsAttacked(Board, KingSquare(Side), 1 - Side);

    public Position Make(Move move)
    {
        byte[] next = (byte[])Board.Clone();
        byte piece = next[move.From];
        bool capture = next[move.To] != 0;

        next[move.To] = move.Promotion != 0 ? Pieces.Make(Side, move.Promotion) : piece;
        next[move.From] = 0;

        if (move.Kind == MoveKind.EnPassant)
        {
            next[move.To + (Side == 0 ? -8 : 8)] = 0;
            capture = true;
        }
        else if (move.Kind == MoveKind.Castle)
        {
            bool kingSide = move.To > move.From;
            int rookFrom = kingSide ? move.From + 3 : move.From - 4;
            int rookTo = kingSide ? move.From + 1 : move.From - 1;
            next[rookTo] = next[rookFrom];
            next[rookFrom] = 0;
        }

        bool pawn = Pieces.KindOf(piece) == Pieces.Pawn;
        int enPassant = pawn && Math.Abs(move.To - move.From) == 16 ? (move.From + move.To) / 2 : -1;
        int rights = Castling & ~RightsLostAt(move.From) & ~RightsLostAt(move.To);
        return new Position(next, 1 - Side, rights, enPassant, pawn || capture ? 0 : Halfmove + 1, Side == 1 ? Fullmove + 1 : Fullmove);
    }

    private static int RightsLostAt(int square) => square switch
    {
        0 => WhiteQueenSide,
        7 => WhiteKingSide,
        4 => WhiteKingSide | WhiteQueenSide,
        56 => BlackQueenSide,
        63 => BlackKingSide,
        60 => BlackKingSide | BlackQueenSide,
        _ => 0,
    };
}
