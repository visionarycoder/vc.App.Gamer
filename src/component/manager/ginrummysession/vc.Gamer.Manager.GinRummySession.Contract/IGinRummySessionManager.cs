using vc.Ifx.Component;

namespace vc.Gamer.Manager.GinRummySession.Contract;

/// <summary>
/// One Gin Rummy session for two players sharing one device. Legality, privacy and results come only from the game rules:
/// between turns a hand-over screen hides both hands until the incoming player confirms (CEO decision OQ-08). A rejected
/// request is a failed response that still carries the unchanged <see cref="GinSessionView"/> when the session exists; an
/// unknown session carries no view.
/// </summary>
public interface IGinRummySessionManager
{
    /// <summary>Starts a game from a fresh shuffle: ten cards each, discard turned up, non-dealer first and hidden until confirmed (GIN-BR-001).</summary>
    Task<ComponentResponse<GinSessionView>> StartSessionAsync(CancellationToken cancellationToken);

    /// <summary>The incoming player confirms the hand-over and their hand is shown.</summary>
    Task<ComponentResponse<GinSessionView>> RevealAsync(string sessionId, GinSessionPlayer player, CancellationToken cancellationToken);

    /// <summary>Draws the stock top or the discard top, never one's own discard (GIN-BR-002).</summary>
    Task<ComponentResponse<GinSessionView>> DrawAsync(string sessionId, GinSessionPlayer player, GinSessionDrawSource source, CancellationToken cancellationToken);

    Task<ComponentResponse<GinSessionView>> DiscardAsync(string sessionId, GinSessionPlayer player, int rank, GinSessionSuit suit, CancellationToken cancellationToken);

    /// <summary>Discards the card and ends the hand with deadwood of 10 or fewer (GIN-BR-004, GIN-BR-005).</summary>
    Task<ComponentResponse<GinSessionView>> KnockAsync(string sessionId, GinSessionPlayer player, int rank, GinSessionSuit suit, CancellationToken cancellationToken);

    /// <summary>Discards the card and ends the hand with every remaining card in a meld (GIN-BR-004).</summary>
    Task<ComponentResponse<GinSessionView>> GinAsync(string sessionId, GinSessionPlayer player, int rank, GinSessionSuit suit, CancellationToken cancellationToken);

    Task<ComponentResponse<GinSessionView>> GetViewAsync(string sessionId, CancellationToken cancellationToken);

    /// <summary>Deals the next hand of the same game after a hand that did not end it; the other player deals and scores carry over.</summary>
    Task<ComponentResponse<GinSessionView>> NextHandAsync(string sessionId, CancellationToken cancellationToken);

    /// <summary>Replaces a finished game (a player reached the target) with a fresh game; rejected while a game is in progress.</summary>
    Task<ComponentResponse<GinSessionView>> StartAgainAsync(string sessionId, CancellationToken cancellationToken);

    /// <summary>Discards the session; nothing is recorded or kept.</summary>
    Task<ComponentResponse> LeaveSessionAsync(string sessionId, CancellationToken cancellationToken);
}
