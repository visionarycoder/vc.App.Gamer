namespace vc.Gamer.Manager.GameSession.Contract;

public sealed record TicTacToePlaceMarkAction(TicTacToeSessionMark Mark, TicTacToeSessionPosition Position) : GameAction;

/// <summary>Typed access to Tic-Tac-Toe sessions through the one GameSession manager.</summary>
public readonly record struct TicTacToeSessions(IGameSessionManager Manager)
{
    public const string GameKey = "tic-tac-toe";

    public Task<ComponentResponse<TicTacToeSessionView>> StartSessionAsync(CancellationToken cancellationToken) =>
        Manager.StartSessionAsync(GameKey, cancellationToken).As<TicTacToeSessionView>();

    public Task<ComponentResponse<TicTacToeSessionView>> PlaceMarkAsync(string sessionId, TicTacToeSessionMark mark, TicTacToeSessionPosition position, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(position);
        return Manager.PerformAsync(sessionId, new TicTacToePlaceMarkAction(mark, position), cancellationToken).As<TicTacToeSessionView>();
    }

    public Task<ComponentResponse<TicTacToeSessionView>> GetViewAsync(string sessionId, CancellationToken cancellationToken) =>
        Manager.GetViewAsync(sessionId, cancellationToken).As<TicTacToeSessionView>();

    public Task<ComponentResponse<TicTacToeSessionView>> StartAgainAsync(string sessionId, CancellationToken cancellationToken) =>
        Manager.StartAgainAsync(sessionId, cancellationToken).As<TicTacToeSessionView>();

    public Task<ComponentResponse> LeaveSessionAsync(string sessionId, CancellationToken cancellationToken) =>
        Manager.LeaveSessionAsync(sessionId, cancellationToken);
}

public static class TicTacToeSessionsExtensions
{
    public static TicTacToeSessions TicTacToe(this IGameSessionManager manager) => new(manager);
}
