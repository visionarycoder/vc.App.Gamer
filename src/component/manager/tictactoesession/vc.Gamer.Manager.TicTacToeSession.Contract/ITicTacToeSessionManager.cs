using vc.Ifx.Component;

namespace vc.Gamer.Manager.TicTacToeSession.Contract;

/// <summary>
/// One Tic-Tac-Toe session on a shared device. Legality and results come only from the game rules.
/// A rejected request is a failed response that still carries the unchanged <see cref="SessionView"/>
/// when the session exists; an unknown session carries no view.
/// </summary>
public interface ITicTacToeSessionManager
{
    /// <summary>Starts a session with an empty board and X to move (TTT-FR-001).</summary>
    Task<ComponentResponse<SessionView>> StartSessionAsync(CancellationToken cancellationToken);

    /// <summary>Places <paramref name="mark"/> at <paramref name="position"/> (TTT-FR-002).</summary>
    Task<ComponentResponse<SessionView>> PlaceMarkAsync(string sessionId, SessionMark mark, SessionPosition position, CancellationToken cancellationToken);

    Task<ComponentResponse<SessionView>> GetViewAsync(string sessionId, CancellationToken cancellationToken);

    /// <summary>Replaces a finished game with a fresh one; rejected while a game is in progress (TTT-FR-004).</summary>
    Task<ComponentResponse<SessionView>> StartAgainAsync(string sessionId, CancellationToken cancellationToken);

    /// <summary>Discards the session; nothing is recorded or kept.</summary>
    Task<ComponentResponse> LeaveSessionAsync(string sessionId, CancellationToken cancellationToken);
}
