using vc.Gamer.Client.Blazor;
using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using vc.Gamer.Client.Blazor.Components.Pages;
using vc.Gamer.Hosting.Composition;
using vc.Gamer.Manager.GameSession.Contract;
using vc.Gamer.Util.Randomness.Contract;
using vc.Gamer.Util.Randomness.Service;
using vc.Ifx.Component;

namespace vc.Gamer.Client.Blazor.Tests;

public sealed class SolitaireJourneyTests : BunitContext
{
    public SolitaireJourneyTests()
    {
        Services.AddGamer();
        Services.AddGamerWebClient();
        Services.AddSingleton<IRandomnessUtil>(new FixtureRandomnessUtil([.. Enumerable.Range(0, 52)]));
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    private IRenderedComponent<Solitaire> Deal()
    {
        IRenderedComponent<Solitaire> page = Render<Solitaire>();
        page.Find("button.action").Click();
        return page;
    }

    // SOL-AC-01
    [Fact]
    public void DealShowsSevenLabelledPilesFourFoundationsAndTheStockWithTextLabels()
    {
        IRenderedComponent<Solitaire> page = Deal();

        Assert.Equal(7, page.FindAll("section[aria-label=Tableau] > div").Count);
        Assert.Equal(4, page.FindAll("section[aria-label=Foundations] > div").Count);
        Assert.Equal("Draw a card, 24 in stock", page.Find("button.sol-stock").TextContent);
        Assert.Equal(28, page.FindAll("section[aria-label=Tableau] .sol-card").Count);
        Assert.All(page.FindAll("section[aria-label=Tableau] button"), b => Assert.Contains("Tableau pile", b.GetAttribute("aria-label")));
        Assert.NotNull(page.Find("[role=status]"));
        Assert.NotNull(page.Find("[role=alert]"));
    }

    // SOL-AC-02
    [Fact]
    public void DrawingMovesACardToTheWaste()
    {
        IRenderedComponent<Solitaire> page = Deal();

        page.Find("button.sol-stock").Click();

        Assert.Equal("Draw a card, 23 in stock", page.Find("button.sol-stock").TextContent);
        Assert.Single(page.FindAll("button[aria-label$='Waste']"));
    }

    // SOL-AC-03, SOL-AC-04
    [Fact]
    public void SelectingAnAceThenAFoundationMovesIt()
    {
        IRenderedComponent<Solitaire> page = Deal();

        page.Find("button[aria-label$='Tableau pile 1']").Click();
        Assert.Equal("true", page.Find("button[aria-label$='selected']").GetAttribute("aria-pressed"));

        page.FindAll("button.sol-target").Single(b => b.TextContent.EndsWith("Foundation 1", StringComparison.Ordinal)).Click();

        Assert.Single(page.FindAll("button[aria-label$='Foundation 1']"));
        Assert.Empty(page.FindAll("button.sol-target"));
        Assert.Contains("Tableau pile 1, empty", page.Markup);
    }

    [Fact]
    public void OnlyLegalTargetsAreHighlightedForTheSelectedCard()
    {
        IRenderedComponent<Solitaire> page = Deal();

        page.Find("button[aria-label$='Tableau pile 1']").Click();

        string[] legal = [.. page.FindAll("button.sol-target.legal").Select(b => b.TextContent)];
        Assert.Contains(legal, text => text.EndsWith("Foundation 1", StringComparison.Ordinal));
        Assert.DoesNotContain(legal, text => text.EndsWith("Tableau pile 2", StringComparison.Ordinal));
        Assert.Contains("Tableau pile 2", string.Join("|", page.FindAll("button.sol-target").Select(b => b.TextContent)));
    }

    // SOL-AC-03, SOL-AC-05
    [Fact]
    public void RejectedMoveIsAnnouncedInTheAlertRegionAndNothingMoves()
    {
        IRenderedComponent<Solitaire> page = Deal();
        page.Find("button[aria-label$='Tableau pile 1']").Click();

        page.FindAll("button.sol-target").Single(b => b.TextContent.EndsWith("Tableau pile 2", StringComparison.Ordinal)).Click();

        Assert.NotEmpty(page.Find("[role=alert]").TextContent);
        Assert.Equal(7, page.FindAll("section[aria-label=Tableau] > div").Count(d => d.QuerySelector(".sol-card") is not null));
        Assert.Contains("Ace", page.Find("section[aria-label=Tableau] > div").InnerHtml);
    }

    [Fact]
    public void EscapeClearsTheSelection()
    {
        IRenderedComponent<Solitaire> page = Deal();
        page.Find("button[aria-label$='Tableau pile 1']").Click();

        page.Find("section[aria-label=Tableau]").ParentElement!.KeyDown(new KeyboardEventArgs { Key = "Escape" });

        Assert.Empty(page.FindAll("button[aria-pressed=true]"));
        Assert.Empty(page.FindAll("button.sol-target"));
    }

    // SOL-AC-06
    [Fact]
    public void WonAndStuckViewsAreAnnouncedAndOfferANewDeal()
    {
        foreach ((SolitaireSessionOutcome outcome, string status) in new[]
        {
            (new SolitaireSessionOutcome(SolitaireSessionOutcomeKind.Win, "AllCardsOnFoundations"), "You won"),
            (new SolitaireSessionOutcome(SolitaireSessionOutcomeKind.Stuck, "NoLegalMoveAfterThirdPass"), "No legal moves"),
        })
        {
            using var context = new BunitContext();
            context.JSInterop.Mode = JSRuntimeMode.Loose;
            context.Services.AddGamerWebClient();
            context.Services.AddSingleton<IGameSessionManager>(new StubManager(outcome, status));
            IRenderedComponent<Solitaire> page = context.Render<Solitaire>();
            page.Find("button.action").Click();

            Assert.Equal(status, page.Find("[role=status]").TextContent.Trim());
            Assert.Equal("New deal", page.Find("button.action").TextContent);
            Assert.True(page.Find("button.sol-stock").HasAttribute("disabled"));
            page.Find("button.action").Click();
            Assert.Equal(2, ((StubManager)context.Services.GetRequiredService<IGameSessionManager>()).Deals);
        }
    }

    // SOL-AC-07 (single client built; the deterministic render is the checkable part)
    [Fact]
    public void SameDealAndActionsRenderIdenticalMarkup()
    {
        string first = Play(Deal());
        string second = Play(Deal());

        Assert.Equal(first, second);

        static string Play(IRenderedComponent<Solitaire> page)
        {
            page.Find("button.sol-stock").Click();
            page.Find("button[aria-label$='Tableau pile 1']").Click();
            page.FindAll("button.sol-target").Single(b => b.TextContent.EndsWith("Tableau pile 3", StringComparison.Ordinal)).Click();
            return System.Text.RegularExpressions.Regex.Replace(page.Markup, " blazor:\\w+=\"\\d+\"", "");
        }
    }

    private sealed class StubManager(SolitaireSessionOutcome outcome, string status) : IGameSessionManager
    {
        public int Deals { get; private set; }

        public Task<ComponentResponse<GameSessionView>> StartSessionAsync(string gameKey, CancellationToken cancellationToken)
        {
            Deals++;
            return Task.FromResult(Result());
        }

        public Task<ComponentResponse<GameSessionView>> PerformAsync(string sessionId, GameAction action, CancellationToken cancellationToken) => Task.FromResult(Result());

        public Task<ComponentResponse<GameSessionView>> GetViewAsync(string sessionId, CancellationToken cancellationToken) => Task.FromResult(Result());

        public Task<ComponentResponse<IReadOnlyList<GameAction>>> GetLegalActionsAsync(string sessionId, CancellationToken cancellationToken) => throw new NotSupportedException();

        public Task<ComponentResponse> ValidateActionAsync(string sessionId, GameAction action, CancellationToken cancellationToken) => throw new NotSupportedException();

        public Task<ComponentResponse<GameSessionView>> StartAgainAsync(string sessionId, CancellationToken cancellationToken)
        {
            Deals++;
            return Task.FromResult(Result());
        }
        public Task<ComponentResponse> LeaveSessionAsync(string sessionId, CancellationToken cancellationToken) => Task.FromResult(new ComponentResponse(true));

        private ComponentResponse<GameSessionView> Result() => new(true, new SolitaireSessionView(
            "s", 3, 3, 0, [], [.. Enumerable.Range(0, 7).Select(_ => (IReadOnlyList<SolitaireSessionCard>)[])], [.. Enumerable.Range(0, 4).Select(_ => (IReadOnlyList<SolitaireSessionCard>)[])], outcome, status));
    }
}
