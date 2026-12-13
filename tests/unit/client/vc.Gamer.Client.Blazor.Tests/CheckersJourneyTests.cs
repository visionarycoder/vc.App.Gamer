using vc.Gamer.Client.Blazor;
using AngleSharp.Dom;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using vc.Gamer.Client.Blazor.Components.Pages;
using vc.Gamer.Hosting.Composition;

namespace vc.Gamer.Client.Blazor.Tests;

public sealed class CheckersJourneyTests : BunitContext
{
    public CheckersJourneyTests()
    {
        Services.AddGamer();
        Services.AddGamerWebClient();
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact]
    public void AC01_StartShowsTheLabelledOpeningBoardAndTheMoverInALiveRegion()
    {
        IRenderedComponent<Checkers> page = StartGame();

        Assert.Equal("Checkers board", page.Find("table").GetAttribute("aria-label"));
        Assert.Equal(32, Squares(page).Count);
        Assert.All(Squares(page), square => Assert.Equal("BUTTON", square.TagName));
        Assert.Equal(12, Squares(page).Count(s => s.GetAttribute("aria-label")!.EndsWith("Red man", StringComparison.Ordinal)));
        Assert.Equal(12, Squares(page).Count(s => s.GetAttribute("aria-label")!.EndsWith("Black man", StringComparison.Ordinal)));
        Assert.Equal(32, page.FindAll("td.light").Count);
        Assert.All(page.FindAll("td.light"), cell => Assert.Equal("true", cell.GetAttribute("aria-hidden")));
        Assert.Equal("Red to move.", page.Find("[role=status]").TextContent);
        Assert.Equal("A1, Red man", Squares(page).Single(s => Name(s).StartsWith("A1,", StringComparison.Ordinal)).GetAttribute("aria-label"));
    }

    [Fact]
    public void SelectingAPieceAnnouncesItAndItsLegalDestinations()
    {
        IRenderedComponent<Checkers> page = StartGame();

        Click(page, "C3");

        Assert.Equal("true", Square(page, "C3").GetAttribute("aria-pressed"));
        Assert.Equal("C3, Red man, selected", Square(page, "C3").GetAttribute("aria-label"));
        Assert.Equal("B4, empty, legal destination", Square(page, "B4").GetAttribute("aria-label"));
        Assert.Equal("D4, empty, legal destination", Square(page, "D4").GetAttribute("aria-label"));
    }

    [Fact]
    public void AC02_AMoveUpdatesTheBoardAndTurnAndABackwardMoveIsRejectedWithTheReason()
    {
        IRenderedComponent<Checkers> page = StartGame();

        Play(page, "C3", "D4");

        Assert.Equal("D4, Red man", Square(page, "D4").GetAttribute("aria-label"));
        Assert.Equal("C3, empty", Square(page, "C3").GetAttribute("aria-label"));
        Assert.Equal("Black to move.", page.Find("[role=status]").TextContent);

        Play(page, "F6", "E5");
        Play(page, "D4", "C3");

        Assert.Contains("cannot move", page.Find("[role=alert]").TextContent, StringComparison.Ordinal);
        Assert.Equal("D4, Red man, selected", Square(page, "D4").GetAttribute("aria-label"));
        Assert.Equal("Red to move.", page.Find("[role=status]").TextContent);
    }

    [Fact]
    public void AC03_APlainMoveIsRejectedAsMandatoryCaptureAndTheCaptureRemovesTheMan()
    {
        IRenderedComponent<Checkers> page = StartGame();
        Play(page, "C3", "D4");
        Play(page, "F6", "E5");

        Play(page, "A3", "B4");

        Assert.Contains("capture must be made", page.Find("[role=alert]").TextContent, StringComparison.Ordinal);
        Assert.Equal("A3, Red man, selected", Square(page, "A3").GetAttribute("aria-label"));

        Play(page, "D4", "F6");

        Assert.Equal("E5, empty", Square(page, "E5").GetAttribute("aria-label"));
        Assert.Equal("F6, Red man", Square(page, "F6").GetAttribute("aria-label"));
        Assert.Equal("Black to move.", page.Find("[role=status]").TextContent);
        Assert.Equal(string.Empty, page.Find("[role=alert]").TextContent);
    }

    [Fact]
    public void AC08_TheSameOpeningShowsIdenticalBoardTurnAndRejectionInTwoClients()
    {
        IRenderedComponent<Checkers> first = StartGame();
        IRenderedComponent<Checkers> second = StartGame();

        foreach (IRenderedComponent<Checkers> page in new[] { first, second })
        {
            Play(page, "C3", "D4");
            Play(page, "F6", "E5");
            Play(page, "A3", "B4");
        }

        Assert.Equal(Squares(first).Select(s => s.GetAttribute("aria-label")), Squares(second).Select(s => s.GetAttribute("aria-label")));
        Assert.Equal(first.Find("[role=status]").TextContent, second.Find("[role=status]").TextContent);
        Assert.Equal(first.Find("[role=alert]").TextContent, second.Find("[role=alert]").TextContent);
    }

    private IRenderedComponent<Checkers> StartGame()
    {
        IRenderedComponent<Checkers> page = Render<Checkers>();
        page.Find("button.action").Click();
        return page;
    }

    private static IReadOnlyList<IElement> Squares(IRenderedComponent<Checkers> page) => page.FindAll("button.square");

    private static string Name(IElement square) => square.GetAttribute("aria-label")!;

    private static IElement Square(IRenderedComponent<Checkers> page, string name) =>
        Squares(page).Single(square => Name(square).StartsWith(name + ",", StringComparison.Ordinal));

    private static void Click(IRenderedComponent<Checkers> page, string name) => Square(page, name).Click();

    private static void Play(IRenderedComponent<Checkers> page, string from, string to)
    {
        Click(page, from);
        Click(page, to);
    }
}
