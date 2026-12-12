namespace vc.Gamer.Engine.SolitaireRefereeing.Contract;

public enum SolitaireOutcomeKind
{
    Win,
    Stuck,
}

/// <summary>The result of a finished game. <paramref name="Reason"/> is <see cref="SolitaireOutcomeReasons.AllCardsOnFoundations"/>, <see cref="SolitaireOutcomeReasons.NoLegalMoveAfterThirdPass"/> or <see cref="SolitaireOutcomeReasons.NoLegalMove"/>.</summary>
public sealed record SolitaireOutcome(SolitaireOutcomeKind Kind, string Reason);

public static class SolitaireOutcomeReasons
{
    public const string AllCardsOnFoundations = "AllCardsOnFoundations";
    public const string NoLegalMoveAfterThirdPass = "NoLegalMoveAfterThirdPass";

    /// <summary>Stuck with the stock and waste both empty before the third pass.</summary>
    public const string NoLegalMove = "NoLegalMove";
}
