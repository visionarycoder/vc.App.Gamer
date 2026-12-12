namespace vc.Gamer.Engine.CardGames.Contract.FiveCardStud;

/// <summary>The suits in canonical deck order.</summary>
public enum StudSuit
{
    Clubs,
    Diamonds,
    Hearts,
    Spades,
}

/// <summary>A playing card; <paramref name="Rank"/> is 1 (Ace) to 13 (King).</summary>
public sealed record StudCard(int Rank, StudSuit Suit);

/// <summary>
/// A card as a viewer sees it. <paramref name="Name"/> is the accessible name such as "Seven of Hearts"; <paramref name="Label"/>
/// is the short form such as "7♥".
/// </summary>
public sealed record StudCardView(StudCard Card, string Label, string Name);

/// <summary>Fixed facts of the game.</summary>
public static class StudDeck
{
    public const int Size = 52;
    public const int HandSize = 5;
}
