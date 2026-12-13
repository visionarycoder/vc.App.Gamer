using vc.Gamer.Client.Maui.ViewModels;

namespace vc.Gamer.Client.Maui.Views;

/// <summary>Draws one game's board from its view model and keeps keyboard focus sensible across redraws.</summary>
public abstract class GameRenderer
{
    private readonly Dictionary<string, VisualElement> targets = [];
    private string? firstKey;
    private string? lastActivated;
    private readonly HashSet<string> shown = [];

    public View Render()
    {
        targets.Clear();
        firstKey = null;
        if (shown.Count > 512)
        {
            shown.Clear();
        }

        return Build();
    }

    /// <summary>Moves focus to the requested element, or back to the element the player last used.</summary>
    public void RestoreFocus(string? requested)
    {
        string? key = requested == FocusTargets.First ? firstKey : requested ?? lastActivated;
        if (key is not null && targets.TryGetValue(key, out VisualElement? element) && element.IsEnabled)
        {
            element.Focus();
        }
    }

    /// <summary>The game family whose shared motion model this renderer uses.</summary>
    protected abstract MotionFamily Family { get; }

    protected abstract View Build();

    protected Button Action(PresentedControl control, Func<Task> onActivated, double size = 0)
    {
        Button button = new()
        {
            Text = control.Text,
            IsEnabled = control.IsEnabled,
            AutomationId = control.Key,
        };
        SemanticProperties.SetDescription(button, control.Name);
        if (control.Key?.StartsWith("card|", StringComparison.Ordinal) == true && DeckImages.Face(control.Text) is { } face)
        {
            button.Text = string.Empty;
            button.ImageSource = face;
            button.Padding = 0;
        }

        if (size > 0)
        {
            button.WidthRequest = size;
            button.HeightRequest = size;
            button.Padding = 0;
            button.FontSize = size * 0.45;
        }

        Style(button, control, size > 0);
        button.Clicked += async (_, _) =>
        {
            lastActivated = control.Key;
            await onActivated();
        };
        if (control.Key is not null && Motion.Applies(Family, control, size > 0) && shown.Add(control.Key + "|" + control.Text))
        {
            Motion.Arrive(Family, button);
        }

        if (control.Key is not null)
        {
            targets[control.Key] = button;
            firstKey ??= control.IsEnabled ? control.Key : null;
        }

        return button;
    }

    protected Label Text(PresentedControl control, double fontSize = 16)
    {
        Label label = new() { Text = control.Text, FontSize = fontSize, TextColor = ToneColor(control.Tone) ?? Colors.Black };
        SemanticProperties.SetDescription(label, control.Name);
        return label;
    }

    protected static Label Heading(string text, int level = 2)
    {
        Label label = new() { Text = text, FontSize = level == 2 ? 20 : 24, FontAttributes = FontAttributes.Bold };
        SemanticProperties.SetHeadingLevel(label, level == 2 ? SemanticHeadingLevel.Level2 : SemanticHeadingLevel.Level1);
        return label;
    }

    protected static Label Paragraph(string text)
    {
        Label label = new() { Text = text };
        SemanticProperties.SetDescription(label, text);
        return label;
    }

    private static Color? ToneColor(string? tone) => tone switch
    {
        "red" or "x" => Color.FromArgb("#B00020"),
        "black" or "o" => Color.FromArgb("#101010"),
        "white" => Colors.White,
        _ => null,
    };

    private static void Style(Button button, PresentedControl control, bool isBoardSquare)
    {
        // Pieces, cards and cells use a light surface so the tone colours stay legible; plain actions keep the accent style.
        bool isSurface = isBoardSquare || control.Tone is not null || control.IsDark || control.Key?.StartsWith("card|", StringComparison.Ordinal) == true;
        if (!isSurface)
        {
            return;
        }

        button.BackgroundColor = control.IsHighlighted ? Color.FromArgb("#FFE680") : control.IsDark ? Color.FromArgb("#4F6D8F") : Color.FromArgb("#F2F2F2");
        button.TextColor = ToneColor(control.Tone) ?? Colors.Black;
        button.BorderColor = control.IsPressed ? Colors.Black : Color.FromArgb("#808080");
        button.BorderWidth = control.IsPressed ? 4 : 1;
    }
}
