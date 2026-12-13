namespace vc.Gamer.Client.Maui;

/// <summary>Glyphs of the vendored Fluent System Icons font (MIT, microsoft/fluentui-system-icons); every use carries an accessible name on its control.</summary>
internal static class FluentIcons
{
    public const string FontAlias = "FluentIcons";

    public const string Games = "\uF451";
    public const string ArrowLeft = "\uF15C";

    public static FontImageSource Image(string glyph)
    {
        FontImageSource source = new() { FontFamily = FontAlias, Glyph = glyph, Size = 20 };
        source.SetAppTheme(FontImageSource.ColorProperty, Colors.White, Color.FromArgb("#0A0A0A"));
        return source;
    }
}
