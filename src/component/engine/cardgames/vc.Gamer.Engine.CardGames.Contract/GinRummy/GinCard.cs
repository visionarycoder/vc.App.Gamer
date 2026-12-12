namespace vc.Gamer.Engine.CardGames.Contract.GinRummy;

/// <summary>The suits in canonical deck order.</summary>
public enum GinSuit
{
    Clubs,
    Diamonds,
    Hearts,
    Spades,
}

/// <summary>A playing card; <paramref name="Rank"/> is 1 (Ace, low only) to 13 (King).</summary>
public sealed record GinCard(int Rank, GinSuit Suit);

/// <summary>A card as a viewer sees it. <paramref name="Name"/> is the accessible name such as "Seven of Hearts"; <paramref name="Label"/> is the short form such as "7♥".</summary>
public sealed record GinCardView(GinCard Card, string Label, string Name);

/// <summary>Fixed facts of the game (CEO decisions OQ-17 and OQ-18).</summary>
public static class GinRules
{
    public const int DeckSize = 52;
    public const int HandSize = 10;

    /// <summary>The most deadwood points a hand may have when it knocks (GIN-BR-004).</summary>
    public const int KnockLimit = 10;

    public const int GinBonus = 25;
    public const int UndercutBonus = 25;

    /// <summary>The score at which a game ends (GIN-BR-006).</summary>
    public const int TargetScore = 100;
}
