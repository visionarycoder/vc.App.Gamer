namespace vc.Gamer.Engine.BoardGames.Service.Chess.Internal;

internal static class MoveGenerator
{
    private static readonly (int File, int Rank)[] KnightSteps = [(1, 2), (2, 1), (2, -1), (1, -2), (-1, -2), (-2, -1), (-2, 1), (-1, 2)];
    private static readonly (int File, int Rank)[] KingSteps = [(1, 0), (1, 1), (0, 1), (-1, 1), (-1, 0), (-1, -1), (0, -1), (1, -1)];
    private static readonly (int File, int Rank)[] DiagonalDirections = [(1, 1), (-1, 1), (-1, -1), (1, -1)];
    private static readonly (int File, int Rank)[] StraightDirections = [(1, 0), (0, 1), (-1, 0), (0, -1)];

    /// <summary>Legal moves only. Promotion yields a queen unless <paramref name="allPromotions"/> asks for every choice (used to prove move generation by perft).</summary>
    public static List<Move> Legal(Position position, bool allPromotions = false)
    {
        List<Move> moves = Pseudo(position, allPromotions);
        moves.RemoveAll(move => LeavesKingAttacked(position, move));
        return moves;
    }

    public static bool LeavesKingAttacked(Position position, Move move)
    {
        Position next = position.Make(move);
        return IsAttacked(next.Board, next.KingSquare(position.Side), 1 - position.Side);
    }

    public static List<Move> Pseudo(Position position, bool allPromotions)
    {
        List<Move> moves = new(48);
        byte[] board = position.Board;
        int us = position.Side;

        for (int square = 0; square < 64; square++)
        {
            byte piece = board[square];
            if (piece == 0 || Pieces.SideOf(piece) != us)
            {
                continue;
            }

            switch (Pieces.KindOf(piece))
            {
                case Pieces.Pawn:
                    AddPawnMoves(position, square, moves, allPromotions);
                    break;
                case Pieces.Knight:
                    AddSteps(board, square, us, KnightSteps, moves);
                    break;
                case Pieces.Bishop:
                    AddSlides(board, square, us, DiagonalDirections, moves);
                    break;
                case Pieces.Rook:
                    AddSlides(board, square, us, StraightDirections, moves);
                    break;
                case Pieces.Queen:
                    AddSlides(board, square, us, DiagonalDirections, moves);
                    AddSlides(board, square, us, StraightDirections, moves);
                    break;
                default:
                    AddSteps(board, square, us, KingSteps, moves);
                    AddCastling(position, square, moves);
                    break;
            }
        }

        return moves;
    }

    public static bool IsAttacked(byte[] board, int square, int by)
    {
        int file = square & 7;
        int rank = square >> 3;

        int pawnRank = rank - (by == 0 ? 1 : -1);
        if (pawnRank is >= 0 and <= 7)
        {
            for (int fileOffset = -1; fileOffset <= 1; fileOffset += 2)
            {
                int pawnFile = file + fileOffset;
                if (pawnFile is >= 0 and <= 7 && board[(pawnRank * 8) + pawnFile] == Pieces.Make(by, Pieces.Pawn))
                {
                    return true;
                }
            }
        }

        return StepAttacks(board, file, rank, KnightSteps, Pieces.Make(by, Pieces.Knight))
            || StepAttacks(board, file, rank, KingSteps, Pieces.Make(by, Pieces.King))
            || SlideAttacks(board, file, rank, DiagonalDirections, Pieces.Make(by, Pieces.Bishop), Pieces.Make(by, Pieces.Queen))
            || SlideAttacks(board, file, rank, StraightDirections, Pieces.Make(by, Pieces.Rook), Pieces.Make(by, Pieces.Queen));
    }

    private static bool StepAttacks(byte[] board, int file, int rank, (int File, int Rank)[] steps, byte attacker)
    {
        foreach ((int fileStep, int rankStep) in steps)
        {
            int f = file + fileStep;
            int r = rank + rankStep;
            if (f is >= 0 and <= 7 && r is >= 0 and <= 7 && board[(r * 8) + f] == attacker)
            {
                return true;
            }
        }

        return false;
    }

    private static bool SlideAttacks(byte[] board, int file, int rank, (int File, int Rank)[] directions, byte first, byte second)
    {
        foreach ((int fileStep, int rankStep) in directions)
        {
            int f = file + fileStep;
            int r = rank + rankStep;
            while (f is >= 0 and <= 7 && r is >= 0 and <= 7)
            {
                byte found = board[(r * 8) + f];
                if (found != 0)
                {
                    if (found == first || found == second)
                    {
                        return true;
                    }

                    break;
                }

                f += fileStep;
                r += rankStep;
            }
        }

        return false;
    }

    private static void AddSteps(byte[] board, int square, int us, (int File, int Rank)[] steps, List<Move> moves)
    {
        int file = square & 7;
        int rank = square >> 3;
        foreach ((int fileStep, int rankStep) in steps)
        {
            int f = file + fileStep;
            int r = rank + rankStep;
            if (f is < 0 or > 7 || r is < 0 or > 7)
            {
                continue;
            }

            byte target = board[(r * 8) + f];
            if (target == 0 || Pieces.SideOf(target) != us)
            {
                moves.Add(new Move(square, (r * 8) + f, 0, MoveKind.Normal));
            }
        }
    }

    private static void AddSlides(byte[] board, int square, int us, (int File, int Rank)[] directions, List<Move> moves)
    {
        foreach ((int fileStep, int rankStep) in directions)
        {
            int f = (square & 7) + fileStep;
            int r = (square >> 3) + rankStep;
            while (f is >= 0 and <= 7 && r is >= 0 and <= 7)
            {
                byte target = board[(r * 8) + f];
                if (target == 0 || Pieces.SideOf(target) != us)
                {
                    moves.Add(new Move(square, (r * 8) + f, 0, MoveKind.Normal));
                }

                if (target != 0)
                {
                    break;
                }

                f += fileStep;
                r += rankStep;
            }
        }
    }

    private static void AddPawnMoves(Position position, int square, List<Move> moves, bool allPromotions)
    {
        byte[] board = position.Board;
        int us = position.Side;
        int direction = us == 0 ? 1 : -1;
        int startRank = us == 0 ? 1 : 6;
        int lastRank = us == 0 ? 7 : 0;
        int file = square & 7;
        int rank = square >> 3;
        int nextRank = rank + direction;
        if (nextRank is < 0 or > 7)
        {
            return;
        }

        int ahead = (nextRank * 8) + file;
        if (board[ahead] == 0)
        {
            AddPawnMove(square, ahead, nextRank == lastRank, allPromotions, moves);
            int twoAhead = ((rank + (2 * direction)) * 8) + file;
            if (rank == startRank && board[twoAhead] == 0)
            {
                moves.Add(new Move(square, twoAhead, 0, MoveKind.Normal));
            }
        }

        for (int fileOffset = -1; fileOffset <= 1; fileOffset += 2)
        {
            int targetFile = file + fileOffset;
            if (targetFile is < 0 or > 7)
            {
                continue;
            }

            int target = (nextRank * 8) + targetFile;
            if (board[target] != 0 && Pieces.SideOf(board[target]) != us)
            {
                AddPawnMove(square, target, nextRank == lastRank, allPromotions, moves);
            }
            else if (target == position.EnPassant)
            {
                moves.Add(new Move(square, target, 0, MoveKind.EnPassant));
            }
        }
    }

    private static void AddPawnMove(int from, int to, bool promotes, bool allPromotions, List<Move> moves)
    {
        if (!promotes)
        {
            moves.Add(new Move(from, to, 0, MoveKind.Normal));
            return;
        }

        moves.Add(new Move(from, to, Pieces.Queen, MoveKind.Normal));
        if (allPromotions)
        {
            moves.Add(new Move(from, to, Pieces.Rook, MoveKind.Normal));
            moves.Add(new Move(from, to, Pieces.Bishop, MoveKind.Normal));
            moves.Add(new Move(from, to, Pieces.Knight, MoveKind.Normal));
        }
    }

    private static void AddCastling(Position position, int square, List<Move> moves)
    {
        int us = position.Side;
        int home = us == 0 ? 4 : 60;
        if (square != home)
        {
            return;
        }

        byte[] board = position.Board;
        byte rook = Pieces.Make(us, Pieces.Rook);
        int them = 1 - us;

        if ((position.Castling & (us == 0 ? Position.WhiteKingSide : Position.BlackKingSide)) != 0
            && board[home + 1] == 0 && board[home + 2] == 0 && board[home + 3] == rook
            && !IsAttacked(board, home, them) && !IsAttacked(board, home + 1, them) && !IsAttacked(board, home + 2, them))
        {
            moves.Add(new Move(home, home + 2, 0, MoveKind.Castle));
        }

        if ((position.Castling & (us == 0 ? Position.WhiteQueenSide : Position.BlackQueenSide)) != 0
            && board[home - 1] == 0 && board[home - 2] == 0 && board[home - 3] == 0 && board[home - 4] == rook
            && !IsAttacked(board, home, them) && !IsAttacked(board, home - 1, them) && !IsAttacked(board, home - 2, them))
        {
            moves.Add(new Move(home, home - 2, 0, MoveKind.Castle));
        }
    }
}
