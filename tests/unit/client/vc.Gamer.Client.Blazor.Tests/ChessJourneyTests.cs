using vc.Gamer.Client.Blazor;
using AngleSharp.Dom;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using vc.Gamer.Client.Blazor.Components.Pages;
using vc.Gamer.Hosting.Composition;

namespace vc.Gamer.Client.Blazor.Tests;

public sealed class ChessJourneyTests : BunitContext
{
    public ChessJourneyTests()
    {
        Services.AddGamer();
        Services.AddGamerWebClient();
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact]
    public void StartShowsALabelledBoardWithCoordinatesAndTheMoverInALiveRegion()
    {
        IRenderedComponent<ChessGame> page = StartGame();

        Assert.Equal(64, Squares(page).Count);
        Assert.All(Squares(page), s => Assert.Equal("BUTTON", s.TagName));
        Assert.Equal("A8, black rook", Squares(page)[0].GetAttribute("aria-label"));
        Assert.Equal("E2, white pawn", Find(page, "E2").GetAttribute("aria-label"));
        Assert.Equal(8, page.FindAll("th[scope=col]").Count);
        Assert.Equal(8, page.FindAll("th[scope=row]").Count);
        Assert.Equal("White to move.", page.Find("[role=status]").TextContent);
    }

    [Fact]
    public void SelectingAPieceMarksItSelectedAndSelectingItAgainCancels()
    {
        IRenderedComponent<ChessGame> page = StartGame();

        Find(page, "E2").Click();
        Assert.Equal("true", Find(page, "E2").GetAttribute("aria-pressed"));
        Assert.EndsWith("selected", Find(page, "E2").GetAttribute("aria-label"), StringComparison.Ordinal);

        Find(page, "E2").Click();
        Assert.Equal("false", Find(page, "E2").GetAttribute("aria-pressed"));
    }

    [Fact]
    public void LegalMoveIsPlayedAndPassesTheTurn()
    {
        IRenderedComponent<ChessGame> page = StartGame();

        Move(page, "E2", "E4");

        Assert.Equal("E4, white pawn", Find(page, "E4").GetAttribute("aria-label"));
        Assert.Equal("Black to move.", page.Find("[role=status]").TextContent);
        Assert.Equal(string.Empty, page.Find("[role=alert]").TextContent);
    }

    [Fact]
    public void IllegalMoveAndEnemyPieceAreAnnouncedAndTheBoardIsUnchanged()
    {
        IRenderedComponent<ChessGame> page = StartGame();

        Move(page, "E2", "E5");
        Assert.NotEmpty(page.Find("[role=alert]").TextContent);
        Assert.Equal("E2, white pawn", Find(page, "E2").GetAttribute("aria-label"));

        Move(page, "E7", "E5");
        Assert.NotEmpty(page.Find("[role=alert]").TextContent);
        Assert.Equal("White to move.", page.Find("[role=status]").TextContent);
    }

    [Fact]
    public void FoolsMateIsAnnouncedMarksTheKingAndPlayAgainResets()
    {
        IRenderedComponent<ChessGame> page = StartGame();

        Move(page, "F2", "F3");
        Move(page, "E7", "E5");
        Move(page, "G2", "G4");
        Move(page, "D8", "H4");

        Assert.Equal("Checkmate. Black wins.", page.Find("[role=status]").TextContent);
        Assert.Contains("king in check", Find(page, "E1").GetAttribute("aria-label"), StringComparison.Ordinal);

        page.FindAll("button.action").Single(b => b.TextContent == "Play again").Click();

        Assert.Equal("White to move.", page.Find("[role=status]").TextContent);
        Assert.Equal("E2, white pawn", Find(page, "E2").GetAttribute("aria-label"));
    }

    private IRenderedComponent<ChessGame> StartGame()
    {
        IRenderedComponent<ChessGame> page = Render<ChessGame>();
        page.Find("button.action").Click();
        return page;
    }

    private static IReadOnlyList<IElement> Squares(IRenderedComponent<ChessGame> page) => page.FindAll("button.square");

    private static IElement Find(IRenderedComponent<ChessGame> page, string square) =>
        Squares(page).Single(s => s.GetAttribute("aria-label")!.StartsWith(square + ",", StringComparison.Ordinal));

    private static void Move(IRenderedComponent<ChessGame> page, string from, string to)
    {
        Find(page, from).Click();
        Find(page, to).Click();
    }
}
