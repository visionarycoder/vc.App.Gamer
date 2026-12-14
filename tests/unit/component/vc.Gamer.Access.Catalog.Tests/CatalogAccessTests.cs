using vc.Gamer.Access.Catalog.Contract;
using vc.Gamer.Access.Catalog.Service;

namespace vc.Gamer.Access.Catalog.Tests;

public sealed class CatalogAccessTests
{
    [Fact]
    public async Task ShippedCatalogListsAllSixGamesShipped()
    {
        var response = await new CatalogAccess().ListGamesAsync(default);

        Assert.True(response.Success);
        Assert.Equal(6, response.Value!.Count);
        Assert.Equal(["tic-tac-toe", "checkers", "solitaire", "gin-rummy", "five-card-stud", "chess"], response.Value.Where(game => game.Shipped).Select(game => game.Key));
    }

    [Fact]
    public async Task EveryShippedGameNamesItsEngineFamily()
    {
        var response = await new CatalogAccess().ListGamesAsync(default);

        Assert.All(response.Value!.Where(game => game.Shipped), game => Assert.Contains(game.Engine, new[] { "board-games", "card-games" }));
    }

    [Fact]
    public async Task EveryShippedGameHasGoalRulesAndTips()
    {
        var response = await new CatalogAccess().ListGamesAsync(default);

        Assert.All(response.Value!.Where(game => game.Shipped), game =>
        {
            Assert.Equal(["Goal", "Rules", "Tips"], game.Rules!.Select(section => section.Heading));
            Assert.All(game.Rules!, section => Assert.False(string.IsNullOrWhiteSpace(section.Text)));
        });
    }

    [Fact]
    public async Task MalformedDocumentIsAFaultNotAnException()
    {
        var response = await new CatalogAccess("{ not json").ListGamesAsync(default);

        Assert.False(response.Success);
        Assert.Equal(CatalogReasonCodes.Malformed, Assert.Single(response.FaultsCollection).Code.Value);
    }

    [Fact]
    public async Task DuplicateKeysAreAFault()
    {
        const string Document = """{"games":[{"key":"a","name":"A","category":"Board","sequence":1,"shipped":true},{"key":"a","name":"B","category":"Board","sequence":2,"shipped":false}]}""";

        var response = await new CatalogAccess(Document).ListGamesAsync(default);

        Assert.False(response.Success);
    }
}

