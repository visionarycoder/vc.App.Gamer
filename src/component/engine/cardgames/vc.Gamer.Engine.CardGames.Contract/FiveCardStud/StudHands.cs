namespace vc.Gamer.Engine.CardGames.Contract.FiveCardStud;

/// <summary>Hand categories, weakest first, so a higher value beats a lower one (FCS-BR-002).</summary>
public enum StudHandCategory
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

/// <summary>
/// The value of a five-card hand. <paramref name="Ranks"/> are the comparison ranks in order of importance, Ace high as 14:
/// repeated ranks first (higher count first, then higher rank), then the kickers high to low. A straight or straight flush has
/// one entry, its high card, and the wheel (A-2-3-4-5) is five-high. <paramref name="Description"/> is a sentence fragment
/// such as "Kings over Fours" with its category, for example "Full house, Kings over Fours".
/// </summary>
public sealed record StudHandValue(StudHandCategory Category, IReadOnlyList<int> Ranks, string Description);
