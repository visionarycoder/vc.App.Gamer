using AngleSharp.Dom;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using vc.Gamer.Client.Blazor.Components;
using vc.Gamer.Client.Blazor.Components.Pages;
using vc.Gamer.Hosting.Composition;

namespace vc.Gamer.Client.Blazor.Tests;

public sealed class HelpTests : BunitContext
{
    private static readonly string[] Games = ["tic-tac-toe", "checkers", "chess", "solitaire", "gin-rummy", "five-card-stud"];

    public HelpTests()
    {
        Services.AddGamer();
        Services.AddGamerWebClient();
    }

    [Theory]
    [InlineData("tic-tac-toe")]
    [InlineData("checkers")]
    [InlineData("chess")]
    [InlineData("solitaire")]
    [InlineData("gin-rummy")]
    [InlineData("five-card-stud")]
    public void HelpPageHasOneHeadingThenGoalRulesControlsAndTipsInOrder(string game)
    {
        IRenderedComponent<GameHelpPage> page = Render<GameHelpPage>(p => p.Add(c => c.GameKey, game));

        Assert.Single(page.FindAll("h1"));
        Assert.Equal(["Goal", "Rules", "Controls", "Tips", "First-play hints"], page.FindAll("h2").Select(h => h.TextContent));
        Assert.NotNull(page.Find("nav[aria-label=Help]"));
        Assert.All(page.FindAll("section[aria-labelledby]"), section => Assert.NotNull(page.Find("#" + section.GetAttribute("aria-labelledby"))));
        Assert.NotEmpty(page.FindAll("#help-controls ~ ul li, section ul li"));
    }

    [Fact]
    public void HelpForAnUnknownGameIsAnAlert()
    {
        IRenderedComponent<GameHelpPage> page = Render<GameHelpPage>(p => p.Add(c => c.GameKey, "nope"));

        Assert.Contains("no help", page.Find("[role=alert]").TextContent);
    }

    [Fact]
    public void HomeOffersHelpForEveryGameAndTheLinkIsNamedForItsGame()
    {
        IRenderedComponent<Home> home = Render<Home>();

        IReadOnlyList<IElement> links = home.FindAll("a.help-link");
        Assert.Equal(Games.Select(g => $"/games/{g}/help").Order(), links.Select(a => a.GetAttribute("href")!).Order());
        Assert.Contains(links, a => a.GetAttribute("aria-label") == "How to play Chess");
    }

    [Fact]
    public void FirstOpenShowsADismissibleHintOnceAndRemembersOnlyASeenFlag()
    {
        JSInterop.Setup<string?>("localStorage.getItem", "gamer.firstplay.chess").SetResult(null);
        var setItem = JSInterop.SetupVoid("localStorage.setItem", "gamer.firstplay.chess", "seen");
        setItem.SetVoidResult();
        JSInterop.Mode = JSRuntimeMode.Loose;

        IRenderedComponent<GameHelp> help = Render<GameHelp>(p => p.Add(c => c.GameKey, "chess"));

        help.WaitForAssertion(() => Assert.Contains("First time here?", help.Find("section.coach-mark h2").TextContent));
        Assert.Single(setItem.Invocations);
        Assert.Equal("Got it", help.Find("section.coach-mark button").TextContent);

        help.Find("section.coach-mark button").Click();

        Assert.Empty(help.FindAll("section.coach-mark"));
        Assert.NotNull(help.Find("a.help-link"));
    }

    [Fact]
    public void AGameAlreadySeenShowsNoHint()
    {
        JSInterop.Setup<string?>("localStorage.getItem", "gamer.firstplay.chess").SetResult("seen");
        JSInterop.Mode = JSRuntimeMode.Loose;

        IRenderedComponent<GameHelp> help = Render<GameHelp>(p => p.Add(c => c.GameKey, "chess"));

        Assert.Empty(help.FindAll("section.coach-mark"));
    }

    [Fact]
    public async Task ReplayClearsTheFlagSoTheHintReturns()
    {
        var removeItem = JSInterop.SetupVoid("localStorage.removeItem", "gamer.firstplay.solitaire");
        removeItem.SetVoidResult();
        IRenderedComponent<GameHelpPage> page = Render<GameHelpPage>(p => p.Add(c => c.GameKey, "solitaire"));

        await page.Find("#help-hints ~ button, section button").ClickAsync(new());

        Assert.Single(removeItem.Invocations);
        Assert.Contains("next time", page.Find("[role=status]").TextContent);
    }

    [Fact]
    public async Task OnlyKnownGamesAreEverStored()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        FirstPlayPreference preference = Services.GetRequiredService<FirstPlayPreference>();

        await preference.MarkSeenAsync("../../evil");

        Assert.Empty(JSInterop.Invocations);
        Assert.False(await preference.IsFirstPlayAsync("../../evil"));
    }
}
