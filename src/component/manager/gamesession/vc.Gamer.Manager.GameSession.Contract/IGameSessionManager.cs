using vc.Ifx.Component;

namespace vc.Gamer.Manager.GameSession.Contract;

/// <summary>Runs game sessions for every game in the catalog; the game is chosen by its catalog key.</summary>
public interface IGameSessionManager
{
    /// <summary>Starts a session for a shipped catalog game.</summary>
    Task<ComponentResponse<GameSessionView>> StartSessionAsync(string gameKey, CancellationToken cancellationToken);

    /// <summary>Applies a player's action to a session.</summary>
    Task<ComponentResponse<GameSessionView>> PerformAsync(string sessionId, GameAction action, CancellationToken cancellationToken);

    /// <summary>Returns the current view of a session.</summary>
    Task<ComponentResponse<GameSessionView>> GetViewAsync(string sessionId, CancellationToken cancellationToken);

    /// <summary>Starts a new game inside an existing session.</summary>
    Task<ComponentResponse<GameSessionView>> StartAgainAsync(string sessionId, CancellationToken cancellationToken);

    /// <summary>Ends a session and forgets its state.</summary>
    Task<ComponentResponse> LeaveSessionAsync(string sessionId, CancellationToken cancellationToken);
}
