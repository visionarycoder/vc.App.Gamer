using vc.Gamer.Client.Blazor;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using vc.Gamer.Client.Blazor.Components.Pages;
using vc.Gamer.Hosting.Composition;
using vc.Gamer.Manager.GameSession.Contract;
using vc.Gamer.Util.Randomness.Contract;
using vc.Gamer.Util.Randomness.Service;
using vc.Ifx.Component;

namespace vc.Gamer.Client.Blazor.Tests;

public sealed class FiveCardStudJourneyTests : BunitContext
{
    public FiveCardStudJourneyTests()
    {
        Services.AddGamer();
        Services.AddGamerWebClient();
        Services.AddSingleton<IRandomnessUtil>(new FixtureRandomnessUtil([.. Enumerable.Range(0, 52)]));
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    private IRenderedComponent<FiveCardStud> Deal()
    {
        IRenderedComponent<FiveCardStud> page = Render<FiveCardStud>();
        page.Find("button.action").Click();
        return page;
    }

    // FCS-AC-01
    [Fact]
    public void DealShowsTwoLabelledHandsOfFiveFaceUpCardsWithTextNames()
    {
        IRenderedComponent<FiveCardStud> page = Deal();

        Assert.Equal(["Player One", "Player Two"], page.FindAll("section:not(.coach-mark) h2").Select(h => h.TextContent));
        Assert.Equal(5, page.FindAll("ul[aria-label='Player One cards'] li").Count);
        Assert.Equal(5, page.FindAll("ul[aria-label='Player Two cards'] li").Count);
        Assert.Contains("Ace of Clubs", page.Find("ul[aria-label='Player One cards'] li").TextContent);
        Assert.Equal(10, page.FindAll("li.stud-card").Select(li => li.TextContent).Distinct().Count());
        Assert.Equal("Showdown", page.Find("button.action").TextContent);
        Assert.NotNull(page.Find("[role=status]"));
        Assert.NotNull(page.Find("[role=alert]"));
        Assert.Empty(page.FindAll(".stud-rank"));
    }

    // FCS-AC-02, FCS-AC-03
    [Fact]
    public void ShowdownAnnouncesTheWinnerRanksBothHandsAndOffersANewDeal()
    {
        IRenderedComponent<FiveCardStud> page = Deal();

        page.Find("button.action").Click();

        Assert.StartsWith("Player One wins", page.Find("[role=status]").TextContent, StringComparison.Ordinal);
        Assert.Equal("Player One (winner)", page.Find("#stud-one").TextContent);
        Assert.Equal("Player Two", page.Find("#stud-two").TextContent);
        Assert.Equal(["Flush, Ace high", "Flush, Ten high"], page.FindAll(".stud-rank").Select(p => p.TextContent));
        Assert.Equal("New deal", page.Find("button.action").TextContent);
        Assert.Single(page.FindAll("section.winner"));
    }

    [Fact]
    public void NewDealStartsAFreshHandWithoutRanks()
    {
        IRenderedComponent<FiveCardStud> page = Deal();
        page.Find("button.action").Click();

        page.Find("button.action").Click();

        Assert.Equal("Showdown", page.Find("button.action").TextContent);
        Assert.Empty(page.FindAll(".stud-rank"));
        Assert.Empty(page.FindAll("section.winner"));
    }

    // FCS-AC-04
    [Fact]
    public void TieIsAnnouncedWithTheSplitPotAndNeitherHandIsMarkedWinner()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddGamerWebClient();
        context.Services.AddSingleton<IGameSessionManager>(new TieManager());
        IRenderedComponent<FiveCardStud> page = context.Render<FiveCardStud>();
        page.Find("button.action").Click();
        page.Find("button.action").Click();

        Assert.Contains("split equally", page.Find("[role=status]").TextContent, StringComparison.Ordinal);
        Assert.Equal("Player One (tie, split pot)", page.Find("#stud-one").TextContent);
        Assert.Equal(2, page.FindAll("section.tied").Count);
        Assert.Empty(page.FindAll("section.winner"));
    }

    // FCS-AC-05 (single client built; the deterministic render is the checkable part)
    [Fact]
    public void SameDealRendersIdenticalMarkup()
    {
        string first = Play(Deal());
        string second = Play(Deal());

        Assert.Equal(first, second);

        static string Play(IRenderedComponent<FiveCardStud> page)
        {
            page.Find("button.action").Click();
            return System.Text.RegularExpressions.Regex.Replace(page.Markup, " blazor:[\\w:]+=\"[^\"]*\"", "");
        }
    }

    private sealed class TieManager : IGameSessionManager
    {
        private bool shown;

        public Task<ComponentResponse<GameSessionView>> StartSessionAsync(string gameKey, CancellationToken cancellationToken) => Task.FromResult(Result());

        public Task<ComponentResponse<GameSessionView>> PerformAsync(string sessionId, GameAction action, CancellationToken cancellationToken)
        {
            shown = true;
            return Task.FromResult(Result());
        }

        public Task<ComponentResponse<GameSessionView>> GetViewAsync(string sessionId, CancellationToken cancellationToken) => Task.FromResult(Result());

        public Task<ComponentResponse<IReadOnlyList<GameAction>>> GetLegalActionsAsync(string sessionId, CancellationToken cancellationToken) => throw new NotSupportedException();

        public Task<ComponentResponse> ValidateActionAsync(string sessionId, GameAction action, CancellationToken cancellationToken) => throw new NotSupportedException();

        public Task<ComponentResponse<GameSessionView>> StartAgainAsync(string sessionId, CancellationToken cancellationToken) => Task.FromResult(Result());
        public Task<ComponentResponse> LeaveSessionAsync(string sessionId, CancellationToken cancellationToken) => Task.FromResult(new ComponentResponse(true));

        private static StudSessionHand Hand(StudSessionRank? rank) => new(
            [.. new[] { StudSessionSuit.Clubs, StudSessionSuit.Diamonds, StudSessionSuit.Hearts, StudSessionSuit.Spades, StudSessionSuit.Clubs }.Select((suit, i) => new StudSessionCard(i + 2, suit, $"{i + 2}", $"Card {i + 2}"))],
            rank);

        private ComponentResponse<GameSessionView> Result()
        {
            StudSessionRank? rank = shown ? new StudSessionRank(StudSessionHandCategory.HighCard, "High card, Six") : null;
            return new(true, new StudSessionView(
                "s",
                shown,
                Hand(rank),
                Hand(rank),
                shown ? new StudSessionOutcome(StudSessionOutcomeKind.Tie, "EqualHands") : null,
                shown ? "Tie: the pot is split equally." : "Both hands are dealt face up."));
        }
    }
}
