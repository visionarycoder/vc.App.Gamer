using Microsoft.Extensions.Logging;
using vc.Gamer.Hosting.Composition;

namespace vc.Gamer.Client.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        MauiAppBuilder builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>().ConfigureFonts(fonts => fonts.AddFont("FluentSystemIcons-Regular.ttf", FluentIcons.FontAlias));

        // The client composes the Managers, Engines and Access in-process; no server or endpoint is involved.
        builder.Services.AddGamer();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
