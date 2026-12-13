using vc.Gamer.Client.Blazor;
using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using vc.Gamer.Client.Blazor.Components.Pages;
using vc.Gamer.Hosting.Composition;
using vc.Gamer.Util.Randomness.Contract;
using vc.Gamer.Util.Randomness.Service;

namespace vc.Gamer.Client.Blazor.Tests;

public sealed class GinRummyJourneyTests : BunitContext
{
    private const string Ranks = "A23456789TJQK";
    private const string Suits = "CDHS";

    public GinRummyJourneyTests()
    {
        Services.AddGamer();
        Services.AddGamerWebClient();
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    private static int Index(string token) => (Suits.IndexOf(token[1], StringComparison.Ordinal) * 13) + Ranks.IndexOf(token[0], StringComparison.Ordinal);

    // Player One takes the even positions, Player Two the odd ones, then the turned-up card, then the stock beginning with KS.
    private static int[] Deal(string one, string two, string discard)
    {
        List<int> order = [];
        string[] a = one.Split(' ');
        string[] b = two.Split(' ');
        for (int i = 0; i < 10; i++)
        {
            order.Add(Index(a[i]));
            order.Add(Index(b[i]));
        }

        order.Add(Index(discard));
        order.Add(Index("KS"));
        order.AddRange(Enumerable.Range(0, 52).Where(n => !order.Contains(n)));
        return [.. order];
    }

    private IRenderedComponent<GinRummy> Start(int[]? arrangement = null)
    {
        Services.AddSingleton<IRandomnessUtil>(new FixtureRandomnessUtil(arrangement ?? [.. Enumerable.Range(0, 52)]));
        IRenderedComponent<GinRummy> page = Render<GinRummy>();
        page.Find("button.action").Click();
        return page;
    }

    private static void Reveal(IRenderedComponent<GinRummy> page) => page.Find("section[aria-label=Hand-over] button.action").Click();

    private static void ClickAction(IRenderedComponent<GinRummy> page, string prefix) =>
        page.FindAll("div.actions button").Single(b => b.TextContent.StartsWith(prefix, StringComparison.Ordinal)).Click();

    // GIN-AC-01, GIN-BR-007
    [Fact]
    public void TheDealStartsOnAHandOverScreenThatShowsNoCards()
    {
        IRenderedComponent<GinRummy> page = Start();

        Assert.Empty(page.FindAll("button.card"));
        Assert.Contains("Pass the device to Player One", page.Find("section[aria-label=Hand-over]").TextContent);
        Assert.Contains("Show Player One's hand", page.Find("section[aria-label=Hand-over] button.action").TextContent);
        Assert.Contains("31 cards left", page.Find("button.pile").TextContent);
        Assert.NotNull(page.Find("[role=status]"));
        Assert.NotNull(page.Find("[role=alert]"));
        Assert.All(page.FindAll("button.pile"), b => Assert.True(b.HasAttribute("disabled")));
    }

    // GIN-AC-02, GIN-AC-03
    [Fact]
    public void RevealShowsTenLabelledCardsDrawGivesElevenAndDiscardingHidesTheHandAgain()
    {
        IRenderedComponent<GinRummy> page = Start();

        Reveal(page);
        Assert.Equal(10, page.FindAll("button.card").Count);
        Assert.All(page.FindAll("button.card"), b => Assert.Matches(" of (Clubs|Diamonds|Hearts|Spades), (in a meld|deadwood)$", b.GetAttribute("aria-label")));
        Assert.Equal("false", page.FindAll("button.card")[0].GetAttribute("aria-pressed"));

        page.FindAll("button.pile")[0].Click();
        Assert.Equal(11, page.FindAll("button.card").Count);
        Assert.All(page.FindAll("div.actions button"), b => Assert.True(b.HasAttribute("disabled")));

        page.FindAll("button.card")[0].Click();
        Assert.Equal("true", page.FindAll("button.card")[0].GetAttribute("aria-pressed"));
        page.Find("body, div.gin").KeyDown(new KeyboardEventArgs { Key = "Escape" });
        Assert.Equal("false", page.FindAll("button.card")[0].GetAttribute("aria-pressed"));

        page.FindAll("button.card")[0].Click();
        ClickAction(page, "Discard");

        Assert.Empty(page.FindAll("button.card"));
        Assert.Contains("Pass the device to Player Two", page.Find("section[aria-label=Hand-over]").TextContent);
    }

    // GIN-AC-05
    [Fact]
    public void AKnockThatIsNotAllowedShowsTheReasonAndKeepsTheHandOnScreen()
    {
        IRenderedComponent<GinRummy> page = Start();
        Reveal(page);
        page.FindAll("button.pile")[0].Click();
        page.FindAll("button.card")[0].Click();

        ClickAction(page, "Knock");

        Assert.False(string.IsNullOrWhiteSpace(page.Find("[role=alert]").TextContent));
        Assert.Equal(11, page.FindAll("button.card").Count);
    }

    // GIN-AC-05, GIN-AC-06
    [Fact]
    public void AKnockEndsTheHandShowsBothHandsAndTheNextHandButtonDealsAgain()
    {
        IRenderedComponent<GinRummy> page = Start(Deal("9C 9D 9H 2S 3S 4S 5S 8D AC AD", "KC QD JH TS 8C 6D 4H 3C 2D 7S", "7H"));
        Reveal(page);
        page.FindAll("button.pile")[0].Click();
        page.FindAll("button.card").Single(b => b.GetAttribute("aria-label")!.StartsWith("King of Spades", StringComparison.Ordinal)).Click();

        ClickAction(page, "Knock");

        Assert.Empty(page.FindAll("button.card"));
        Assert.Contains("Hand over", page.Find("section[aria-label='Hand result'] h2").TextContent);
        Assert.Equal(2, page.FindAll("section[aria-label='Hand result'] [role=group]").Count);
        Assert.Contains("60", page.Find("[role=status]").TextContent);

        page.Find("section[aria-label='Hand result'] button.action").Click();
        Assert.Contains("Pass the device to Player Two", page.Find("section[aria-label=Hand-over]").TextContent);
    }
}
