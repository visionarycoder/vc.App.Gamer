namespace Gamer.Ifx;

/// <summary>
/// A standard 52-card deck with a seeded shuffle, so every deal is reproducible from its seed.
/// Card games draw from this deck; the games own their piles, the deck owns order.
/// </summary>
public sealed class CardDeck
{
    private readonly List<Card> _cards;

    /// <summary>Creates a new 52-card deck shuffled deterministically from the seed.</summary>
    /// <param name="seed">The shuffle seed; the same seed always produces the same order.</param>
    /// <exception cref="ArgumentOutOfRangeException">The seed is negative.</exception>
    public CardDeck(int seed)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(seed);
        _cards = Enumerable.Range(0, 52)
            .Select(i => new Card((Rank)(i / 4 + 1), (Suit)(i % 4)))
            .ToList();
        var shuffle = new Random(seed);
        for (var i = _cards.Count - 1; i > 0; i--)
        {
            var j = shuffle.Next(i + 1);
            (_cards[i], _cards[j]) = (_cards[j], _cards[i]);
        }
    }

    /// <summary>The number of cards still in the deck.</summary>
    public int Count => _cards.Count;

    /// <summary>True when no cards remain.</summary>
    public bool IsEmpty => _cards.Count == 0;

    /// <summary>Removes and returns the top card.</summary>
    /// <returns>The drawn card.</returns>
    /// <exception cref="InvalidOperationException">The deck is empty.</exception>
    public Card Draw()
    {
        if (_cards.Count == 0)
        {
            throw new InvalidOperationException("The deck is empty.");
        }

        var card = _cards[^1];
        _cards.RemoveAt(_cards.Count - 1);
        return card;
    }

    /// <summary>The current order, top card last. A copy; mutating it does not affect the deck.</summary>
    public IReadOnlyList<Card> Order => _cards.AsReadOnly();
}
