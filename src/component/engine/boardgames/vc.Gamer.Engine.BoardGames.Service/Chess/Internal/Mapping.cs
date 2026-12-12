using vc.Gamer.Engine.BoardGames.Contract.Chess;

namespace vc.Gamer.Engine.BoardGames.Service.Chess.Internal;

/// <summary>Conversions between the public contract types and the internal array position.</summary>
internal static class Mapping
{
    private static readonly ChessPieceKind[] Kinds = [ChessPieceKind.Pawn, ChessPieceKind.Pawn, ChessPieceKind.Knight, ChessPieceKind.Bishop, ChessPieceKind.Rook, ChessPieceKind.Queen, ChessPieceKind.King];

    public static bool TryIndexOf(ChessSquare square, out int index)
    {
        bool inside = square.File is >= 'A' and <= 'H' && square.Rank is >= 1 and <= 8;
        index = inside ? ((square.Rank - 1) * 8) + (square.File - 'A') : -1;
        return inside;
    }

    public static ChessSquare SquareAt(int index) => new((char)('A' + (index & 7)), (index >> 3) + 1);

    public static ChessSide SideOf(int side) => side == 0 ? ChessSide.White : ChessSide.Black;

    public static ChessPiece? PieceOf(byte piece) => piece == 0 ? null : new ChessPiece(SideOf(Pieces.SideOf(piece)), Kinds[Pieces.KindOf(piece)]);

    public static Position ToPosition(ChessState state)
    {
        byte[] board = new byte[64];
        for (int index = 0; index < 64; index++)
        {
            ChessPiece? piece = state.Board[index];
            board[index] = piece is null ? (byte)0 : Pieces.Make((int)piece.Side, (int)piece.Kind + 1);
        }

        ChessCastlingRights rights = state.Castling;
        int castling = (rights.WhiteKingSide ? Position.WhiteKingSide : 0)
            | (rights.WhiteQueenSide ? Position.WhiteQueenSide : 0)
            | (rights.BlackKingSide ? Position.BlackKingSide : 0)
            | (rights.BlackQueenSide ? Position.BlackQueenSide : 0);
        int enPassant = state.EnPassantTarget is not null && TryIndexOf(state.EnPassantTarget, out int target) ? target : -1;
        return new Position(board, (int)state.ActiveSide, castling, enPassant, state.HalfmoveClock, state.FullmoveNumber);
    }

    public static ChessState ToState(Position position, ChessPhase phase, IReadOnlyList<string> history)
    {
        ChessPiece?[] board = [.. position.Board.Select(PieceOf)];
        ChessCastlingRights rights = new(
            (position.Castling & Position.WhiteKingSide) != 0,
            (position.Castling & Position.WhiteQueenSide) != 0,
            (position.Castling & Position.BlackKingSide) != 0,
            (position.Castling & Position.BlackQueenSide) != 0);
        return new ChessState(phase, board, SideOf(position.Side), rights, position.EnPassant < 0 ? null : SquareAt(position.EnPassant), position.Halfmove, position.Fullmove, history);
    }
}
