using Microsoft.Extensions.DependencyInjection;
using vc.Gamer.Hosting.Composition;
using vc.Gamer.Manager.GameSession.Contract;

namespace vc.Gamer.Integration.Tests;

public sealed class GinRummyCompositionTests
{
    [Fact]
    public async Task AHandThroughTheComposedStackHidesHandsAndPassesTheTurn()
    {
        await using ServiceProvider provider = new ServiceCollection().AddGamer().BuildServiceProvider(validateScopes: true);
        await using AsyncServiceScope scope = provider.CreateAsyncScope();
        var sessions = scope.ServiceProvider.GetRequiredService<IGameSessionManager>().GinRummy();

        GinSessionView started = (await sessions.StartSessionAsync(default)).Value!;
        Assert.True(started.HandHidden);
        Assert.Null(started.ActiveHand);
        Assert.Equal(31, started.StockCount);

        string id = started.SessionId;
        GinSessionPlayer first = started.Active!.Value;
        await sessions.RevealAsync(id, first, default);
        GinSessionView drawn = (await sessions.DrawAsync(id, first, GinSessionDrawSource.Stock, default)).Value!;
        GinSessionCard card = drawn.ActiveHand!.Cards[0].Card;
        GinSessionView after = (await sessions.DiscardAsync(id, first, card.Rank, card.Suit, default)).Value!;

        Assert.Equal(11, drawn.ActiveHand.Cards.Count);
        Assert.True(after.HandHidden);
        Assert.Null(after.ActiveHand);
        Assert.NotEqual(first, after.Active);
        Assert.False((await sessions.RevealAsync(id, first, default)).Success);
    }

    [Fact]
    public async Task SeparateScopesDoNotSeeEachOthersGinRummySessions()
    {
        await using ServiceProvider provider = new ServiceCollection().AddGamer().BuildServiceProvider(validateScopes: true);
        await using AsyncServiceScope first = provider.CreateAsyncScope();
        await using AsyncServiceScope second = provider.CreateAsyncScope();

        string id = (await first.ServiceProvider.GetRequiredService<IGameSessionManager>().GinRummy().StartSessionAsync(default)).Value!.SessionId;

        Assert.False((await second.ServiceProvider.GetRequiredService<IGameSessionManager>().GinRummy().GetViewAsync(id, default)).Success);
    }
}
