using vc.Gamer.Access.GameState.Contract;
using vc.Gamer.Access.GameState.Service;
using vc.Gamer.Engine.FiveCardStudRefereeing.Service;
using vc.Gamer.Manager.FiveCardStudSession.Contract;
using vc.Gamer.Manager.FiveCardStudSession.Service;
using vc.Gamer.Util.Randomness.Service;
using vc.Ifx.Component;

namespace vc.Gamer.Manager.FiveCardStudSession.Tests;

public sealed class FiveCardStudSessionManagerTests
{
    private readonly GameStateAccess access = new();

    private FiveCardStudSessionManager ManagerWith(ulong seed) => new(new FiveCardStudRefereeingEngine(), access, new SeededRandomnessUtil(seed));

    private static T Ok<T>(ComponentResponse<T> response)
    {
        Assert.True(response.Success, string.Join(',', response.ErrorsCollection.Select(e => e.Code.Value)));
        return response.Value!;
    }

    private static string Describe(StudSessionView view) =>
        string.Join(' ', view.PlayerOne.Cards.Select(c => c.Name)) + " / " + string.Join(' ', view.PlayerTwo.Cards.Select(c => c.Name)) + $" / {view.ShowdownCalled}";

    // FCS-AC-01
    [Fact]
    public async Task StartDealsFiveFaceUpCardsToEachPlayerFromOneShuffle()
    {
        StudSessionView view = Ok(await ManagerWith(1).StartSessionAsync(default));

        Assert.Equal(5, view.PlayerOne.Cards.Count);
        Assert.Equal(5, view.PlayerTwo.Cards.Count);
        Assert.Equal(10, view.PlayerOne.Cards.Concat(view.PlayerTwo.Cards).Select(c => c.Name).Distinct().Count());
        Assert.False(view.ShowdownCalled);
        Assert.Null(view.PlayerOne.Rank);
        Assert.Null(view.Outcome);
    }

    [Fact]
    public async Task DealComesFromTheRandomnessUtilityNotTheEngine()
    {
        var manager = new FiveCardStudSessionManager(new FiveCardStudRefereeingEngine(), access, new FixtureRandomnessUtil([.. Enumerable.Range(0, 52)]));

        StudSessionView view = Ok(await manager.StartSessionAsync(default));

        Assert.Equal(["Ace of Clubs", "Three of Clubs", "Five of Clubs", "Seven of Clubs", "Nine of Clubs"], view.PlayerOne.Cards.Select(c => c.Name));
        Assert.Equal("A\u2663", view.PlayerOne.Cards[0].Label);
    }

    [Fact]
    public async Task UnavailableArrangementIsAFaultAndNoSessionIsCreated()
    {
        var manager = new FiveCardStudSessionManager(new FiveCardStudRefereeingEngine(), access, new FixtureRandomnessUtil([0, 1]));

        var response = await manager.StartSessionAsync(default);

        Assert.False(response.Success);
        Assert.Equal(StudSessionReasonCodes.ArrangementUnavailable, Assert.Single(response.FaultsCollection).Code.Value);
    }

    // FCS-AC-02, FCS-AC-03
    [Fact]
    public async Task ShowdownRanksBothHandsAndNamesTheWinner()
    {
        FiveCardStudSessionManager manager = ManagerWith(2);
        string id = Ok(await access.CreateAsync("five-card-stud", "phase=dealt;one=KS KH 4D 4C 9S;two=AS AH 2D 5C 7S", default)).Key.Value;

        StudSessionView view = Ok(await manager.ShowdownAsync(id, default));

        Assert.True(view.ShowdownCalled);
        Assert.Equal(StudSessionHandCategory.TwoPair, view.PlayerOne.Rank!.Category);
        Assert.Equal(StudSessionHandCategory.OnePair, view.PlayerTwo.Rank!.Category);
        Assert.Equal(new StudSessionOutcome(StudSessionOutcomeKind.PlayerOneWins, "HigherCategory"), view.Outcome);
        Assert.True(Ok(await manager.GetViewAsync(id, default)).ShowdownCalled);
    }

    // FCS-AC-04
    [Fact]
    public async Task IdenticalRanksAreAnnouncedAsATieWithASplitPot()
    {
        FiveCardStudSessionManager manager = ManagerWith(3);
        string id = Ok(await access.CreateAsync("five-card-stud", "phase=dealt;one=AS KH 9D 5C 2S;two=AC KD 9H 5S 2D", default)).Key.Value;

        StudSessionView view = Ok(await manager.ShowdownAsync(id, default));

        Assert.Equal(new StudSessionOutcome(StudSessionOutcomeKind.Tie, "EqualHands"), view.Outcome);
        Assert.Contains("split equally", view.Status, StringComparison.Ordinal);
    }

    // FCS-BR-005
    [Fact]
    public async Task StartAgainIsRefusedBeforeTheShowdownAndDealsANewHandAfterIt()
    {
        FiveCardStudSessionManager manager = ManagerWith(4);
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        StudSessionView before = Ok(await manager.GetViewAsync(id, default));

        var refused = await manager.StartAgainAsync(id, default);
        Assert.False(refused.Success);
        Assert.Equal(StudSessionReasonCodes.HandInProgress, Assert.Single(refused.ErrorsCollection).Code.Value);
        Assert.Equal(Describe(before), Describe(refused.Value!));

        Ok(await manager.ShowdownAsync(id, default));
        StudSessionView again = Ok(await manager.StartAgainAsync(id, default));

        Assert.False(again.ShowdownCalled);
        Assert.Null(again.Outcome);
        Assert.NotEqual(Describe(before), Describe(again));
    }

    [Fact]
    public async Task SecondShowdownIsRejectedWithTheUnchangedView()
    {
        FiveCardStudSessionManager manager = ManagerWith(5);
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        StudSessionView shown = Ok(await manager.ShowdownAsync(id, default));

        var again = await manager.ShowdownAsync(id, default);

        Assert.False(again.Success);
        Assert.Equal(StudSessionReasonCodes.AlreadyShown, Assert.Single(again.ErrorsCollection).Code.Value);
        Assert.Equal(shown.Outcome, again.Value!.Outcome);
    }

    [Fact]
    public async Task UnknownAndLeftSessionsAreReported()
    {
        FiveCardStudSessionManager manager = ManagerWith(6);
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;

        Assert.Equal(StudSessionReasonCodes.UnknownSession, Assert.Single((await manager.ShowdownAsync("nope", default)).ErrorsCollection).Code.Value);
        Assert.True((await manager.LeaveSessionAsync(id, default)).Success);
        Assert.False((await manager.GetViewAsync(id, default)).Success);
        Assert.False((await manager.LeaveSessionAsync(id, default)).Success);
    }

    [Fact]
    public async Task CorruptStoredStateIsAFault()
    {
        string id = Ok(await access.CreateAsync("five-card-stud", "garbage", default)).Key.Value;

        var response = await ManagerWith(7).GetViewAsync(id, default);

        Assert.False(response.Success);
        Assert.Equal(StudSessionReasonCodes.StateInvalid, Assert.Single(response.FaultsCollection).Code.Value);
    }

    // FCS-AC-05 (deterministic part: the same arrangement gives identical hands and results)
    [Fact]
    public async Task SameSeedGivesIdenticalHandsAndResults()
    {
        async Task<string> Play()
        {
            var manager = new FiveCardStudSessionManager(new FiveCardStudRefereeingEngine(), new GameStateAccess(), new SeededRandomnessUtil(77));
            string id = Ok(await manager.StartSessionAsync(default)).SessionId;
            StudSessionView shown = Ok(await manager.ShowdownAsync(id, default));
            return Describe(shown) + shown.Status;
        }

        Assert.Equal(await Play(), await Play());
    }
}
