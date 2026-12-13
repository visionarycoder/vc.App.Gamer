using Microsoft.FluentUI.AspNetCore.Components;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using vc.Gamer.Client.Blazor.Components.Pages;
using vc.Gamer.Hosting.Composition;

namespace vc.Gamer.Client.Blazor.Tests;

public sealed class TicTacToeJourneyTests : BunitContext
{
    public TicTacToeJourneyTests()
    {
        Services.AddGamer();
        Services.AddFluentUIComponents();
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact]
    public void HomeListsAllSixGamesAsPlayable()
    {
        IRenderedComponent<Home> home = Render<Home>();

        Assert.Equal(["/games/tic-tac-toe", "/games/checkers", "/games/solitaire", "/games/gin-rummy", "/games/five-card-stud", "/games/chess"], home.FindAll("a").Select(a => a.GetAttribute("href")));
        Assert.DoesNotContain(home.FindAll("span"), span => span.TextContent.Contains("(not yet available)"));
    }

    [Fact]
    public void StartShowsAnEmptyLabelledBoardAndTheMoverInALiveRegion()
    {
        IRenderedComponent<TicTacToe> page = StartGame();

        Assert.Equal(9, Cells(page).Count);
        Assert.Equal("A1, empty", Cells(page)[0].GetAttribute("aria-label"));
        Assert.Equal("X to move.", page.Find("[role=status]").TextContent);
        Assert.All(Cells(page), cell => Assert.Equal("BUTTON", cell.TagName));
    }

    [Fact]
    public void RejectedMoveIsAnnouncedAndTheBoardIsUnchanged()
    {
        IRenderedComponent<TicTacToe> page = StartGame();
        Click(page, 0);

        Click(page, 0);

        Assert.Contains("occupied", page.Find("[role=alert]").TextContent, StringComparison.OrdinalIgnoreCase);
        Assert.Equal("O to move.", page.Find("[role=status]").TextContent);
    }

    [Fact]
    public void XWinsThenPlayAgainGivesAFreshBoard()
    {
        IRenderedComponent<TicTacToe> page = StartGame();

        foreach (int index in new[] { 0, 3, 1, 4, 2 })
        {
            Click(page, index);
        }

        Assert.Contains("X wins", page.Find("[role=status]").TextContent);
        Assert.Equal(3, Cells(page).Count(cell => cell.GetAttribute("aria-label")!.EndsWith("in winning line", StringComparison.Ordinal)));

        page.FindAll("button.action").Single(b => b.TextContent == "Play again").Click();

        Assert.Equal("X to move.", page.Find("[role=status]").TextContent);
        Assert.All(Cells(page), cell => Assert.EndsWith("empty", cell.GetAttribute("aria-label")!, StringComparison.Ordinal));
    }

    [Fact]
    public void FullBoardWithoutALineIsAnnouncedAsADraw()
    {
        IRenderedComponent<TicTacToe> page = StartGame();

        foreach (int index in new[] { 0, 1, 2, 4, 3, 5, 7, 6, 8 })
        {
            Click(page, index);
        }

        Assert.Equal("Draw: the board is full and no line is complete.", page.Find("[role=status]").TextContent);
        Assert.DoesNotContain(Cells(page), cell => cell.GetAttribute("aria-label")!.Contains("winning", StringComparison.Ordinal));
    }

    private IRenderedComponent<TicTacToe> StartGame()
    {
        IRenderedComponent<TicTacToe> page = Render<TicTacToe>();
        page.Find("button.action").Click();
        return page;
    }

    private static IReadOnlyList<IElement> Cells(IRenderedComponent<TicTacToe> page) => page.FindAll("button.cell");

    private static void Click(IRenderedComponent<TicTacToe> page, int index) => Cells(page)[index].Click();
}

