using vc.Gamer.Access.GameState.Contract;
using vc.Gamer.Access.GameState.Service;

namespace vc.Gamer.Access.GameState.Tests;

public sealed class GameStateAccessTests
{
    private readonly GameStateAccess access = new();

    [Fact]
    public async Task CreateThenReadReturnsTheRecordAtRevisionOne()
    {
        var created = await access.CreateAsync("tic-tac-toe", "........." , default);
        var read = await access.ReadAsync(created.Value!.Key, default);

        Assert.True(read.Success);
        Assert.Equal(created.Value, read.Value);
        Assert.Equal(1, read.Value!.Revision);
    }

    [Fact]
    public async Task KeysAreUniqueAndUnguessableInLength()
    {
        var first = (await access.CreateAsync("g", "a", default)).Value!.Key;
        var second = (await access.CreateAsync("g", "a", default)).Value!.Key;

        Assert.NotEqual(first, second);
        Assert.True(first.Value.Length >= 22);
    }

    [Fact]
    public async Task ReplaceAdvancesTheRevision()
    {
        var created = (await access.CreateAsync("g", "a", default)).Value!;

        var replaced = await access.ReplaceAsync(created.Key, "b", created.Revision, default);

        Assert.Equal("b", replaced.Value!.Board);
        Assert.Equal(created.Revision + 1, replaced.Value.Revision);
    }

    [Fact]
    public async Task ReplaceWithAStaleRevisionIsRejectedAndKeepsTheBoard()
    {
        var created = (await access.CreateAsync("g", "a", default)).Value!;
        await access.ReplaceAsync(created.Key, "b", created.Revision, default);

        var stale = await access.ReplaceAsync(created.Key, "c", created.Revision, default);

        Assert.False(stale.Success);
        Assert.Equal(GameStateReasonCodes.StaleRevision, Assert.Single(stale.ErrorsCollection).Code.Value);
        Assert.Equal("b", (await access.ReadAsync(created.Key, default)).Value!.Board);
    }

    [Fact]
    public async Task RemovedAndUnknownKeysAreNotFound()
    {
        var created = (await access.CreateAsync("g", "a", default)).Value!;
        await access.RemoveAsync(created.Key, default);

        var read = await access.ReadAsync(created.Key, default);
        var replace = await access.ReplaceAsync(new SessionKey("nope"), "x", 1, default);

        Assert.Equal(GameStateReasonCodes.NotFound, Assert.Single(read.ErrorsCollection).Code.Value);
        Assert.Equal(GameStateReasonCodes.NotFound, Assert.Single(replace.ErrorsCollection).Code.Value);
    }
}
