namespace vc.Gamer.Manager.GameSession.Contract;

public sealed record CheckersMoveAction(CheckersSessionSide Side, CheckersSessionPosition From, CheckersSessionPosition To) : GameAction;

/// <summary>Typed access to Checkers sessions through the one GameSession manager.</summary>
public readonly record struct CheckersSessions(IGameSessionManager Manager)
{
    public const string GameKey = "checkers";

    public Task<ComponentResponse<CheckersSessionView>> StartSessionAsync(CancellationToken cancellationToken) =>
        Manager.StartSessionAsync(GameKey, cancellationToken).As<CheckersSessionView>();

    public Task<ComponentResponse<CheckersSessionView>> MoveAsync(string sessionId, CheckersSessionSide side, CheckersSessionPosition from, CheckersSessionPosition to, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);
        return Manager.PerformAsync(sessionId, new CheckersMoveAction(side, from, to), cancellationToken).As<CheckersSessionView>();
    }

    public Task<ComponentResponse<CheckersSessionView>> GetViewAsync(string sessionId, CancellationToken cancellationToken) =>
        Manager.GetViewAsync(sessionId, cancellationToken).As<CheckersSessionView>();

    public Task<ComponentResponse<CheckersSessionView>> StartAgainAsync(string sessionId, CancellationToken cancellationToken) =>
        Manager.StartAgainAsync(sessionId, cancellationToken).As<CheckersSessionView>();

    public Task<ComponentResponse> LeaveSessionAsync(string sessionId, CancellationToken cancellationToken) =>
        Manager.LeaveSessionAsync(sessionId, cancellationToken);
}

public static class CheckersSessionsExtensions
{
    public static CheckersSessions Checkers(this IGameSessionManager manager) => new(manager);
}
