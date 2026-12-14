using vc.Gamer.Access.Catalog.Contract;
using vc.Gamer.Manager.Catalog.Contract;
using vc.Gamer.Manager.Catalog.Service;
using vc.Ifx.Component;
using vc.Ifx.Errors;

namespace vc.Gamer.Manager.Catalog.Tests;

public sealed class CatalogManagerTests
{
    [Fact]
    public async Task EntriesAreOrderedBySequenceAndShippedMapsToAvailable()
    {
        var access = new FakeCatalogAccess(new ComponentResponse<IReadOnlyList<CatalogGame>>(true,
        [
            new CatalogGame("chess", "Chess", CatalogGameCategory.Strategy, 2, false),
            new CatalogGame("tic-tac-toe", "Tic-Tac-Toe", CatalogGameCategory.Board, 1, true),
        ]));

        var response = await new CatalogManager(access).ListGamesAsync(default);

        Assert.Equal(["tic-tac-toe", "chess"], response.Value!.Select(entry => entry.GameKey));
        Assert.Equal([GameAvailability.Available, GameAvailability.Planned], response.Value!.Select(entry => entry.Availability));
        Assert.Equal([GameCategory.Board, GameCategory.Strategy], response.Value!.Select(entry => entry.Category));
    }

    [Fact]
    public async Task AccessFaultIsPassedThrough()
    {
        var fault = new ComponentResponse<IReadOnlyList<CatalogGame>>(false, null, null, new FaultCollection([new Fault("CATALOG-MALFORMED", "bad")]));

        var response = await new CatalogManager(new FakeCatalogAccess(fault)).ListGamesAsync(default);

        Assert.False(response.Success);
        Assert.Single(response.FaultsCollection);
    }

    [Fact]
    public async Task RulesOfAGameAreItsCatalogSectionsInOrder()
    {
        var access = new FakeCatalogAccess(new ComponentResponse<IReadOnlyList<CatalogGame>>(true,
        [
            new CatalogGame("chess", "Chess", CatalogGameCategory.Strategy, 2, true, null, [new("Goal", "Mate."), new("Rules", "Move.")]),
        ]));

        var response = await new CatalogManager(access).GetRulesAsync("chess", default);

        Assert.True(response.Success);
        Assert.Equal([("Goal", "Mate."), ("Rules", "Move.")], response.Value!.Select(section => (section.Heading, section.Text)));
    }

    [Fact]
    public async Task RulesOfAnUnknownGameAreRejected()
    {
        var access = new FakeCatalogAccess(new ComponentResponse<IReadOnlyList<CatalogGame>>(true, []));

        var response = await new CatalogManager(access).GetRulesAsync("nope", default);

        Assert.False(response.Success);
        Assert.Equal(CatalogManagerReasonCodes.UnknownGame, response.ErrorsCollection.Single().Code.Value);
    }

    [Fact]
    public async Task AccessFaultIsPassedThroughForRules()
    {
        var fault = new ComponentResponse<IReadOnlyList<CatalogGame>>(false, null, null, new FaultCollection([new Fault("CATALOG-MALFORMED", "bad")]));

        var response = await new CatalogManager(new FakeCatalogAccess(fault)).GetRulesAsync("chess", default);

        Assert.False(response.Success);
        Assert.Single(response.FaultsCollection);
    }

    private sealed class FakeCatalogAccess(ComponentResponse<IReadOnlyList<CatalogGame>> result) : ICatalogAccess
    {
        public Task<ComponentResponse<IReadOnlyList<CatalogGame>>> ListGamesAsync(CancellationToken cancellationToken) => Task.FromResult(result);
    }
}

