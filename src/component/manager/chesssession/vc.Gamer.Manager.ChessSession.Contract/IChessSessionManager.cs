using vc.Ifx.Component;

namespace vc.Gamer.Manager.ChessSession.Contract;

/// <summary>
/// One Chess session on a shared device. Legality and results come only from the game rules.
/// A rejected request is a failed response that still carries the unchanged <see cref="SessionView"/>
/// when the session exists; an unknown session carries no view.
/// </summary>
public interface IChessSessionManager
{
    /// <summary>Starts a session with the standard position and White to move (CHS-AC-01).</summary>
    Task<ComponentResponse<SessionView>> StartSessionAsync(CancellationToken cancellationToken);

    /// <summary>Moves the piece on <paramref name="from"/> to <paramref name="to"/> for <paramref name="side"/>; castling, en passant and promotion are recognised by the rules.</summary>
    Task<ComponentResponse<SessionView>> MovePieceAsync(string sessionId, SessionSide side, SessionSquare from, SessionSquare to, CancellationToken cancellationToken);

    Task<ComponentResponse<SessionView>> GetViewAsync(string sessionId, CancellationToken cancellationToken);

    /// <summary>Replaces a finished game with a fresh one; rejected while a game is in progress.</summary>
    Task<ComponentResponse<SessionView>> StartAgainAsync(string sessionId, CancellationToken cancellationToken);

    /// <summary>Discards the session; nothing is recorded or kept.</summary>
    Task<ComponentResponse> LeaveSessionAsync(string sessionId, CancellationToken cancellationToken);
}
