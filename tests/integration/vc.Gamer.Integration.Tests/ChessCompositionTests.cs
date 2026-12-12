using Microsoft.Extensions.DependencyInjection;
using vc.Gamer.Hosting.Composition;
using Chess = vc.Gamer.Manager.ChessSession.Contract;

namespace vc.Gamer.Integration.Tests;

public sealed class ChessCompositionTests
{
    [Fact]
    public async Task FoolsMateThroughTheComposedStackEndsInCheckmateAndRestarts()
    {
        await using ServiceProvider provider = new ServiceCollection().AddGamer().BuildServiceProvider(validateScopes: true);
        await using AsyncServiceScope scope = provider.CreateAsyncScope();
        var sessions = scope.ServiceProvider.GetRequiredService<Chess.IChessSessionManager>();

        string id = (await sessions.StartSessionAsync(default)).Value!.SessionId;
        Chess.SessionView last = null!;
        foreach ((Chess.SessionSide side, string from, string to) in new[]
        {
            (Chess.SessionSide.White, "F2", "F3"), (Chess.SessionSide.Black, "E7", "E5"),
            (Chess.SessionSide.White, "G2", "G4"), (Chess.SessionSide.Black, "D8", "H4"),
        })
        {
            last = (await sessions.MovePieceAsync(id, side, new Chess.SessionSquare(from[0], from[1] - '0'), new Chess.SessionSquare(to[0], to[1] - '0'), default)).Value!;
        }

        Assert.Equal(Chess.SessionOutcomeKind.Checkmate, last.Outcome!.Kind);
        Assert.True((await sessions.StartAgainAsync(id, default)).Success);
    }

    [Fact]
    public async Task SeparateScopesDoNotSeeEachOthersChessSessions()
    {
        await using ServiceProvider provider = new ServiceCollection().AddGamer().BuildServiceProvider(validateScopes: true);
        await using AsyncServiceScope first = provider.CreateAsyncScope();
        await using AsyncServiceScope second = provider.CreateAsyncScope();

        string id = (await first.ServiceProvider.GetRequiredService<Chess.IChessSessionManager>().StartSessionAsync(default)).Value!.SessionId;

        Assert.False((await second.ServiceProvider.GetRequiredService<Chess.IChessSessionManager>().GetViewAsync(id, default)).Success);
    }
}
