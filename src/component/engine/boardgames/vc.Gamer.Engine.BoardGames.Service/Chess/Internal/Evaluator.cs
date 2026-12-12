using vc.Gamer.Engine.BoardGames.Contract.Chess;

namespace vc.Gamer.Engine.BoardGames.Service.Chess.Internal;

internal static class Evaluator
{
    private const int FiftyMoveHalfmoves = 100;
    private const int RepetitionCount = 3;

    /// <summary>
    /// The result of the position, or null while play continues. Checkmate outranks every draw;
    /// stalemate outranks the automatic draws.
    /// </summary>
    public static ChessOutcome? OutcomeOf(Position position, IReadOnlyList<string> history)
    {
        if (MoveGenerator.Legal(position).Count == 0)
        {
            return position.InCheck()
                ? new ChessOutcome(ChessOutcomeKind.Checkmate, position.Side == 0 ? ChessSide.Black : ChessSide.White)
                : new ChessOutcome(ChessOutcomeKind.Stalemate, null);
        }

        if (InsufficientMaterial(position))
        {
            return new ChessOutcome(ChessOutcomeKind.InsufficientMaterial, null);
        }

        if (position.Halfmove >= FiftyMoveHalfmoves)
        {
            return new ChessOutcome(ChessOutcomeKind.FiftyMoveRule, null);
        }

        string key = Fen.RepetitionKey(position);
        return history.Count(entry => entry == key) >= RepetitionCount
            ? new ChessOutcome(ChessOutcomeKind.ThreefoldRepetition, null)
            : null;
    }

    public static ChessPhase PhaseOf(ChessOutcome? outcome) => outcome switch
    {
        null => ChessPhase.InPlay,
        { Kind: ChessOutcomeKind.Checkmate } => ChessPhase.Checkmate,
        _ => ChessPhase.Drawn,
    };

    /// <summary>King against king, or king and one minor piece against king (CHS-BR-007).</summary>
    private static bool InsufficientMaterial(Position position)
    {
        int others = 0;
        bool minor = false;
        foreach (byte piece in position.Board)
        {
            int kind = Pieces.KindOf(piece);
            if (piece == 0 || kind == Pieces.King)
            {
                continue;
            }

            others++;
            minor = kind is Pieces.Knight or Pieces.Bishop;
        }

        return others == 0 || (others == 1 && minor);
    }
}
