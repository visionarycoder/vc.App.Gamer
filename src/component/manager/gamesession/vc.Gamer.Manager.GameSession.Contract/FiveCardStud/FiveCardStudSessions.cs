namespace vc.Gamer.Manager.GameSession.Contract;

public sealed record StudShowdownAction : GameAction;

/// <summary>Typed access to Five-Card Stud sessions through the one GameSession manager.</summary>
public readonly record struct FiveCardStudSessions(IGameSessionManager Manager)
{
    public const string GameKey = "five-card-stud";

    public Task<ComponentResponse<StudSessionView>> StartSessionAsync(CancellationToken cancellationToken) =>
        Manager.StartSessionAsync(GameKey, cancellationToken).As<StudSessionView>();

    public Task<ComponentResponse<StudSessionView>> ShowdownAsync(string sessionId, CancellationToken cancellationToken) =>
        Manager.PerformAsync(sessionId, new StudShowdownAction(), cancellationToken).As<StudSessionView>();

    public Task<ComponentResponse<StudSessionView>> GetViewAsync(string sessionId, CancellationToken cancellationToken) =>
        Manager.GetViewAsync(sessionId, cancellationToken).As<StudSessionView>();

    public Task<ComponentResponse<StudSessionView>> StartAgainAsync(string sessionId, CancellationToken cancellationToken) =>
        Manager.StartAgainAsync(sessionId, cancellationToken).As<StudSessionView>();

    public Task<ComponentResponse> LeaveSessionAsync(string sessionId, CancellationToken cancellationToken) =>
        Manager.LeaveSessionAsync(sessionId, cancellationToken);
}

public static class FiveCardStudSessionsExtensions
{
    public static FiveCardStudSessions FiveCardStud(this IGameSessionManager manager) => new(manager);
}
