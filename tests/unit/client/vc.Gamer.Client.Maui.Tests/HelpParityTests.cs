using Bunit;
using Microsoft.Extensions.DependencyInjection;
using vc.Gamer.Client.Blazor;
using vc.Gamer.Client.Blazor.Components.Pages;
using vc.Gamer.Client.Maui.ViewModels;
using vc.Gamer.Hosting.Composition;
using vc.Gamer.Manager.Catalog.Contract;
using MauiHelp = vc.Gamer.Client.Maui.ViewModels.HelpContent;
using WebHelp = vc.Gamer.Client.Blazor.HelpContent;

namespace vc.Gamer.Client.Maui.Tests;

/// <summary>Both clients show the same rules text from the Catalog Manager (UI-AC-12) and offer help and a first-play hint for every game.</summary>
public sealed class HelpParityTests : BunitContext
{
    private static readonly string[] Games = ["tic-tac-toe", "checkers", "solitaire", "gin-rummy", "five-card-stud", "chess"];

    public HelpParityTests()
    {
        Services.AddGamer();
        Services.AddGamerWebClient();
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Theory]
    [InlineData("tic-tac-toe")]
    [InlineData("checkers")]
    [InlineData("solitaire")]
    [InlineData("gin-rummy")]
    [InlineData("five-card-stud")]
    [InlineData("chess")]
    public async Task SameHeadingsAndRulesTextInBothClients(string game)
    {
        HelpViewModel model = new(Services.GetRequiredService<ICatalogManager>(), game);
        await model.LoadAsync(default);
        IRenderedComponent<GameHelpPage> page = Render<GameHelpPage>(p => p.Add(c => c.GameKey, game));

        Assert.Equal(model.Sections.Select(s => s.Heading), page.FindAll("h2").Select(h => h.TextContent).Where(h => h != "First-play hints"));
        Assert.StartsWith("How to play", model.Title);
        Assert.Equal(page.Find("h1").TextContent, model.Title);
        foreach (HelpSection section in model.Sections.Where(s => s.Heading != "Controls"))
        {
            Assert.Contains(section.Lines.Single(), page.Markup.Replace("&#39;", "'"));
        }
    }

    [Fact]
    public async Task EveryGameHasControlsAndACoachMarkInBothClients()
    {
        foreach (string game in Games)
        {
            Assert.True(MauiHelp.IsKnown(game));
            Assert.NotEmpty(MauiHelp.Controls(game));
            Assert.NotEmpty(MauiHelp.CoachMark(game));
            Assert.True(WebHelp.IsKnown(game));
            HelpViewModel model = new(Services.GetRequiredService<ICatalogManager>(), game);
            await model.LoadAsync(default);
            Assert.Equal(["Goal", "Rules", "Controls", "Tips"], model.Sections.Select(s => s.Heading));
        }
    }

    [Fact]
    public async Task UnknownGameFailsAndHelpIsNotInventedForIt()
    {
        HelpViewModel model = new(Services.GetRequiredService<ICatalogManager>(), "nope");

        await model.LoadAsync(default);

        Assert.True(model.Failed);
        Assert.Empty(model.Sections);
    }

    [Fact]
    public void FirstPlayHintShowsOnceDismissesAndReplays()
    {
        FakeStore store = new();
        FirstPlayCoach coach = new(store, "chess");

        coach.Open();
        Assert.True(coach.IsVisible);
        Assert.Equal(MauiHelp.CoachMark("chess"), coach.Text);
        coach.Dismiss();
        Assert.False(coach.IsVisible);

        FirstPlayCoach again = new(store, "chess");
        again.Open();
        Assert.False(again.IsVisible);

        again.Replay();
        again.Open();
        Assert.True(again.IsVisible);
        Assert.Equal(["chess"], store.Seen);
    }

    [Fact]
    public void AnUnknownGameNeverPromptsOrStores()
    {
        FakeStore store = new();
        FirstPlayCoach coach = new(store, "../x");

        coach.Open();
        coach.Replay();

        Assert.False(coach.IsVisible);
        Assert.Empty(store.Seen);
    }

    private sealed class FakeStore : IFirstPlayStore
    {
        public HashSet<string> Seen { get; } = [];

        public bool IsSeen(string gameKey) => Seen.Contains(gameKey);

        public void MarkSeen(string gameKey) => Seen.Add(gameKey);

        public void Reset(string gameKey) => Seen.Remove(gameKey);
    }
}
