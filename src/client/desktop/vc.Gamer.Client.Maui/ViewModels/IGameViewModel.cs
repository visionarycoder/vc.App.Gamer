namespace vc.Gamer.Client.Maui.ViewModels;

/// <summary>What a game page needs from its view model, independent of the game.</summary>
public interface IGameViewModel : IAsyncDisposable
{
    /// <summary>Raised after any change the page must redraw.</summary>
    event EventHandler? Changed;

    /// <summary>True once a session has started.</summary>
    bool IsStarted { get; }

    /// <summary>The Manager's status text, or empty before a session starts.</summary>
    string StatusLine { get; }

    /// <summary>The reason the last action was rejected, or null.</summary>
    string? Rejection { get; }

    /// <summary>Key of the element that should receive keyboard focus after the next draw, or null.</summary>
    string? FocusKey { get; }

    /// <summary>Clears a pending selection (Escape key); does nothing for games without selection.</summary>
    void CancelSelection();

    /// <summary>Starts the first session.</summary>
    Task StartAsync();
}
