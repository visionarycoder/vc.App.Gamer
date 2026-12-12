namespace vc.Gamer.Manager.FiveCardStudSession.Contract;

public enum StudSessionSuit
{
    Clubs,
    Diamonds,
    Hearts,
    Spades,
}

/// <summary>
/// A card as the players see it. <paramref name="Rank"/> is 1 (Ace) to 13 (King); <paramref name="Name"/> is the accessible
/// name such as "Seven of Hearts"; <paramref name="Label"/> is the short form such as "7♥".
/// </summary>
public sealed record StudSessionCard(int Rank, StudSessionSuit Suit, string Label, string Name);

/// <summary>The hand categories, weakest first.</summary>
public enum StudSessionHandCategory
{
    HighCard,
    OnePair,
    TwoPair,
    ThreeOfAKind,
    Straight,
    Flush,
    FullHouse,
    FourOfAKind,
    StraightFlush,
}

/// <summary>A hand's rank as the rules reported it, with a sentence such as "Full house, Kings over Fours".</summary>
public sealed record StudSessionRank(StudSessionHandCategory Category, string Description);

/// <summary>One player's five cards in dealt order; <paramref name="Rank"/> is set only after the showdown.</summary>
public sealed record StudSessionHand(IReadOnlyList<StudSessionCard> Cards, StudSessionRank? Rank);
