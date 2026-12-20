namespace vc.Gamer.Manager.GameSession.Contract;

public sealed record SolitaireDrawAction : GameAction;

public sealed record SolitaireMoveCardsAction(SolitaireSessionPile Source, SolitaireSessionPile Destination, int Count) : GameAction;

/// <summary>Typed access to Solitaire sessions through the one GameSession manager.</summary>
public readonly record struct SolitaireSessions(IGameSessionManager Manager)
{
    public const string GameKey = "solitaire";

    public Task<ComponentResponse<SolitaireSessionView>> StartSessionAsync(CancellationToken cancellationToken) =>
        Manager.StartSessionAsync(GameKey, cancellationToken).As<SolitaireSessionView>();

    public Task<ComponentResponse<SolitaireSessionView>> DrawAsync(string sessionId, CancellationToken cancellationToken) =>
        Manager.PerformAsync(sessionId, new SolitaireDrawAction(), cancellationToken).As<SolitaireSessionView>();

    public Task<ComponentResponse<SolitaireSessionView>> MoveCardsAsync(string sessionId, SolitaireSessionPile source, SolitaireSessionPile destination, int count, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);
        return Manager.PerformAsync(sessionId, new SolitaireMoveCardsAction(source, destination, count), cancellationToken).As<SolitaireSessionView>();
    }

    public Task<ComponentResponse<SolitaireSessionView>> GetViewAsync(string sessionId, CancellationToken cancellationToken) =>
        Manager.GetViewAsync(sessionId, cancellationToken).As<SolitaireSessionView>();

    public Task<ComponentResponse<IReadOnlyList<GameAction>>> GetLegalActionsAsync(string sessionId, CancellationToken cancellationToken) =>
        Manager.GetLegalActionsAsync(sessionId, cancellationToken);

    public Task<ComponentResponse> ValidateActionAsync(string sessionId, GameAction action, CancellationToken cancellationToken) =>
        Manager.ValidateActionAsync(sessionId, action, cancellationToken);

    public Task<ComponentResponse<SolitaireSessionView>> StartAgainAsync(string sessionId, CancellationToken cancellationToken) =>
        Manager.StartAgainAsync(sessionId, cancellationToken).As<SolitaireSessionView>();

    public Task<ComponentResponse> LeaveSessionAsync(string sessionId, CancellationToken cancellationToken) =>
        Manager.LeaveSessionAsync(sessionId, cancellationToken);
}

public static class SolitaireSessionsExtensions
{
    public static SolitaireSessions Solitaire(this IGameSessionManager manager) => new(manager);
}
