namespace vc.Gamer.Engine.BoardGames.Service.Chess.Internal;

/// <summary>Whether a position can occur in play; anything else is rejected on restore.</summary>
internal static class Validity
{
    public static bool IsPlausible(Position position)
    {
        byte[] board = position.Board;
        for (int side = 0; side < 2; side++)
        {
            int kings = 0;
            int pawns = 0;
            int total = 0;
            foreach (byte piece in board)
            {
                if (piece == 0 || Pieces.SideOf(piece) != side)
                {
                    continue;
                }

                total++;
                kings += Pieces.KindOf(piece) == Pieces.King ? 1 : 0;
                pawns += Pieces.KindOf(piece) == Pieces.Pawn ? 1 : 0;
            }

            if (kings != 1 || pawns > 8 || total > 16)
            {
                return false;
            }
        }

        for (int file = 0; file < 8; file++)
        {
            if (Pieces.KindOf(board[file]) == Pieces.Pawn || Pieces.KindOf(board[56 + file]) == Pieces.Pawn)
            {
                return false;
            }
        }

        int mover = position.Side;
        if (MoveGenerator.IsAttacked(board, position.KingSquare(1 - mover), mover))
        {
            return false;
        }

        return RightsMatchPieces(position) && EnPassantMatchesPieces(position);
    }

    private static bool RightsMatchPieces(Position position)
    {
        byte[] board = position.Board;
        return Holds(position, Position.WhiteKingSide, board[4] == Pieces.Make(0, Pieces.King) && board[7] == Pieces.Make(0, Pieces.Rook))
            && Holds(position, Position.WhiteQueenSide, board[4] == Pieces.Make(0, Pieces.King) && board[0] == Pieces.Make(0, Pieces.Rook))
            && Holds(position, Position.BlackKingSide, board[60] == Pieces.Make(1, Pieces.King) && board[63] == Pieces.Make(1, Pieces.Rook))
            && Holds(position, Position.BlackQueenSide, board[60] == Pieces.Make(1, Pieces.King) && board[56] == Pieces.Make(1, Pieces.Rook));
    }

    private static bool Holds(Position position, int right, bool piecesInPlace) => (position.Castling & right) == 0 || piecesInPlace;

    private static bool EnPassantMatchesPieces(Position position)
    {
        int target = position.EnPassant;
        if (target < 0)
        {
            return true;
        }

        // The pawn that just moved two squares stands in front of the target; the squares behind and at the target are empty.
        bool whiteToMove = position.Side == 0;
        int rank = target >> 3;
        if (rank != (whiteToMove ? 5 : 2))
        {
            return false;
        }

        int pawnSquare = target + (whiteToMove ? -8 : 8);
        int originSquare = target + (whiteToMove ? 8 : -8);
        return position.Board[target] == 0
            && position.Board[originSquare] == 0
            && position.Board[pawnSquare] == Pieces.Make(1 - position.Side, Pieces.Pawn);
    }
}
