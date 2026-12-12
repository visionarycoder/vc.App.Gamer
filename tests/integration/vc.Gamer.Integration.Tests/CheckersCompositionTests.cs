using Microsoft.Extensions.DependencyInjection;
using vc.Gamer.Hosting.Composition;
using vc.Gamer.Manager.GameSession.Contract;

namespace vc.Gamer.Integration.Tests;

public sealed class CheckersCompositionTests
{
    [Fact]
    public async Task OpeningExchangeThroughTheComposedStackEnforcesMandatoryCapture()
    {
        await using ServiceProvider provider = new ServiceCollection().AddGamer().BuildServiceProvider(validateScopes: true);
        await using AsyncServiceScope scope = provider.CreateAsyncScope();
        var sessions = scope.ServiceProvider.GetRequiredService<IGameSessionManager>().Checkers();
        string id = (await sessions.StartSessionAsync(default)).Value!.SessionId;

        Assert.True((await Move(sessions, id, CheckersSessionSide.Red, "C3", "D4")).Success);
        Assert.True((await Move(sessions, id, CheckersSessionSide.Black, "F6", "E5")).Success);
        var plain = await Move(sessions, id, CheckersSessionSide.Red, "A3", "B4");
        var capture = await Move(sessions, id, CheckersSessionSide.Red, "D4", "F6");

        Assert.Equal(CheckersSessionReasonCodes.MandatoryCapture, Assert.Single(plain.ErrorsCollection).Code.Value);
        Assert.True(capture.Success);
        Assert.Equal(CheckersSessionSide.Black, capture.Value!.ActiveSide);
        Assert.Equal(23, capture.Value.Squares.Count(s => s.Piece is not null));
    }

    [Fact]
    public async Task AGameAlwaysPlayedToTheFirstLegalMoveEndsWithAResultAndThenRestarts()
    {
        await using ServiceProvider provider = new ServiceCollection().AddGamer().BuildServiceProvider(validateScopes: true);
        await using AsyncServiceScope scope = provider.CreateAsyncScope();
        var sessions = scope.ServiceProvider.GetRequiredService<IGameSessionManager>().Checkers();
        CheckersSessionView view = (await sessions.StartSessionAsync(default)).Value!;
        string id = view.SessionId;

        for (int ply = 0; view.Outcome is null && ply < 2000; ply++)
        {
            CheckersSessionMoveOption option = view.LegalMoves[0];
            var response = await sessions.MoveAsync(id, view.ActiveSide!.Value, option.From, option.To, default);
            Assert.True(response.Success, string.Join("; ", response.ErrorsCollection.Select(e => e.Description)));
            view = response.Value!;
        }

        Assert.NotNull(view.Outcome);
        var after = await sessions.MoveAsync(id, CheckersSessionSide.Red, new CheckersSessionPosition('A', 3), new CheckersSessionPosition('B', 4), default);
        Assert.Equal(CheckersSessionReasonCodes.NoActiveGame, Assert.Single(after.ErrorsCollection).Code.Value);
        Assert.Null((await sessions.StartAgainAsync(id, default)).Value!.Outcome);
    }

    [Fact]
    public async Task SeparateScopesDoNotSeeEachOthersCheckersSessions()
    {
        await using ServiceProvider provider = new ServiceCollection().AddGamer().BuildServiceProvider(validateScopes: true);
        await using AsyncServiceScope first = provider.CreateAsyncScope();
        await using AsyncServiceScope second = provider.CreateAsyncScope();

        string id = (await first.ServiceProvider.GetRequiredService<IGameSessionManager>().Checkers().StartSessionAsync(default)).Value!.SessionId;

        Assert.False((await second.ServiceProvider.GetRequiredService<IGameSessionManager>().Checkers().GetViewAsync(id, default)).Success);
    }

    private static Task<vc.Ifx.Component.ComponentResponse<CheckersSessionView>> Move(CheckersSessions sessions, string id, CheckersSessionSide side, string from, string to) =>
        sessions.MoveAsync(id, side, new CheckersSessionPosition(from[0], from[1] - '0'), new CheckersSessionPosition(to[0], to[1] - '0'), default);
}
