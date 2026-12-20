namespace vc.Gamer.Manager.GameSession.Contract;

public sealed record GinRevealAction(GinSessionPlayer Player) : GameAction;

public sealed record GinDrawAction(GinSessionPlayer Player, GinSessionDrawSource Source) : GameAction;

public sealed record GinDiscardAction(GinSessionPlayer Player, int Rank, GinSessionSuit Suit) : GameAction;

public sealed record GinKnockAction(GinSessionPlayer Player, int Rank, GinSessionSuit Suit) : GameAction;

public sealed record GinDeclareGinAction(GinSessionPlayer Player, int Rank, GinSessionSuit Suit) : GameAction;

public sealed record GinNextHandAction : GameAction;

/// <summary>Typed access to Gin Rummy sessions through the one GameSession manager.</summary>
public readonly record struct GinRummySessions(IGameSessionManager Manager)
{
    public const string GameKey = "gin-rummy";

    public Task<ComponentResponse<GinSessionView>> StartSessionAsync(CancellationToken cancellationToken) =>
        Manager.StartSessionAsync(GameKey, cancellationToken).As<GinSessionView>();

    public Task<ComponentResponse<GinSessionView>> RevealAsync(string sessionId, GinSessionPlayer player, CancellationToken cancellationToken) =>
        Perform(sessionId, new GinRevealAction(player), cancellationToken);

    public Task<ComponentResponse<GinSessionView>> DrawAsync(string sessionId, GinSessionPlayer player, GinSessionDrawSource source, CancellationToken cancellationToken) =>
        Perform(sessionId, new GinDrawAction(player, source), cancellationToken);

    public Task<ComponentResponse<GinSessionView>> DiscardAsync(string sessionId, GinSessionPlayer player, int rank, GinSessionSuit suit, CancellationToken cancellationToken) =>
        Perform(sessionId, new GinDiscardAction(player, rank, suit), cancellationToken);

    public Task<ComponentResponse<GinSessionView>> KnockAsync(string sessionId, GinSessionPlayer player, int rank, GinSessionSuit suit, CancellationToken cancellationToken) =>
        Perform(sessionId, new GinKnockAction(player, rank, suit), cancellationToken);

    public Task<ComponentResponse<GinSessionView>> GinAsync(string sessionId, GinSessionPlayer player, int rank, GinSessionSuit suit, CancellationToken cancellationToken) =>
        Perform(sessionId, new GinDeclareGinAction(player, rank, suit), cancellationToken);

    public Task<ComponentResponse<GinSessionView>> NextHandAsync(string sessionId, CancellationToken cancellationToken) =>
        Perform(sessionId, new GinNextHandAction(), cancellationToken);

    public Task<ComponentResponse<GinSessionView>> GetViewAsync(string sessionId, CancellationToken cancellationToken) =>
        Manager.GetViewAsync(sessionId, cancellationToken).As<GinSessionView>();

    public Task<ComponentResponse<IReadOnlyList<GameAction>>> GetLegalActionsAsync(string sessionId, CancellationToken cancellationToken) =>
        Manager.GetLegalActionsAsync(sessionId, cancellationToken);

    public Task<ComponentResponse> ValidateActionAsync(string sessionId, GameAction action, CancellationToken cancellationToken) =>
        Manager.ValidateActionAsync(sessionId, action, cancellationToken);

    public Task<ComponentResponse<GinSessionView>> StartAgainAsync(string sessionId, CancellationToken cancellationToken) =>
        Manager.StartAgainAsync(sessionId, cancellationToken).As<GinSessionView>();

    public Task<ComponentResponse> LeaveSessionAsync(string sessionId, CancellationToken cancellationToken) =>
        Manager.LeaveSessionAsync(sessionId, cancellationToken);

    private Task<ComponentResponse<GinSessionView>> Perform(string sessionId, GameAction action, CancellationToken cancellationToken) =>
        Manager.PerformAsync(sessionId, action, cancellationToken).As<GinSessionView>();
}

public static class GinRummySessionsExtensions
{
    public static GinRummySessions GinRummy(this IGameSessionManager manager) => new(manager);
}
