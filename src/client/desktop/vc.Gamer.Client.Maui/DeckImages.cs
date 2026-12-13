namespace vc.Gamer.Client.Maui;

/// <summary>The card deck the player chose. Only the deck key is stored in preferences (security review: no gameplay data in the preference store).</summary>
internal static class DeckImages
{
    private const string PreferenceKey = "gamer.deck";
    public const string DefaultDeck = "heritage";

    public static IReadOnlyList<(string Key, string Name)> Decks { get; } = [("heritage", "Heritage"), ("midnight", "Midnight")];

    public static string Key
    {
        get
        {
            string stored = Preferences.Default.Get(PreferenceKey, DefaultDeck);
            return Decks.Any(deck => deck.Key == stored) ? stored : DefaultDeck;
        }
        set
        {
            if (Decks.Any(deck => deck.Key == value))
            {
                Preferences.Default.Set(PreferenceKey, value);
            }
        }
    }

    /// <summary>Maps a short label such as "10♠" to the face image of the chosen deck, or null when the label is not a card.</summary>
    public static ImageSource? Face(string label)
    {
        string? name = FaceName(label);
        return name is null ? null : ImageSource.FromFile($"deck_{Key}_{name}.png");
    }

    public static string? FaceName(string label)
    {
        if (label.Length < 2)
        {
            return null;
        }

        string? suit = label[^1] switch { (char)0x2660 => "spades", (char)0x2665 => "hearts", (char)0x2666 => "diamonds", (char)0x2663 => "clubs", _ => null };
        string rank = label[..^1].ToLowerInvariant();
        return suit is null || rank is not ("a" or "j" or "q" or "k" or "2" or "3" or "4" or "5" or "6" or "7" or "8" or "9" or "10")
            ? null
            : $"{suit}_{rank}";
    }
}
