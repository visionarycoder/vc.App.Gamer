using Bunit;
using Microsoft.Extensions.DependencyInjection;
using vc.Gamer.Client.Blazor;
using vc.Gamer.Client.Blazor.Components;

namespace vc.Gamer.Client.Blazor.Tests;

public sealed class DeckPreferenceTests : BunitContext
{
    public DeckPreferenceTests() => Services.AddGamerWebClient();

    [Theory]
    [InlineData("A♠", "decks/heritage/spades-a.png")]
    [InlineData("10♥", "decks/heritage/hearts-10.png")]
    [InlineData("K♦", "decks/heritage/diamonds-k.png")]
    [InlineData("7♣", "decks/heritage/clubs-7.png")]
    public void ALabelMapsToTheFaceOfTheDeck(string label, string expected) =>
        Assert.Equal(expected, Services.GetRequiredService<DeckPreference>().FaceUrl(label));

    [Theory]
    [InlineData("Draw")]
    [InlineData("1♠")]
    [InlineData("")]
    public void ANonCardLabelHasNoFace(string label) =>
        Assert.Null(Services.GetRequiredService<DeckPreference>().FaceUrl(label));

    [Fact]
    public async Task ChoosingADeckKeepsOnlyTheDeckKeyAndRedrawsTheCards()
    {
        var setItem = JSInterop.SetupVoid("localStorage.setItem", "gamer.deck", "midnight");
        setItem.SetVoidResult();
        IRenderedComponent<CardFace> face = Render<CardFace>(p => p.Add(c => c.Label, "Q♠"));
        Assert.Contains("decks/heritage/spades-q.png", face.Markup);

        await Services.GetRequiredService<DeckPreference>().SelectAsync("midnight");

        face.WaitForAssertion(() => Assert.Contains("decks/midnight/spades-q.png", face.Markup));
        Assert.Single(setItem.Invocations);
        Assert.Contains("Q♠", face.Markup);
    }

    [Fact]
    public async Task AnUnknownStoredDeckIsIgnored()
    {
        JSInterop.Setup<string?>("localStorage.getItem", "gamer.deck").SetResult("nonsense");
        DeckPreference deck = Services.GetRequiredService<DeckPreference>();

        await deck.LoadAsync();

        Assert.Equal(DeckPreference.DefaultDeck, deck.Key);
    }

    [Fact]
    public void EveryDeckIsCompleteInBothClients()
    {
        string root = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(root, "Gamer.slnx")))
        {
            root = Path.GetDirectoryName(root)!;
        }

        string web = Path.Combine(root, "src", "client", "web", "vc.Gamer.Client.Blazor", "wwwroot", "decks");
        string maui = Path.Combine(root, "src", "client", "desktop", "vc.Gamer.Client.Maui", "Resources", "Images");
        foreach ((string deck, _) in DeckPreference.Decks)
        {
            Assert.True(File.Exists(Path.Combine(web, deck, "back.png")));
            Assert.True(File.Exists(Path.Combine(maui, $"deck_{deck}_back.png")));
            foreach (string suit in new[] { "spades", "hearts", "diamonds", "clubs" })
            {
                foreach (string rank in new[] { "a", "2", "3", "4", "5", "6", "7", "8", "9", "10", "j", "q", "k" })
                {
                    Assert.True(File.Exists(Path.Combine(web, deck, $"{suit}-{rank}.png")), $"{deck} {suit} {rank} (web)");
                    Assert.True(File.Exists(Path.Combine(maui, $"deck_{deck}_{suit}_{rank}.png")), $"{deck} {suit} {rank} (maui)");
                }
            }
        }
    }

    [Fact]
    public void EveryBoardAndPieceIsCompleteInBothClients()
    {
        string root = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(root, "Gamer.slnx")))
        {
            root = Path.GetDirectoryName(root)!;
        }

        string wwwroot = Path.Combine(root, "src", "client", "web", "vc.Gamer.Client.Blazor", "wwwroot");
        string maui = Path.Combine(root, "src", "client", "desktop", "vc.Gamer.Client.Maui", "Resources", "Images");
        string[] chess = [.. new[] { "white", "black" }.SelectMany(side => new[] { "king", "queen", "rook", "bishop", "knight", "pawn" }.Select(kind => $"{side}-{kind}"))];
        string[] checkers = ["red-man", "red-king", "light-man", "light-king"];
        string[] marks = ["x", "o"];
        foreach ((string deck, _) in DeckPreference.Decks)
        {
            foreach ((string game, string[] pieces) in new[] { ("chess", chess), ("checkers", checkers), ("tic-tac-toe", marks) })
            {
                Assert.True(File.Exists(Path.Combine(wwwroot, "boards", deck, $"{game}.png")), $"{deck} {game} board (web)");
                Assert.True(File.Exists(Path.Combine(maui, $"board_{deck}_{game.Replace('-', '_')}.png")), $"{deck} {game} board (maui)");
                foreach (string piece in pieces)
                {
                    Assert.True(File.Exists(Path.Combine(wwwroot, "pieces", deck, game, $"{piece}.png")), $"{deck} {game} {piece} (web)");
                    Assert.True(File.Exists(Path.Combine(maui, $"piece_{deck}_{game.Replace('-', '_')}_{piece.Replace('-', '_')}.png")), $"{deck} {game} {piece} (maui)");
                }
            }
        }
    }
}