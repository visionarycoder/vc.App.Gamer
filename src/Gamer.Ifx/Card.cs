namespace Gamer.Ifx;

/// <summary>A card rank. Ace is low only: it plays A-2-3 and never wraps around.</summary>
public enum Rank
{
    /// <summary>The ace rank.</summary>
    Ace = 1,

    /// <summary>The two rank.</summary>
    Two = 2,

    /// <summary>The three rank.</summary>
    Three = 3,

    /// <summary>The four rank.</summary>
    Four = 4,

    /// <summary>The five rank.</summary>
    Five = 5,

    /// <summary>The six rank.</summary>
    Six = 6,

    /// <summary>The seven rank.</summary>
    Seven = 7,

    /// <summary>The eight rank.</summary>
    Eight = 8,

    /// <summary>The nine rank.</summary>
    Nine = 9,

    /// <summary>The ten rank.</summary>
    Ten = 10,

    /// <summary>The jack rank.</summary>
    Jack = 11,

    /// <summary>The queen rank.</summary>
    Queen = 12,

    /// <summary>The king rank.</summary>
    King = 13,
}

/// <summary>A card suit. Diamonds and Hearts are red; Clubs and Spades are black.</summary>
public enum Suit
{
    /// <summary>Clubs (black).</summary>
    Clubs = 0,

    /// <summary>Diamonds (red).</summary>
    Diamonds = 1,

    /// <summary>Hearts (red).</summary>
    Hearts = 2,

    /// <summary>Spades (black).</summary>
    Spades = 3,
}

/// <summary>A card suit helper.</summary>
public static class Suits
{
    /// <summary>True for Diamonds and Hearts.</summary>
    /// <param name="suit">The suit to classify.</param>
    /// <returns>True when the suit is red.</returns>
    public static bool IsRed(this Suit suit) => suit is Suit.Diamonds or Suit.Hearts;

    /// <summary>The canonical one-letter symbol for the suit (C, D, H, S).</summary>
    /// <param name="suit">The suit to symbolise.</param>
    /// <returns>The symbol.</returns>
    public static string Symbol(this Suit suit) => suit switch
    {
        Suit.Clubs => "C",
        Suit.Diamonds => "D",
        Suit.Hearts => "H",
        Suit.Spades => "S",
        _ => throw new ArgumentOutOfRangeException(nameof(suit)),
    };
}

/// <summary>A card suit display helper.</summary>
public static class Ranks
{
    /// <summary>The canonical display text for the rank (A, 2-10, J, Q, K).</summary>
    /// <param name="rank">The rank to display.</param>
    /// <returns>The display text.</returns>
    public static string Symbol(this Rank rank) => rank switch
    {
        Rank.Ace => "A",
        Rank.Jack => "J",
        Rank.Queen => "Q",
        Rank.King => "K",
        _ when rank >= Rank.Two && rank <= Rank.Ten => ((int)rank).ToString(System.Globalization.CultureInfo.InvariantCulture),
        _ => throw new ArgumentOutOfRangeException(nameof(rank)),
    };
}

/// <summary>One card: a rank and a suit.</summary>
/// <param name="Rank">The card rank.</param>
/// <param name="Suit">The card suit.</param>
public readonly record struct Card(Rank Rank, Suit Suit)
{
    /// <summary>The canonical display text (for example AS or 10H).</summary>
    public string Text => $"{Rank.Symbol()}{Suit.Symbol()}";
}
