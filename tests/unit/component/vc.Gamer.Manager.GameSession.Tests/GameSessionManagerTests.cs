using vc.Gamer.Access.Catalog.Service;
using vc.Gamer.Access.GameState.Service;
using vc.Gamer.Engine.BoardGames.Service.TicTacToe;
using vc.Gamer.Manager.GameSession.Contract;
using vc.Gamer.Manager.GameSession.Service;
using vc.Gamer.Manager.GameSession.Service.Adapters.TicTacToe;
using vc.Ifx.Component;

namespace vc.Gamer.Manager.GameSession.Tests;

public sealed class GameSessionManagerTests
{
    private const string Document = """
        { "games": [
          { "key": "tic-tac-toe", "name": "Tic-Tac-Toe", "category": "Board", "sequence": 1, "shipped": true, "engine": "board-games" },
          { "key": "planned", "name": "Planned", "category": "Card", "sequence": 2, "shipped": false },
          { "key": "orphan", "name": "Orphan", "category": "Card", "sequence": 3, "shipped": true, "engine": "card-games" }
        ] }
        """;

    private static GameSessionManager Manager() => new(
        new CatalogAccess(Document),
        [new TicTacToeGameEngine(new TicTacToeRefereeingEngine())],
        new GameStateAccess());

    [Fact]
    public async Task TheCatalogKeyChoosesTheEngine()
    {
        ComponentResponse<GameSessionView> response = await Manager().StartSessionAsync("tic-tac-toe", default);

        Assert.True(response.Success);
        Assert.IsType<TicTacToeSessionView>(response.Value);
    }

    [Fact]
    public async Task AnUnknownGameIsRejected()
    {
        ComponentResponse<GameSessionView> response = await Manager().StartSessionAsync("go", default);

        Assert.False(response.Success);
        Assert.Equal(GameSessionReasonCodes.UnknownGame, response.ErrorsCollection.First().Code.Value);
    }

    [Fact]
    public async Task AGameThatIsNotShippedIsRejected()
    {
        ComponentResponse<GameSessionView> response = await Manager().StartSessionAsync("planned", default);

        Assert.False(response.Success);
        Assert.Equal(GameSessionReasonCodes.GameNotAvailable, response.ErrorsCollection.First().Code.Value);
    }

    [Fact]
    public async Task ACatalogGameWithNoRegisteredEngineIsAFault()
    {
        ComponentResponse<GameSessionView> response = await Manager().StartSessionAsync("orphan", default);

        Assert.False(response.Success);
        Assert.Equal(GameSessionReasonCodes.EngineUnavailable, response.FaultsCollection.First().Code.Value);
    }

    [Fact]
    public async Task AnUnknownSessionIsRejected()
    {
        ComponentResponse<GameSessionView> response = await Manager().GetViewAsync("nope", default);

        Assert.False(response.Success);
        Assert.Equal(GameSessionReasonCodes.UnknownSession, response.ErrorsCollection.First().Code.Value);
    }
}
