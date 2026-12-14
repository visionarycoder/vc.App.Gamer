using Microsoft.JSInterop;

namespace vc.Gamer.Client.Blazor;

/// <summary>The card deck the player chose for this browser. The only value kept is the deck key (security review: no gameplay data in the preference store).</summary>
public sealed class DeckPreference(IJSRuntime js)
{
    public const string DefaultDeck = "heritage";
    private const string StorageKey = "gamer.deck";

    public static IReadOnlyList<(string Key, string Name)> Decks { get; } = [("heritage", "Heritage"), ("midnight", "Midnight")];

    private bool loaded;

    public string Key { get; private set; } = DefaultDeck;

    public event Action? Changed;

    public string BackUrl => $"decks/{Key}/back.png";

    /// <summary>The board art of the chosen theme for a game key such as "chess".</summary>
    public string BoardUrl(string game) => $"boards/{Key}/{game}.png";

    /// <summary>The piece or mark art of the chosen theme, for example ("chess", "white-king") or ("tic-tac-toe", "x").</summary>
    public string PieceUrl(string game, string piece) => $"pieces/{Key}/{game}/{piece}.png";

    /// <summary>Maps a short label such as "10♠" to the face image, or null when the label is not a card.</summary>
    public string? FaceUrl(string label)
    {
        if (label.Length < 2)
        {
            return null;
        }

        string? suit = label[^1] switch { '♠' => "spades", '♥' => "hearts", '♦' => "diamonds", '♣' => "clubs", _ => null };
        string rank = label[..^1].ToLowerInvariant();
        return suit is null || rank is not ("a" or "j" or "q" or "k" or "2" or "3" or "4" or "5" or "6" or "7" or "8" or "9" or "10")
            ? null
            : $"decks/{Key}/{suit}-{rank}.png";
    }

    public async Task LoadAsync()
    {
        if (loaded)
        {
            return;
        }

        loaded = true;
        try
        {
            string? stored = await js.InvokeAsync<string?>("localStorage.getItem", StorageKey);
            if (stored is not null && Decks.Any(deck => deck.Key == stored))
            {
                Key = stored;
                Changed?.Invoke();
            }
        }
        catch (JSException)
        {
        }
        catch (InvalidOperationException)
        {
        }
    }

    public async Task SelectAsync(string key)
    {
        if (Decks.All(deck => deck.Key != key) || key == Key)
        {
            return;
        }

        Key = key;
        Changed?.Invoke();
        try
        {
            await js.InvokeVoidAsync("localStorage.setItem", StorageKey, key);
        }
        catch (JSException)
        {
        }
    }
}
