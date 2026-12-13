using vc.Gamer.Client.Maui.ViewModels;

namespace vc.Gamer.Client.Maui.Views;

public enum MotionFamily
{
    /// <summary>Solitaire, Gin Rummy and Five-Card Stud: a card is dealt in.</summary>
    Card,

    /// <summary>Tic-Tac-Toe, Checkers and Chess: a piece or mark lands.</summary>
    Board,
}

/// <summary>
/// The motion model for each game family, matching the web client's motion.css.
/// Motion is decoration only and is skipped when the system turns animations off.
/// </summary>
public static class Motion
{
    private const uint CardArriveMs = 220;
    private const uint PieceLandMs = 180;

    public static bool Enabled { get; set; } = SystemAnimationsEnabled();

    public static bool Applies(MotionFamily family, PresentedControl control, bool isBoardSquare) => Enabled && family switch
    {
        MotionFamily.Card => control.Key?.StartsWith("card|", StringComparison.Ordinal) == true,
        _ => isBoardSquare && !string.IsNullOrWhiteSpace(control.Text),
    };

    public static void Arrive(MotionFamily family, VisualElement element)
    {
        element.Opacity = 0;
        element.Loaded += async (_, _) =>
        {
            if (family == MotionFamily.Card)
            {
                element.TranslationY = -12;
                await Task.WhenAll(element.FadeToAsync(1, CardArriveMs, Easing.CubicOut), element.TranslateToAsync(0, 0, CardArriveMs, Easing.CubicOut));
            }
            else
            {
                element.Scale = 0.4;
                await Task.WhenAll(element.FadeToAsync(1, PieceLandMs, Easing.CubicOut), element.ScaleToAsync(1, PieceLandMs, Easing.CubicOut));
            }
        };
    }

    private static bool SystemAnimationsEnabled()
    {
#if WINDOWS
        return new Windows.UI.ViewManagement.UISettings().AnimationsEnabled;
#else
        return true;
#endif
    }
}
