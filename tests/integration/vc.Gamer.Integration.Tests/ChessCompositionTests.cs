using Microsoft.Extensions.DependencyInjection;
using vc.Gamer.Hosting.Composition;
using vc.Gamer.Manager.GameSession.Contract;

namespace vc.Gamer.Integration.Tests;

public sealed class ChessCompositionTests
{
    [Fact]
    public async Task FoolsMateThroughTheComposedStackEndsInCheckmateAndRestarts()
    {
        await using ServiceProvider provider = new ServiceCollection().AddGamer().BuildServiceProvider(validateScopes: true);
        await using AsyncServiceScope scope = provider.CreateAsyncScope();
        var sessions = scope.ServiceProvider.GetRequiredService<IGameSessionManager>().Chess();

        string id = (await sessions.StartSessionAsync(default)).Value!.SessionId;
        ChessSessionView last = null!;
        foreach ((ChessSessionSide side, string from, string to) in new[]
        {
            (ChessSessionSide.White, "F2", "F3"), (ChessSessionSide.Black, "E7", "E5"),
            (ChessSessionSide.White, "G2", "G4"), (ChessSessionSide.Black, "D8", "H4"),
        })
        {
            last = (await sessions.MovePieceAsync(id, side, new ChessSessionSquare(from[0], from[1] - '0'), new ChessSessionSquare(to[0], to[1] - '0'), default)).Value!;
        }

        Assert.Equal(ChessSessionOutcomeKind.Checkmate, last.Outcome!.Kind);
        Assert.True((await sessions.StartAgainAsync(id, default)).Success);
    }

    [Fact]
    public async Task SeparateScopesDoNotSeeEachOthersChessSessions()
    {
        await using ServiceProvider provider = new ServiceCollection().AddGamer().BuildServiceProvider(validateScopes: true);
        await using AsyncServiceScope first = provider.CreateAsyncScope();
        await using AsyncServiceScope second = provider.CreateAsyncScope();

        string id = (await first.ServiceProvider.GetRequiredService<IGameSessionManager>().Chess().StartSessionAsync(default)).Value!.SessionId;

        Assert.False((await second.ServiceProvider.GetRequiredService<IGameSessionManager>().Chess().GetViewAsync(id, default)).Success);
    }
}
