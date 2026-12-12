namespace vc.Gamer.Client.Maui.ViewModels;

/// <summary>One activatable (or, with a null key, read-only) element the page draws, with the name a screen reader announces.</summary>
/// <param name="Key">Stable identifier, also the UI automation id; null for a read-only element.</param>
/// <param name="Text">Visible text.</param>
/// <param name="Name">Accessible name announced by a screen reader.</param>
/// <param name="Tone">Colour family such as red, black, white; null for neutral.</param>
/// <param name="IsPressed">Selected state.</param>
/// <param name="IsHighlighted">Legal destination, winning line or king in check.</param>
/// <param name="IsEnabled">Whether it can be activated.</param>
/// <param name="IsDark">Dark board square.</param>
public sealed record PresentedControl(
    string? Key,
    string Text,
    string Name,
    string? Tone = null,
    bool IsPressed = false,
    bool IsHighlighted = false,
    bool IsEnabled = true,
    bool IsDark = false);
