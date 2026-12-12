using vc.Ifx.Component;

namespace vc.Gamer.Manager.CheckersSession.Contract;

/// <summary>
/// One Checkers session on a shared device. Legality and results come only from the game rules.
/// A rejected request is a failed response that still carries the unchanged <see cref="CheckersSessionView"/>
/// when the session exists; an unknown session carries no view.
/// </summary>
public interface ICheckersSessionManager
{
    /// <summary>Starts a session with the opening position and Red to move (CHK-BR-001).</summary>
    Task<ComponentResponse<CheckersSessionView>> StartSessionAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Plays one step for <paramref name="side"/>: a plain step or one jump. A capture chain is several calls
    /// with the same piece; the turn passes after the last jump (CHK-BR-002 to 005).
    /// </summary>
    Task<ComponentResponse<CheckersSessionView>> MoveAsync(string sessionId, CheckersSessionSide side, CheckersSessionPosition from, CheckersSessionPosition to, CancellationToken cancellationToken);

    Task<ComponentResponse<CheckersSessionView>> GetViewAsync(string sessionId, CancellationToken cancellationToken);

    /// <summary>Replaces a finished game with a fresh one; rejected while a game is in progress.</summary>
    Task<ComponentResponse<CheckersSessionView>> StartAgainAsync(string sessionId, CancellationToken cancellationToken);

    /// <summary>Discards the session; nothing is recorded or kept.</summary>
    Task<ComponentResponse> LeaveSessionAsync(string sessionId, CancellationToken cancellationToken);
}
