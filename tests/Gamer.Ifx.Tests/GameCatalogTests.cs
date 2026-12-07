using Gamer.Games.TicTacToe;
using Gamer.Ifx;
using Xunit;

namespace Gamer.Ifx.Tests;

/// <summary>Catalog registration, duplicate rejection, ordering and resolution.</summary>
public class GameCatalogTests
{
    [Fact(DisplayName = "A registered game appears in the catalog and resolves by key")]
    public void RegisterAndFind()
    {
        var catalog = new GameCatalog();
        catalog.Register(new TicTacToeFactory());

        var games = catalog.Games;
        Assert.Single(games);
        Assert.Equal("tic-tac-toe", games[0].Key);
        Assert.Equal(GameCategory.Board, games[0].Category);
        Assert.NotNull(catalog.Find("tic-tac-toe"));
        Assert.Null(catalog.Find("unknown"));
    }

    [Fact(DisplayName = "Duplicate keys are rejected")]
    public void DuplicateKeyThrows()
    {
        var catalog = new GameCatalog();
        catalog.Register(new TicTacToeFactory());

        Assert.Throws<InvalidOperationException>(() => catalog.Register(new TicTacToeFactory()));
        Assert.Throws<InvalidOperationException>(() => catalog.Register(new StubFactory("tic-tac-toe", "Other", GameCategory.Card)));
    }

    [Fact(DisplayName = "Games are ordered by category then display name")]
    public void Ordering()
    {
        var catalog = new GameCatalog();
        catalog.Register(new StubFactory("zed", "Zed", GameCategory.Board));
        catalog.Register(new StubFactory("ace", "Ace", GameCategory.Strategy));
        catalog.Register(new StubFactory("mid", "Mid", GameCategory.Card));
        catalog.Register(new StubFactory("abc", "Abc", GameCategory.Board));

        var keys = catalog.Games.Select(g => g.Key).ToArray();
        Assert.Equal(new[] { "abc", "zed", "mid", "ace" }, keys);
    }

    [Fact(DisplayName = "An empty key is rejected at registration")]
    public void EmptyKeyThrows()
    {
        var catalog = new GameCatalog();
        Assert.Throws<ArgumentException>(() => catalog.Register(new StubFactory("", "Empty", GameCategory.Board)));
        Assert.Throws<ArgumentNullException>(() => catalog.Register(null!));
    }

    private sealed class StubFactory(string key, string displayName, GameCategory category) : IGameFactory
    {
        public GameDescriptor Descriptor { get; } = new(key, displayName, category);

        public IGameSession CreateSession() => throw new NotSupportedException("Stub factory does not create sessions.");
    }
}
