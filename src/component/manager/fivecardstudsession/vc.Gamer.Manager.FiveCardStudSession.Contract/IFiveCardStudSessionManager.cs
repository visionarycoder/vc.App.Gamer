using vc.Ifx.Component;

namespace vc.Gamer.Manager.FiveCardStudSession.Contract;

/// <summary>
/// One Five-Card Stud session for two players sharing a device. Dealing, ranking and results come only from the game rules.
/// A rejected request is a failed response that still carries the unchanged <see cref="StudSessionView"/> when the session
/// exists; an unknown session carries no view.
/// </summary>
public interface IFiveCardStudSessionManager
{
    /// <summary>Deals five face-up cards to each player from a fresh shuffle (FCS-BR-001).</summary>
    Task<ComponentResponse<StudSessionView>> StartSessionAsync(CancellationToken cancellationToken);

    /// <summary>Calls the showdown: both hands are ranked and the winner, or the tie, is announced (FCS-BR-002, FCS-BR-003).</summary>
    Task<ComponentResponse<StudSessionView>> ShowdownAsync(string sessionId, CancellationToken cancellationToken);

    Task<ComponentResponse<StudSessionView>> GetViewAsync(string sessionId, CancellationToken cancellationToken);

    /// <summary>Replaces a shown-down hand with a fresh deal; rejected while a dealt hand awaits its showdown (FCS-BR-005).</summary>
    Task<ComponentResponse<StudSessionView>> StartAgainAsync(string sessionId, CancellationToken cancellationToken);

    /// <summary>Discards the session; nothing is recorded or kept.</summary>
    Task<ComponentResponse> LeaveSessionAsync(string sessionId, CancellationToken cancellationToken);
}
