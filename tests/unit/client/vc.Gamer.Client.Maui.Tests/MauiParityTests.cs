using vc.Gamer.Client.Blazor;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using vc.Gamer.Client.Blazor.Components.Pages;
using vc.Gamer.Client.Maui.ViewModels;
using vc.Gamer.Hosting.Composition;
using vc.Gamer.Manager.Catalog.Contract;
using vc.Gamer.Manager.GameSession.Contract;
using vc.Gamer.Util.Randomness.Contract;
using vc.Gamer.Util.Randomness.Service;

namespace vc.Gamer.Client.Maui.Tests;

/// <summary>Same arrangement and actions through the Managers give the same view in the MAUI view model and the Blazor page (parity ACs).</summary>
public sealed class MauiParityTests : BunitContext
{
    private static readonly int[] Identity = [.. Enumerable.Range(0, 52)];

    public MauiParityTests()
    {
        Services.AddGamer();
        Services.AddGamerWebClient();
        Services.AddSingleton<IRandomnessUtil>(new FixtureRandomnessUtil(Identity));
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    private static string Status<T>(IRenderedComponent<T> page) where T : IComponent => page.Find("[role=status]").TextContent.Trim();

    private static string Alert<T>(IRenderedComponent<T> page) where T : IComponent => page.Find("[role=alert]").TextContent.Trim();

    private static List<string?> Names<T>(IRenderedComponent<T> page, string selector) where T : IComponent => [.. page.FindAll(selector).Select(e => e.GetAttribute("aria-label"))];

    private IGameSessionManager Manager() => Get<IGameSessionManager>();

    private T Get<T>() where T : notnull => Services.CreateScope().ServiceProvider.GetRequiredService<T>();

    [Theory]
    [InlineData(new[] { 0, 3, 1, 4, 2 })]
    [InlineData(new[] { 0, 1, 2, 4, 3, 5, 7, 6, 8 })]
    [InlineData(new[] { 0, 0, 4 })]
    public async Task TicTacToe_MauiMatchesBlazor(int[] moves)
    {
        IRenderedComponent<TicTacToe> page = Render<TicTacToe>();
        page.Find("button.action").Click();
        TicTacToeViewModel model = new(Manager());
        await model.StartAsync();

        foreach (int move in moves)
        {
            page.FindAll("button.cell")[move].Click();
            await model.PlaceAsync(model.Cells[move].Key!);
        }

        Assert.Equal(Status(page), model.StatusLine);
        Assert.Equal(Names(page, "button.cell"), model.Cells.Select(c => c.Name));
        Assert.Equal(Alert(page), model.Rejection ?? string.Empty);
    }

    // CHK-AC-08
    [Fact]
    public async Task Checkers_MauiMatchesBlazorIncludingMandatoryCaptureRejection()
    {
        IRenderedComponent<Checkers> page = Render<Checkers>();
        page.Find("button.action").Click();
        CheckersViewModel model = new(Manager());
        await model.StartAsync();

        foreach (string square in new[] { "C3", "D4", "F6", "E5", "A3", "B4" })
        {
            string prefix = square + ",";
            page.FindAll("button.square").First(b => b.GetAttribute("aria-label")!.StartsWith(prefix, StringComparison.Ordinal)).Click();
            await model.ChooseAsync(model.Rows.SelectMany(r => r).OfType<PresentedControl>().First(c => c.Name.StartsWith(prefix, StringComparison.Ordinal)).Key!);
        }

        Assert.Contains("capture must be made", model.Rejection, StringComparison.Ordinal);
        Assert.Equal(Status(page), model.StatusLine);
        Assert.Equal(Alert(page), model.Rejection);
        Assert.Equal(Names(page, "button.square"), model.Rows.SelectMany(r => r).OfType<PresentedControl>().Select(c => c.Name));
    }

    [Fact]
    public async Task Chess_MauiMatchesBlazorIncludingRejection()
    {
        IRenderedComponent<ChessGame> page = Render<ChessGame>();
        page.Find("button.action").Click();
        ChessViewModel model = new(Manager());
        await model.StartAsync();

        foreach (string square in new[] { "E2", "E4", "E7", "E6", "A1", "A5" })
        {
            string prefix = square + ",";
            page.FindAll("button.square").First(b => b.GetAttribute("aria-label")!.StartsWith(prefix, StringComparison.Ordinal)).Click();
            await model.ClickAsync(model.Squares.First(c => c.Name.StartsWith(prefix, StringComparison.Ordinal)).Key!);
        }

        Assert.Equal(Status(page), model.StatusLine);
        Assert.Equal(Alert(page), model.Rejection ?? string.Empty);
        Assert.Equal(Names(page, "button.square"), model.Squares.Select(c => c.Name));
    }

    // SOL-AC-07
    [Fact]
    public async Task Solitaire_MauiMatchesBlazorForTheSameDealAndActions()
    {
        IRenderedComponent<Solitaire> page = Render<Solitaire>();
        page.Find("button.action").Click();
        SolitaireViewModel model = new(Manager());
        await model.StartAsync();

        page.Find("button.sol-stock").Click();
        await model.DrawAsync();

        Assert.Equal(Status(page), model.StatusLine);
        Assert.Equal(page.Find("button.sol-stock").TextContent.Trim(), model.Stock.Name);
        string[] expected = [.. model.WastePile.Items.Concat(model.FoundationPiles.SelectMany(p => p.Items)).Concat(model.TableauPiles.SelectMany(p => p.Items)).Where(i => i.Key is not null).Select(i => i.Name)];
        List<string?> labels = Names(page, "button[aria-label]");
        Assert.NotEmpty(expected);
        Assert.All(expected, name => Assert.Contains(name, labels));
    }

    [Fact]
    public async Task Solitaire_MauiHighlightsTheSameLegalPilesAsBlazor()
    {
        IRenderedComponent<Solitaire> page = Render<Solitaire>();
        page.Find("button.action").Click();
        SolitaireViewModel model = new(Manager());
        await model.StartAsync();

        int checkedSelections = 0;
        for (int pile = 0; pile < 7; pile++)
        {
            string prefix = $"Tableau pile {pile + 1}";
            PresentedControl card = model.TableauPiles[pile].Items.Last(i => i.Key is not null);
            page.FindAll("button.sol-card").Last(b => b.GetAttribute("aria-label")!.EndsWith(prefix, StringComparison.Ordinal)).Click();
            await model.ActivateAsync(card.Key!);

            string[] blazor = [.. page.FindAll("button.sol-target.legal").Select(e => e.TextContent.Trim()).Order()];
            string[] maui = [.. model.FoundationPiles.Concat(model.TableauPiles).Select(p => p.Target).OfType<PresentedControl>().Where(t => t.IsHighlighted).Select(t => t.Name).Order()];
            Assert.Equal(blazor, maui);
            Assert.Equal(Status(page), model.StatusLine);
            checkedSelections += blazor.Length > 0 ? 1 : 0;

            page.Find(".solitaire").KeyDown(new Microsoft.AspNetCore.Components.Web.KeyboardEventArgs { Key = "Escape" });
            model.CancelSelection();
        }

        Assert.True(checkedSelections > 0);
    }

    // GIN-AC-07
    [Fact]
    public async Task GinRummy_MauiMatchesBlazorHandOverHandAndDraw()
    {
        IRenderedComponent<GinRummy> page = Render<GinRummy>();
        page.Find("button.action").Click();
        GinRummyViewModel model = new(Manager());
        await model.StartAsync();

        Assert.Equal(GinRummyViewModel.GinScreen.HandOver, model.Screen);
        Assert.Equal(Status(page), model.StatusLine);
        page.Find("section[aria-label=Hand-over] button.action").Click();
        await model.RevealAsync();

        Assert.Equal(GinRummyViewModel.GinScreen.Hand, model.Screen);
        Assert.Equal(Names(page, "button.card"), model.HandCards.Select(c => c.Name));

        Assert.Equal(page.FindAll("button.pile")[0].TextContent.Trim(), model.Stock.Name);
        page.FindAll("button.pile")[0].Click();
        await model.DrawStockAsync();

        Assert.Equal(Status(page), model.StatusLine);
        Assert.Equal(Names(page, "button.card"), model.HandCards.Select(c => c.Name));
    }

    [Fact]
    public async Task GinRummy_MauiEnablesTheSameDiscardActionsAsBlazor()
    {
        IRenderedComponent<GinRummy> page = Render<GinRummy>();
        page.Find("button.action").Click();
        GinRummyViewModel model = new(Manager());
        await model.StartAsync();
        page.Find("section[aria-label=Hand-over] button.action").Click();
        await model.RevealAsync();
        page.FindAll("button.pile")[0].Click();
        await model.DrawStockAsync();

        for (int index = 0; index < model.HandCards.Count; index++)
        {
            page.FindAll("button.card")[index].Click();
            model.Choose(model.HandCards[index].Key!);

            bool[] blazor = [.. page.FindAll(".actions button.action").Select(b => !b.HasAttribute("disabled"))];
            bool[] maui = [.. model.Actions.Select(a => a.IsEnabled)];
            Assert.Equal(blazor, maui);
            Assert.Equal(page.FindAll(".actions button.action").Select(b => b.TextContent.Trim()), model.Actions.Select(a => a.Name));
            page.FindAll("button.card")[index].Click();
            model.Choose(model.HandCards[index].Key!);
        }
    }

    // FCS-AC-05
    [Fact]
    public async Task FiveCardStud_MauiMatchesBlazorDealAndShowdown()
    {
        IRenderedComponent<FiveCardStud> page = Render<FiveCardStud>();
        page.Find("button.action").Click();
        FiveCardStudViewModel model = new(Manager());
        await model.StartAsync();

        Assert.Equal(Status(page), model.StatusLine);
        Assert.Equal(page.Find("#stud-one").TextContent.Trim(), model.PlayerOneHeading);

        page.Find("button.action").Click();
        await model.ShowdownAsync();

        Assert.True(model.ShowdownCalled);
        Assert.Equal(Status(page), model.StatusLine);
        Assert.Equal(page.Find("#stud-one").TextContent.Trim(), model.PlayerOneHeading);
        Assert.Equal(page.Find("#stud-two").TextContent.Trim(), model.PlayerTwoHeading);
        Assert.Equal(5, model.PlayerOneCards.Count);
    }

    // SHELL-AC-14
    [Fact]
    public async Task Catalog_ListsEveryAvailableGameWithAScreen()
    {
        string[] keys = ["tic-tac-toe", "checkers", "solitaire", "gin-rummy", "five-card-stud", "chess"];
        CatalogViewModel model = new(Get<ICatalogManager>(), keys);

        await model.LoadAsync(CancellationToken.None);

        Assert.False(model.Failed);
        CatalogItem[] items = [.. model.Groups.SelectMany(g => g.Items)];
        Assert.Equal(keys.Order(), items.Where(i => i.IsPlayable).Select(i => i.GameKey).Order());
    }
}
