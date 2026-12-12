using Microsoft.Extensions.DependencyInjection;
using vc.Gamer.Hosting.Composition;
using vc.Gamer.Manager.Catalog.Contract;
using vc.Gamer.Manager.FiveCardStudSession.Contract;
using vc.Gamer.Manager.SolitaireSession.Contract;
using vc.Gamer.Manager.TicTacToeSession.Contract;

namespace vc.Gamer.Integration.Tests;

public sealed class GamerCompositionTests
{
    [Fact]
    public async Task CatalogListsAllSixGamesAvailable()
    {
        await using ServiceProvider provider = Build();
        await using AsyncServiceScope scope = provider.CreateAsyncScope();

        var entries = (await scope.ServiceProvider.GetRequiredService<ICatalogManager>().ListGamesAsync(default)).Value!;

        Assert.Equal(["tic-tac-toe", "checkers", "solitaire", "gin-rummy", "five-card-stud", "chess"], entries.Where(e => e.Availability == GameAvailability.Available).Select(e => e.GameKey));
        Assert.DoesNotContain(entries, e => e.Availability == GameAvailability.Planned);
    }

    [Fact]
    public async Task SolitaireSessionThroughTheComposedStackDrawsRejectsAndIsIsolatedPerScope()
    {
        await using ServiceProvider provider = Build();
        await using AsyncServiceScope scope = provider.CreateAsyncScope();
        await using AsyncServiceScope other = provider.CreateAsyncScope();
        var sessions = scope.ServiceProvider.GetRequiredService<ISolitaireSessionManager>();

        SolitaireSessionView started = (await sessions.StartSessionAsync(default)).Value!;
        SolitaireSessionView drawn = (await sessions.DrawAsync(started.SessionId, default)).Value!;
        var rejected = await sessions.MoveCardsAsync(started.SessionId, SolitaireSessionPile.Waste, SolitaireSessionPile.Foundation(0), 2, default);

        Assert.Equal(28, started.Tableau.Sum(p => p.Count));
        Assert.Equal(23, drawn.StockCount);
        Assert.False(rejected.Success);
        Assert.Single(rejected.Value!.Waste);
        Assert.False((await other.ServiceProvider.GetRequiredService<ISolitaireSessionManager>().GetViewAsync(started.SessionId, default)).Success);
    }

    [Fact]
    public async Task FiveCardStudThroughTheComposedStackDealsShowsDownAndRedealsIsolatedPerScope()
    {
        await using ServiceProvider provider = Build();
        await using AsyncServiceScope scope = provider.CreateAsyncScope();
        await using AsyncServiceScope other = provider.CreateAsyncScope();
        var sessions = scope.ServiceProvider.GetRequiredService<IFiveCardStudSessionManager>();

        StudSessionView dealt = (await sessions.StartSessionAsync(default)).Value!;
        var early = await sessions.StartAgainAsync(dealt.SessionId, default);
        StudSessionView shown = (await sessions.ShowdownAsync(dealt.SessionId, default)).Value!;
        StudSessionView again = (await sessions.StartAgainAsync(dealt.SessionId, default)).Value!;

        Assert.Equal(10, dealt.PlayerOne.Cards.Concat(dealt.PlayerTwo.Cards).Select(c => c.Name).Distinct().Count());
        Assert.False(early.Success);
        Assert.NotNull(shown.Outcome);
        Assert.NotNull(shown.PlayerOne.Rank);
        Assert.False(again.ShowdownCalled);
        Assert.False((await other.ServiceProvider.GetRequiredService<IFiveCardStudSessionManager>().GetViewAsync(dealt.SessionId, default)).Success);
    }

    [Fact]
    public async Task FullGameThroughTheComposedStackEndsInAWinAndRestarts()
    {
        await using ServiceProvider provider = Build();
        await using AsyncServiceScope scope = provider.CreateAsyncScope();
        var sessions = scope.ServiceProvider.GetRequiredService<ITicTacToeSessionManager>();

        string id = (await sessions.StartSessionAsync(default)).Value!.SessionId;
        SessionView last = null!;
        foreach ((SessionMark mark, string cell) in new[] { (SessionMark.X, "A1"), (SessionMark.O, "A2"), (SessionMark.X, "B1"), (SessionMark.O, "B2"), (SessionMark.X, "C1") })
        {
            last = (await sessions.PlaceMarkAsync(id, mark, new SessionPosition(cell[0], cell[1] - '0'), default)).Value!;
        }

        Assert.Equal(SessionOutcomeKind.Win, last.Outcome!.Kind);
        Assert.True((await sessions.StartAgainAsync(id, default)).Success);
    }

    [Fact]
    public async Task SeparateScopesDoNotSeeEachOthersSessions()
    {
        await using ServiceProvider provider = Build();
        await using AsyncServiceScope first = provider.CreateAsyncScope();
        await using AsyncServiceScope second = provider.CreateAsyncScope();

        string id = (await first.ServiceProvider.GetRequiredService<ITicTacToeSessionManager>().StartSessionAsync(default)).Value!.SessionId;

        Assert.False((await second.ServiceProvider.GetRequiredService<ITicTacToeSessionManager>().GetViewAsync(id, default)).Success);
    }

    [Fact]
    public void ProjectsReferenceOnlyContractsAcrossComponents()
    {
        string root = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(root, "Gamer.slnx")))
        {
            root = Path.GetDirectoryName(root)!;
        }

        foreach (string project in Directory.EnumerateFiles(Path.Combine(root, "src", "component"), "*.csproj", SearchOption.AllDirectories))
        {
            string owner = ComponentOf(project);
            foreach (string reference in References(project))
            {
                if (!reference.StartsWith("vc.Gamer.", StringComparison.Ordinal) || ComponentOf(reference) == owner)
                {
                    continue;
                }

                Assert.EndsWith(".Contract", reference, StringComparison.Ordinal);
            }
        }

        foreach (string client in Directory.EnumerateFiles(Path.Combine(root, "src", "client"), "*.csproj", SearchOption.AllDirectories))
        {
            foreach (string reference in References(client))
            {
                Assert.True(reference.EndsWith(".Contract", StringComparison.Ordinal) || reference.StartsWith("vc.Gamer.Hosting.", StringComparison.Ordinal), reference);
            }
        }
    }

    private static ServiceProvider Build() => new ServiceCollection().AddGamer().BuildServiceProvider(validateScopes: true);

    private static string ComponentOf(string projectName)
    {
        string name = Path.GetFileNameWithoutExtension(projectName);
        return name.EndsWith(".Contract", StringComparison.Ordinal) ? name[..^9] : name.EndsWith(".Service", StringComparison.Ordinal) ? name[..^8] : name;
    }

    private static IEnumerable<string> References(string project) =>
        System.Xml.Linq.XDocument.Load(project).Descendants("ProjectReference")
            .Select(r => Path.GetFileNameWithoutExtension(((string)r.Attribute("Include")!).Replace('\\', '/')));
}

