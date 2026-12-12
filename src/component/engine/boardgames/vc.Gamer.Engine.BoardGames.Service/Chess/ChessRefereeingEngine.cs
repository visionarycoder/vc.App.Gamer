using vc.Gamer.Engine.BoardGames.Contract.Chess;
using vc.Gamer.Engine.BoardGames.Service.Chess.Internal;
using vc.Ifx.Component;

namespace vc.Gamer.Engine.BoardGames.Service.Chess;

public sealed class ChessRefereeingEngine : IChessRefereeingEngine
{
    public ComponentResponse<ChessState> Start(ChessState current)
    {
        ArgumentNullException.ThrowIfNull(current);
        if (current.Phase == ChessPhase.InPlay)
        {
            return Rejection.GameInProgress<ChessState>();
        }

        Position start = Position.Start();
        return Succeed(Mapping.ToState(start, ChessPhase.InPlay, [Fen.RepetitionKey(start)]));
    }

    public ComponentResponse<ChessState> Apply(ChessState state, ChessMove move)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(move);

        if (state.Phase != ChessPhase.InPlay)
        {
            return Rejection.NoActiveGame<ChessState>();
        }

        if (move.Side != state.ActiveSide)
        {
            return Rejection.WrongSide<ChessState>(move.Side, state.ActiveSide);
        }

        if (!Mapping.TryIndexOf(move.From, out int from))
        {
            return Rejection.OutsideBoard<ChessState>(move.From);
        }

        if (!Mapping.TryIndexOf(move.To, out int to))
        {
            return Rejection.OutsideBoard<ChessState>(move.To);
        }

        Position position = Mapping.ToPosition(state);
        byte piece = position.Board[from];
        if (piece == 0 || Pieces.SideOf(piece) != position.Side)
        {
            return Rejection.NotYourPiece<ChessState>(move.From, move.Side);
        }

        List<Move> legal = MoveGenerator.Legal(position);
        int found = legal.FindIndex(candidate => candidate.From == from && candidate.To == to);
        if (found < 0)
        {
            return RejectionFor(position, from, to, move);
        }

        Position next = position.Make(legal[found]);
        string key = Fen.RepetitionKey(next);
        IReadOnlyList<string> history = next.Halfmove == 0 ? [key] : [.. state.PositionHistory, key];
        return Succeed(Mapping.ToState(next, Evaluator.PhaseOf(Evaluator.OutcomeOf(next, history)), history));
    }

    public ComponentResponse<IReadOnlyList<ChessMove>> LegalMoves(ChessState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (state.Phase != ChessPhase.InPlay)
        {
            return Rejection.NoActiveGame<IReadOnlyList<ChessMove>>();
        }

        ChessMove[] moves = [.. MoveGenerator.Legal(Mapping.ToPosition(state)).Select(move => new ChessMove(state.ActiveSide, Mapping.SquareAt(move.From), Mapping.SquareAt(move.To)))];
        return Succeed<IReadOnlyList<ChessMove>>(moves);
    }

    public ComponentResponse<ChessView> ViewOf(ChessState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        ChessSquareView[] squares =
        [
            .. Enumerable.Range(0, 64)
                .Select(slot => ((7 - (slot / 8)) * 8) + (slot % 8))
                .Select(index =>
                {
                    ChessSquare square = Mapping.SquareAt(index);
                    ChessPiece? piece = state.Board[index];
                    return new ChessSquareView(square, piece, $"{square}, {(piece is null ? "empty" : piece.ToString())}");
                }),
        ];

        if (state.Phase == ChessPhase.NoGame)
        {
            return Succeed(new ChessView(squares, null, false, null, null, "No game in progress."));
        }

        Position position = Mapping.ToPosition(state);
        ChessOutcome? outcome = state.Phase == ChessPhase.InPlay ? null : Evaluator.OutcomeOf(position, state.PositionHistory);
        bool inCheck = state.Phase != ChessPhase.Drawn && position.InCheck();
        ChessSquare? king = inCheck ? Mapping.SquareAt(position.KingSquare(position.Side)) : null;
        ChessSide? active = state.Phase == ChessPhase.InPlay ? state.ActiveSide : null;
        return Succeed(new ChessView(squares, active, inCheck, king, outcome, StatusOf(state, outcome, inCheck)));
    }

    public ComponentResponse<string> Snapshot(ChessState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        return state.Phase == ChessPhase.NoGame
            ? Rejection.NoActiveGame<string>()
            : Succeed($"{Fen.Format(Mapping.ToPosition(state))}|{string.Join(';', state.PositionHistory)}");
    }

    public ComponentResponse<ChessState> Restore(string snapshot)
    {
        if (snapshot is null)
        {
            return Rejection.InvalidSnapshot<ChessState>();
        }

        string[] parts = snapshot.Split('|', 2);
        Position? position = Fen.TryParse(parts[0]);
        if (position is null || !Validity.IsPlausible(position))
        {
            return Rejection.InvalidSnapshot<ChessState>();
        }

        string key = Fen.RepetitionKey(position);
        string[] history = parts.Length == 2 && parts[1].Length > 0 ? parts[1].Split(';') : [key];
        if (history[^1] != key || history.Count(entry => entry == key) > 3 || (position.Halfmove == 0 && history.Length != 1))
        {
            return Rejection.InvalidSnapshot<ChessState>();
        }

        return Succeed(Mapping.ToState(position, Evaluator.PhaseOf(Evaluator.OutcomeOf(position, history)), history));
    }

    private static ComponentResponse<ChessState> RejectionFor(Position position, int from, int to, ChessMove move)
    {
        if (Pieces.KindOf(position.Board[from]) == Pieces.King && IsCastlingShape(position, from, to))
        {
            return CastleRejection(position, from, to);
        }

        bool movesLikeThat = MoveGenerator.Pseudo(position, false).Exists(candidate => candidate.From == from && candidate.To == to);
        return movesLikeThat ? Rejection.LeavesKingInCheck<ChessState>() : Rejection.IllegalMove<ChessState>(move.From, move.To);
    }

    private static bool IsCastlingShape(Position position, int from, int to) =>
        from == (position.Side == 0 ? 4 : 60) && Math.Abs(to - from) == 2;

    private static ComponentResponse<ChessState> CastleRejection(Position position, int from, int to)
    {
        bool kingSide = to > from;
        int right = position.Side == 0
            ? (kingSide ? Position.WhiteKingSide : Position.WhiteQueenSide)
            : (kingSide ? Position.BlackKingSide : Position.BlackQueenSide);
        string side = kingSide ? "king-side" : "queen-side";
        if ((position.Castling & right) == 0)
        {
            return Rejection.Castle<ChessState>(ChessReasonCodes.CastleNotAllowed, nameof(ChessReasonCodes.CastleNotAllowed), $"Castling {side} is not allowed: the king or that rook has already moved.");
        }

        int step = kingSide ? 1 : -1;
        int lastBetween = kingSide ? from + 2 : from - 3;
        for (int square = from + step; square != lastBetween + step; square += step)
        {
            if (position.Board[square] != 0)
            {
                return Rejection.Castle<ChessState>(ChessReasonCodes.CastleBlocked, nameof(ChessReasonCodes.CastleBlocked), $"Castling {side} is blocked: pieces stand between the king and the rook.");
            }
        }

        int them = 1 - position.Side;
        if (MoveGenerator.IsAttacked(position.Board, from, them))
        {
            return Rejection.Castle<ChessState>(ChessReasonCodes.CastleFromCheck, nameof(ChessReasonCodes.CastleFromCheck), "You cannot castle out of check.");
        }

        return MoveGenerator.IsAttacked(position.Board, from + step, them) || MoveGenerator.IsAttacked(position.Board, to, them)
            ? Rejection.Castle<ChessState>(ChessReasonCodes.CastleThroughCheck, nameof(ChessReasonCodes.CastleThroughCheck), $"You cannot castle {side}: the king would pass through or land on an attacked square.")
            : Rejection.IllegalMove<ChessState>(Mapping.SquareAt(from), Mapping.SquareAt(to));
    }

    private static string StatusOf(ChessState state, ChessOutcome? outcome, bool inCheck)
    {
        if (outcome is null)
        {
            return $"{state.ActiveSide} to move.{(inCheck ? $" {state.ActiveSide} is in check." : string.Empty)}";
        }

        return outcome.Kind switch
        {
            ChessOutcomeKind.Checkmate => $"Checkmate. {outcome.Winner} wins.",
            ChessOutcomeKind.Stalemate => $"Draw by stalemate: {state.ActiveSide} has no legal move and is not in check.",
            ChessOutcomeKind.FiftyMoveRule => "Draw by the fifty-move rule: fifty moves by each side without a capture or a pawn move.",
            ChessOutcomeKind.ThreefoldRepetition => "Draw by threefold repetition of the same position.",
            _ => "Draw by insufficient material: neither side can checkmate.",
        };
    }

    private static ComponentResponse<T> Succeed<T>(T value) => new(true, value);
}
