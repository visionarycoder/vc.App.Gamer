using vc.Gamer.Access.GameState.Service;
using vc.Gamer.Engine.GinRummyRefereeing.Service;
using vc.Gamer.Manager.GinRummySession.Contract;
using vc.Gamer.Manager.GinRummySession.Service;
using vc.Gamer.Util.Randomness.Service;
using vc.Ifx.Component;

namespace vc.Gamer.Manager.GinRummySession.Tests;

public sealed class GinRummySessionManagerTests
{
    private readonly GameStateAccess access = new();

    private GinRummySessionManager ManagerWith(ulong seed) => new(new GinRummyRefereeingEngine(), access, new SeededRandomnessUtil(seed));

    private GinRummySessionManager Identity() => new(new GinRummyRefereeingEngine(), access, new FixtureRandomnessUtil([.. Enumerable.Range(0, 52)]));

    private static T Ok<T>(ComponentResponse<T> response)
    {
        Assert.True(response.Success, string.Join(',', response.ErrorsCollection.Select(e => e.Code.Value)));
        return response.Value!;
    }

    private static void Rejected(ComponentResponse<GinSessionView> response, string code)
    {
        Assert.False(response.Success);
        Assert.Equal(code, Assert.Single(response.ErrorsCollection).Code.Value);
    }

    private static string Describe(GinSessionView view) => $"{view.Phase}|{view.Active}|{view.StockCount}|{view.DiscardTop?.Name}|{view.HandHidden}";

    // GIN-AC-01
    [Fact]
    public async Task StartDealsHiddenHandsWithThirtyOneInStockAndTheNonDealerToPlay()
    {
        GinSessionView view = Ok(await Identity().StartSessionAsync(default));

        Assert.Equal(GinSessionPhase.InPlay, view.Phase);
        Assert.Equal(GinSessionPlayer.One, view.Active);
        Assert.True(view.HandHidden);
        Assert.Null(view.ActiveHand);
        Assert.Equal(10, view.HandSizeOne);
        Assert.Equal(10, view.HandSizeTwo);
        Assert.Equal(31, view.StockCount);
        Assert.Equal(8, view.DiscardTop!.Rank);
        Assert.Equal(100, view.TargetScore);
    }

    [Fact]
    public async Task DealComesFromTheRandomnessUtilityAndSameSeedGivesTheSameDeal()
    {
        GinSessionView a = Ok(await ManagerWith(7).StartSessionAsync(default));
        GinSessionView b = Ok(await ManagerWith(7).StartSessionAsync(default));
        GinSessionView fixedDeal = Ok(await Identity().StartSessionAsync(default));

        Assert.Equal(Describe(a), Describe(b));
        Assert.Equal(8, fixedDeal.DiscardTop!.Rank);
    }

    // GIN-BR-007
    [Fact]
    public async Task RevealShowsOnlyTheActivePlayersHandAndDiscardingHidesItAgain()
    {
        GinRummySessionManager manager = Identity();
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;

        Rejected(await manager.DrawAsync(id, GinSessionPlayer.One, GinSessionDrawSource.Stock, default), "GIN-HAND-HIDDEN");
        Rejected(await manager.RevealAsync(id, GinSessionPlayer.Two, default), "GIN-NOT-YOUR-TURN");

        GinSessionView shown = Ok(await manager.RevealAsync(id, GinSessionPlayer.One, default));
        Assert.False(shown.HandHidden);
        Assert.Equal(10, shown.ActiveHand!.Cards.Count);

        GinSessionView drawn = Ok(await manager.DrawAsync(id, GinSessionPlayer.One, GinSessionDrawSource.Stock, default));
        Assert.Equal(11, drawn.ActiveHand!.Cards.Count);
        Assert.Equal(30, drawn.StockCount);

        GinSessionCard card = drawn.ActiveHand.Cards[0].Card;
        GinSessionView next = Ok(await manager.DiscardAsync(id, GinSessionPlayer.One, card.Rank, card.Suit, default));
        Assert.True(next.HandHidden);
        Assert.Null(next.ActiveHand);
        Assert.Equal(GinSessionPlayer.Two, next.Active);
        Assert.Equal(card.Name, next.DiscardTop!.Name);
        Assert.Equal(2, next.DiscardCount);
    }

    // GIN-AC-05
    [Fact]
    public async Task ARejectedKnockExplainsItselfAndLeavesTheGameUnchanged()
    {
        GinRummySessionManager manager = Identity();
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        await manager.RevealAsync(id, GinSessionPlayer.One, default);
        GinSessionView drawn = Ok(await manager.DrawAsync(id, GinSessionPlayer.One, GinSessionDrawSource.Discard, default));
        GinSessionCard card = drawn.ActiveHand!.Cards[0].Card;

        Rejected(await manager.KnockAsync(id, GinSessionPlayer.One, card.Rank, card.Suit, default), "GIN-DEADWOOD-TOO-HIGH");
        Rejected(await manager.GinAsync(id, GinSessionPlayer.One, card.Rank, card.Suit, default), "GIN-NOT-GIN");
        Assert.Equal(Describe(drawn), Describe(Ok(await manager.GetViewAsync(id, default))));
    }

    [Fact]
    public async Task UnknownSessionsAreReportedAndLeavingForgetsTheGame()
    {
        GinRummySessionManager manager = Identity();

        Rejected(await manager.GetViewAsync("nope", default), "SESSION-UNKNOWN");
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        Assert.True((await manager.LeaveSessionAsync(id, default)).Success);
        Rejected(await manager.GetViewAsync(id, default), "SESSION-UNKNOWN");
    }

    // GIN-AC-03, GIN-AC-06
    [Fact]
    public async Task PlayingEveryTurnOffTheStockEndsInADrawThatAllowsTheNextHand()
    {
        GinRummySessionManager manager = Identity();
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        GinSessionView view = Ok(await manager.GetViewAsync(id, default));

        for (int turn = 0; turn < 60 && view.Phase == GinSessionPhase.InPlay; turn++)
        {
            GinSessionPlayer player = view.Active!.Value;
            await manager.RevealAsync(id, player, default);
            view = Ok(await manager.DrawAsync(id, player, GinSessionDrawSource.Stock, default));
            GinSessionCard card = view.ActiveHand!.Cards[0].Card;
            view = Ok(await manager.DiscardAsync(id, player, card.Rank, card.Suit, default));
        }

        Assert.Equal(GinSessionPhase.HandOver, view.Phase);
        Assert.Equal(GinSessionResultKind.Draw, view.Result!.Kind);
        Assert.Equal(0, view.Result.Points);
        Assert.Equal(10, view.Result.HandOne.Cards.Count);

        GinSessionView next = Ok(await manager.NextHandAsync(id, default));
        Assert.Equal(GinSessionPhase.InPlay, next.Phase);
        Assert.Equal(GinSessionPlayer.Two, next.Active);
        Assert.True(next.HandHidden);
        Rejected(await manager.NextHandAsync(id, default), "GIN-NO-FINISHED-HAND");
    }

    [Fact]
    public async Task StartAgainIsRejectedMidGameButAFreshSessionIsIndependent()
    {
        GinRummySessionManager manager = Identity();
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        string other = Ok(await manager.StartSessionAsync(default)).SessionId;

        Rejected(await manager.StartAgainAsync(id, default), "GIN-GAME-IN-PROGRESS");
        await manager.RevealAsync(id, GinSessionPlayer.One, default);
        Assert.NotEqual(id, other);
        Assert.True(Ok(await manager.GetViewAsync(other, default)).HandHidden);
    }
}
