using vc.Ifx.Component;

namespace vc.Gamer.Engine.BoardGames.Contract.Chess;

/// <summary>
/// The Chess rules. Every operation is pure and synchronous. A rejection is a failed response whose
/// error carries one of <see cref="ChessReasonCodes"/>; the supplied state is never changed.
/// </summary>
public interface IChessRefereeingEngine
{
    /// <summary>Starts a game from <paramref name="current"/>: allowed with no game, or after a finished game (CHS-BR-001).</summary>
    ComponentResponse<ChessState> Start(ChessState current);

    /// <summary>
    /// Plays a move. Checks in order: no active game, wrong side, square outside the board, not the mover's piece,
    /// then legality (CHS-BR-002..008). A pawn reaching the last rank becomes a queen (CHS-BR-006). The result is
    /// checkmate or a draw (stalemate, fifty-move, threefold repetition, insufficient material) when one applies.
    /// </summary>
    ComponentResponse<ChessState> Apply(ChessState state, ChessMove move);

    /// <summary>Every legal move for the side to move; rejected when no game is in play.</summary>
    ComponentResponse<IReadOnlyList<ChessMove>> LegalMoves(ChessState state);

    ComponentResponse<ChessView> ViewOf(ChessState state);

    /// <summary>Returns the position as FEN text followed by a bar and the repetition history; stable for <see cref="Restore"/>.</summary>
    ComponentResponse<string> Snapshot(ChessState state);

    /// <summary>
    /// Rebuilds a state from <see cref="Snapshot"/> text or plain FEN (history then starts at the position),
    /// rejecting any position that cannot occur in play.
    /// </summary>
    ComponentResponse<ChessState> Restore(string snapshot);
}
