namespace vc.Gamer.Manager.GameSession.Contract;

public enum StudSessionOutcomeKind
{
    PlayerOneWins,
    PlayerTwoWins,

    /// <summary>Equal hands: the pot is split equally.</summary>
    Tie,
}

/// <summary>The result the rules reported, unaltered; <paramref name="Reason"/> is a stable name such as HigherKickers or EqualHands.</summary>
public sealed record StudSessionOutcome(StudSessionOutcomeKind Kind, string Reason);

/// <summary>
/// Everything a client shows for one session: both hands, whether the showdown has been called, the result once it has,
/// and a status sentence.
/// </summary>
public sealed record StudSessionView(
    string SessionId,
    bool ShowdownCalled,
    StudSessionHand PlayerOne,
    StudSessionHand PlayerTwo,
    StudSessionOutcome? Outcome,
    string Status) : GameSessionView(SessionId, Status);
