namespace vc.Gamer.Client.Maui.ViewModels;

/// <summary>The one-time first-play hint of a game: offered once, recorded when shown, dismissible, and replayable from the help page.</summary>
/// <param name="store">Where the seen flags are kept.</param>
/// <param name="gameKey">Catalog game key.</param>
public sealed class FirstPlayCoach(IFirstPlayStore store, string gameKey)
{
    public bool IsVisible { get; private set; }

    public string Text => HelpContent.IsKnown(gameKey) ? HelpContent.CoachMark(gameKey) : string.Empty;

    /// <summary>Shows the hint when the game has not shown it before and records that it was shown.</summary>
    public void Open()
    {
        if (!HelpContent.IsKnown(gameKey) || store.IsSeen(gameKey))
        {
            return;
        }

        store.MarkSeen(gameKey);
        IsVisible = true;
    }

    public void Dismiss() => IsVisible = false;

    /// <summary>Makes the hint show again the next time the game opens.</summary>
    public void Replay()
    {
        if (HelpContent.IsKnown(gameKey))
        {
            store.Reset(gameKey);
        }
    }
}
