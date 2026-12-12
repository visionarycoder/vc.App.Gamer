using Microsoft.Extensions.DependencyInjection;
using vc.Gamer.Hosting.Composition;
using Gin = vc.Gamer.Manager.GinRummySession.Contract;

namespace vc.Gamer.Integration.Tests;

public sealed class GinRummyCompositionTests
{
    [Fact]
    public async Task AHandThroughTheComposedStackHidesHandsAndPassesTheTurn()
    {
        await using ServiceProvider provider = new ServiceCollection().AddGamer().BuildServiceProvider(validateScopes: true);
        await using AsyncServiceScope scope = provider.CreateAsyncScope();
        var sessions = scope.ServiceProvider.GetRequiredService<Gin.IGinRummySessionManager>();

        Gin.GinSessionView started = (await sessions.StartSessionAsync(default)).Value!;
        Assert.True(started.HandHidden);
        Assert.Null(started.ActiveHand);
        Assert.Equal(31, started.StockCount);

        string id = started.SessionId;
        Gin.GinSessionPlayer first = started.Active!.Value;
        await sessions.RevealAsync(id, first, default);
        Gin.GinSessionView drawn = (await sessions.DrawAsync(id, first, Gin.GinSessionDrawSource.Stock, default)).Value!;
        Gin.GinSessionCard card = drawn.ActiveHand!.Cards[0].Card;
        Gin.GinSessionView after = (await sessions.DiscardAsync(id, first, card.Rank, card.Suit, default)).Value!;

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

        string id = (await first.ServiceProvider.GetRequiredService<Gin.IGinRummySessionManager>().StartSessionAsync(default)).Value!.SessionId;

        Assert.False((await second.ServiceProvider.GetRequiredService<Gin.IGinRummySessionManager>().GetViewAsync(id, default)).Success);
    }
}
