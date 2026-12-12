using vc.Ifx.Component;

namespace vc.Gamer.Manager.SolitaireSession.Contract;

/// <summary>
/// One Solitaire session for one player. Legality and results come only from the game rules. A rejected request is a failed
/// response that still carries the unchanged <see cref="SolitaireSessionView"/> when the session exists; an unknown session
/// carries no view.
/// </summary>
public interface ISolitaireSessionManager
{
    /// <summary>Deals a new game from a fresh shuffle (SOL-BR-001).</summary>
    Task<ComponentResponse<SolitaireSessionView>> StartSessionAsync(CancellationToken cancellationToken);

    /// <summary>Draws one card from the stock to the waste, or turns the waste over when the stock is empty (SOL-BR-002).</summary>
    Task<ComponentResponse<SolitaireSessionView>> DrawAsync(string sessionId, CancellationToken cancellationToken);

    /// <summary>Moves <paramref name="count"/> cards from the top of <paramref name="source"/> to <paramref name="destination"/> (SOL-BR-003 to 006).</summary>
    Task<ComponentResponse<SolitaireSessionView>> MoveCardsAsync(string sessionId, SolitaireSessionPile source, SolitaireSessionPile destination, int count, CancellationToken cancellationToken);

    Task<ComponentResponse<SolitaireSessionView>> GetViewAsync(string sessionId, CancellationToken cancellationToken);

    /// <summary>Replaces a won or stuck game with a fresh deal; rejected while a game is in progress (SOL-BR-007).</summary>
    Task<ComponentResponse<SolitaireSessionView>> StartAgainAsync(string sessionId, CancellationToken cancellationToken);

    /// <summary>Discards the session; nothing is recorded or kept.</summary>
    Task<ComponentResponse> LeaveSessionAsync(string sessionId, CancellationToken cancellationToken);
}
