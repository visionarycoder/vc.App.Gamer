using vc.Ifx.Component;

namespace vc.Gamer.Engine.BoardGames.Contract.TicTacToe;

/// <summary>
/// The Tic-Tac-Toe rules. Every operation is pure and synchronous. A rejection is a failed response whose
/// error carries one of <see cref="TicTacToeReasonCodes"/>; the supplied state is never changed.
/// </summary>
public interface ITicTacToeRefereeingEngine
{
    /// <summary>Starts a game from <paramref name="current"/>: allowed with no game, or after a win or draw (TTT-BR-005).</summary>
    ComponentResponse<TicTacToeState> Start(TicTacToeState current);

    /// <summary>Places a mark. Checks in order: no active game, wrong mark, invalid coordinate, occupied cell (TTT-BR-001, 002).</summary>
    ComponentResponse<TicTacToeState> Apply(TicTacToeState state, TicTacToeMove move);

    /// <summary>Every placement the active mark may make now: one per empty cell. Rejected when no game is in play.</summary>
    ComponentResponse<IReadOnlyList<TicTacToeMove>> LegalMoves(TicTacToeState state);

    ComponentResponse<TicTacToeView> ViewOf(TicTacToeState state);

    /// <summary>Returns the nine cells as text, row by row, using X, O and a full stop for empty.</summary>
    ComponentResponse<string> Snapshot(TicTacToeState state);

    /// <summary>Rebuilds a state from <see cref="Snapshot"/> text, rejecting any position that cannot occur in play.</summary>
    ComponentResponse<TicTacToeState> Restore(string snapshot);
}
