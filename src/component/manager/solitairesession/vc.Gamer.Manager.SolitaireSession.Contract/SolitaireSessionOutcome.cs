namespace vc.Gamer.Manager.SolitaireSession.Contract;

public enum SolitaireSessionOutcomeKind
{
    Win,
    Stuck,
}

/// <summary>The result the rules reported, unaltered; <paramref name="Reason"/> is a stable name such as NoLegalMoveAfterThirdPass.</summary>
public sealed record SolitaireSessionOutcome(SolitaireSessionOutcomeKind Kind, string Reason);
