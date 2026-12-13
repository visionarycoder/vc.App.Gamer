using System.Diagnostics;
using System.Net.Sockets;
using Microsoft.Playwright;

namespace vc.Gamer.Client.Blazor.UiTests;

/// <summary>Starts the built web client on a free port and one Chromium for the tests.</summary>
public sealed class WebClientFixture : IAsyncLifetime
{
    private Process? server;
    private IPlaywright? playwright;

    public System.Text.StringBuilder Log { get; } = new();

    public string BaseUrl { get; private set; } = string.Empty;

    public IBrowser Browser { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        int port = FreePort();
        BaseUrl = $"http://127.0.0.1:{port}";
        string project = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "..", "src", "client", "web", "vc.Gamer.Client.Blazor"));
        ProcessStartInfo start = new("dotnet", $"run --no-build --project \"{project}\" --urls {BaseUrl}")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        start.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";
        server = Process.Start(start) ?? throw new InvalidOperationException("The web client did not start.");
        _ = server.StandardOutput.ReadToEndAsync();
        _ = server.StandardError.ReadToEndAsync();

        using HttpClient http = new();
        for (int attempt = 0; attempt < 60; attempt++)
        {
            try
            {
                if ((await http.GetAsync(BaseUrl)).IsSuccessStatusCode)
                {
                    break;
                }
            }
            catch (HttpRequestException)
            {
                await Task.Delay(500);
            }
        }

        playwright = await Playwright.CreateAsync();
        Browser = await playwright.Chromium.LaunchAsync();
    }

    public async Task DisposeAsync()
    {
        if (Browser is not null)
        {
            await Browser.CloseAsync();
        }

        playwright?.Dispose();
        if (server is { HasExited: false })
        {
            server.Kill(entireProcessTree: true);
        }
    }

    private static int FreePort()
    {
        using TcpListener listener = new(System.Net.IPAddress.Loopback, 0);
        listener.Start();
        return ((System.Net.IPEndPoint)listener.LocalEndpoint).Port;
    }
}

[CollectionDefinition("web")]
public sealed class WebCollection : ICollectionFixture<WebClientFixture>;
