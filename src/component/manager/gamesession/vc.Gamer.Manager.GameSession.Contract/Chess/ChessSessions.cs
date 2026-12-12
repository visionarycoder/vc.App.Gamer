namespace vc.Gamer.Manager.GameSession.Contract;

public sealed record ChessMovePieceAction(ChessSessionSide Side, ChessSessionSquare From, ChessSessionSquare To) : GameAction;

/// <summary>Typed access to Chess sessions through the one GameSession manager.</summary>
public readonly record struct ChessSessions(IGameSessionManager Manager)
{
    public const string GameKey = "chess";

    public Task<ComponentResponse<ChessSessionView>> StartSessionAsync(CancellationToken cancellationToken) =>
        Manager.StartSessionAsync(GameKey, cancellationToken).As<ChessSessionView>();

    public Task<ComponentResponse<ChessSessionView>> MovePieceAsync(string sessionId, ChessSessionSide side, ChessSessionSquare from, ChessSessionSquare to, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);
        return Manager.PerformAsync(sessionId, new ChessMovePieceAction(side, from, to), cancellationToken).As<ChessSessionView>();
    }

    public Task<ComponentResponse<ChessSessionView>> GetViewAsync(string sessionId, CancellationToken cancellationToken) =>
        Manager.GetViewAsync(sessionId, cancellationToken).As<ChessSessionView>();

    public Task<ComponentResponse<ChessSessionView>> StartAgainAsync(string sessionId, CancellationToken cancellationToken) =>
        Manager.StartAgainAsync(sessionId, cancellationToken).As<ChessSessionView>();

    public Task<ComponentResponse> LeaveSessionAsync(string sessionId, CancellationToken cancellationToken) =>
        Manager.LeaveSessionAsync(sessionId, cancellationToken);
}

public static class ChessSessionsExtensions
{
    public static ChessSessions Chess(this IGameSessionManager manager) => new(manager);
}
