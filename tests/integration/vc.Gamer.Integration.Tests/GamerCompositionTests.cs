using Microsoft.Extensions.DependencyInjection;
using vc.Gamer.Hosting.Composition;
using vc.Gamer.Manager.Catalog.Contract;
using vc.Gamer.Manager.GameSession.Contract;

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
        var sessions = scope.ServiceProvider.GetRequiredService<IGameSessionManager>().Solitaire();

        SolitaireSessionView started = (await sessions.StartSessionAsync(default)).Value!;
        SolitaireSessionView drawn = (await sessions.DrawAsync(started.SessionId, default)).Value!;
        var rejected = await sessions.MoveCardsAsync(started.SessionId, SolitaireSessionPile.Waste, SolitaireSessionPile.Foundation(0), 2, default);

        Assert.Equal(28, started.Tableau.Sum(p => p.Count));
        Assert.Equal(23, drawn.StockCount);
        Assert.False(rejected.Success);
        Assert.Single(rejected.Value!.Waste);
        Assert.False((await other.ServiceProvider.GetRequiredService<IGameSessionManager>().Solitaire().GetViewAsync(started.SessionId, default)).Success);
    }

    [Fact]
    public async Task FiveCardStudThroughTheComposedStackDealsShowsDownAndRedealsIsolatedPerScope()
    {
        await using ServiceProvider provider = Build();
        await using AsyncServiceScope scope = provider.CreateAsyncScope();
        await using AsyncServiceScope other = provider.CreateAsyncScope();
        var sessions = scope.ServiceProvider.GetRequiredService<IGameSessionManager>().FiveCardStud();

        StudSessionView dealt = (await sessions.StartSessionAsync(default)).Value!;
        var early = await sessions.StartAgainAsync(dealt.SessionId, default);
        StudSessionView shown = (await sessions.ShowdownAsync(dealt.SessionId, default)).Value!;
        StudSessionView again = (await sessions.StartAgainAsync(dealt.SessionId, default)).Value!;

        Assert.Equal(10, dealt.PlayerOne.Cards.Concat(dealt.PlayerTwo.Cards).Select(c => c.Name).Distinct().Count());
        Assert.False(early.Success);
        Assert.NotNull(shown.Outcome);
        Assert.NotNull(shown.PlayerOne.Rank);
        Assert.False(again.ShowdownCalled);
        Assert.False((await other.ServiceProvider.GetRequiredService<IGameSessionManager>().FiveCardStud().GetViewAsync(dealt.SessionId, default)).Success);
    }

    [Fact]
    public async Task FullGameThroughTheComposedStackEndsInAWinAndRestarts()
    {
        await using ServiceProvider provider = Build();
        await using AsyncServiceScope scope = provider.CreateAsyncScope();
        var sessions = scope.ServiceProvider.GetRequiredService<IGameSessionManager>().TicTacToe();

        string id = (await sessions.StartSessionAsync(default)).Value!.SessionId;
        TicTacToeSessionView last = null!;
        foreach ((TicTacToeSessionMark mark, string cell) in new[] { (TicTacToeSessionMark.X, "A1"), (TicTacToeSessionMark.O, "A2"), (TicTacToeSessionMark.X, "B1"), (TicTacToeSessionMark.O, "B2"), (TicTacToeSessionMark.X, "C1") })
        {
            last = (await sessions.PlaceMarkAsync(id, mark, new TicTacToeSessionPosition(cell[0], cell[1] - '0'), default)).Value!;
        }

        Assert.Equal(TicTacToeSessionOutcomeKind.Win, last.Outcome!.Kind);
        Assert.True((await sessions.StartAgainAsync(id, default)).Success);
    }

    [Fact]
    public async Task SeparateScopesDoNotSeeEachOthersSessions()
    {
        await using ServiceProvider provider = Build();
        await using AsyncServiceScope first = provider.CreateAsyncScope();
        await using AsyncServiceScope second = provider.CreateAsyncScope();

        string id = (await first.ServiceProvider.GetRequiredService<IGameSessionManager>().TicTacToe().StartSessionAsync(default)).Value!.SessionId;

        Assert.False((await second.ServiceProvider.GetRequiredService<IGameSessionManager>().TicTacToe().GetViewAsync(id, default)).Success);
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

    [Fact]
    public void ComponentsSitInCapabilityFoldersAndFollowTheCallRules()
    {
        string root = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(root, "Gamer.slnx")))
        {
            root = Path.GetDirectoryName(root)!;
        }

        string components = Path.Combine(root, "src", "component");
        foreach (string project in Directory.EnumerateFiles(components, "*.csproj", SearchOption.AllDirectories))
        {
            string name = Path.GetFileNameWithoutExtension(project);
            string[] parts = name.Split('.');
            string[] folders = Path.GetRelativePath(components, project).Split(Path.DirectorySeparatorChar);

            Assert.Equal(5, parts.Length);
            Assert.Contains(parts[4], new[] { "Contract", "Service" });
            Assert.Equal([parts[2].ToLowerInvariant(), parts[3].ToLowerInvariant(), name, name + ".csproj"], folders);

            string type = parts[2];
            string capability = $"{parts[2]}.{parts[3]}";
            foreach (string reference in References(project).Where(r => r.StartsWith("vc.Gamer.", StringComparison.Ordinal)))
            {
                string other = string.Join('.', reference.Split('.').Skip(2).Take(2));
                if (other == capability)
                {
                    continue;
                }

                string allowed = type switch
                {
                    "Access" or "Util" => string.Empty,
                    "Manager" => "Access|Engine|Util",
                    _ => "Util|Manager.GameSession",
                };
                Assert.True(
                    allowed.Split('|').Any(a => a.Length > 0 && (other == a || other.StartsWith(a + ".", StringComparison.Ordinal))),
                    $"{name} must not reference {reference}");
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

