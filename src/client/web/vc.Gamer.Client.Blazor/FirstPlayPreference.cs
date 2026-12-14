using Microsoft.JSInterop;

namespace vc.Gamer.Client.Blazor;

/// <summary>Whether this browser has already shown a game's first-play hint. The only value kept per game is the word "seen" (security review: no gameplay data in the preference store).</summary>
public sealed class FirstPlayPreference(IJSRuntime js)
{
    private const string StoragePrefix = "gamer.firstplay.";
    private const string Seen = "seen";

    /// <summary>True when the hint for the game has not been shown yet. Unknown games and an unreadable store never prompt.</summary>
    public async Task<bool> IsFirstPlayAsync(string gameKey)
    {
        if (!HelpContent.IsKnown(gameKey))
        {
            return false;
        }

        try
        {
            return await js.InvokeAsync<string?>("localStorage.getItem", StoragePrefix + gameKey) != Seen;
        }
        catch (JSException)
        {
            return false;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    public Task MarkSeenAsync(string gameKey) => WriteAsync(gameKey, "localStorage.setItem", [StoragePrefix + gameKey, Seen]);

    /// <summary>Makes the hint show again the next time the game opens.</summary>
    public Task ResetAsync(string gameKey) => WriteAsync(gameKey, "localStorage.removeItem", [StoragePrefix + gameKey]);

    private async Task WriteAsync(string gameKey, string identifier, object?[] args)
    {
        if (!HelpContent.IsKnown(gameKey))
        {
            return;
        }

        try
        {
            await js.InvokeVoidAsync(identifier, args);
        }
        catch (JSException)
        {
        }
        catch (InvalidOperationException)
        {
        }
    }
}
