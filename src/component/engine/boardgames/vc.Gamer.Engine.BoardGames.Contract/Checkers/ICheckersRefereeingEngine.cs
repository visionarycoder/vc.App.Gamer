using vc.Ifx.Component;

namespace vc.Gamer.Engine.BoardGames.Contract.Checkers;

/// <summary>
/// The American checkers rules (ADR-013). Every operation is pure and synchronous. A rejection is a failed response whose
/// error carries one of <see cref="CheckersReasonCodes"/>; the supplied state is never changed.
/// </summary>
public interface ICheckersRefereeingEngine
{
    /// <summary>Starts a game from <paramref name="current"/>: allowed with no game, or after a win or draw. Red moves first (CHK-BR-001).</summary>
    ComponentResponse<CheckersState> Start(CheckersState current);

    /// <summary>
    /// Plays one step. Checks in order: no active game, wrong side, outside board, not your piece, then legality;
    /// a plain step while a capture is available, or a different piece mid-chain, is a mandatory-capture rejection (CHK-BR-002 to 007).
    /// </summary>
    ComponentResponse<CheckersState> Apply(CheckersState state, CheckersMove move);

    /// <summary>
    /// Every step the active side may make now, honouring mandatory capture and a capture chain in progress.
    /// Rejected when no game is in play.
    /// </summary>
    ComponentResponse<IReadOnlyList<CheckersMove>> LegalMoves(CheckersState state);

    ComponentResponse<CheckersView> ViewOf(CheckersState state);

    /// <summary>Returns the position as text, including the turn, any capture chain and the draw counter.</summary>
    ComponentResponse<string> Snapshot(CheckersState state);

    /// <summary>Rebuilds a state from <see cref="Snapshot"/> text, rejecting any position that cannot occur in play.</summary>
    ComponentResponse<CheckersState> Restore(string snapshot);
}
