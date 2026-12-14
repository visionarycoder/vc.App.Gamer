using Microsoft.Playwright;

namespace vc.Gamer.Client.Blazor.UiTests;

[Collection("web")]
public sealed class HelpUiTests(WebClientFixture web)
{
    [Fact]
    public async Task CatalogTileOpensTheHelpPageWithAllSectionsAndKeyboardFocus()
    {
        IPage page = await web.Browser.NewPageAsync();
        await page.GotoAsync(web.BaseUrl);

        await page.GetByRole(AriaRole.Link, new() { Name = "How to play Chess" }).ClickAsync();

        await Assertions.Expect(page.GetByRole(AriaRole.Heading, new() { Name = "How to play Chess", Level = 1 })).ToBeVisibleAsync();
        foreach (string heading in new[] { "Goal", "Rules", "Controls", "Tips" })
        {
            await Assertions.Expect(page.GetByRole(AriaRole.Heading, new() { Name = heading, Exact = true, Level = 2 })).ToBeVisibleAsync();
        }

        await page.Keyboard.PressAsync("Tab");
        Assert.Equal("A", await page.EvaluateAsync<string>("document.activeElement.tagName"));
    }

    [Fact]
    public async Task FirstOpenShowsTheHintOnceAndReplayBringsItBack()
    {
        IBrowserContext context = await web.Browser.NewContextAsync();
        IPage page = await context.NewPageAsync();
        await page.GotoAsync(web.BaseUrl + "/games/tic-tac-toe");

        ILocator hint = page.Locator("section.coach-mark");
        await Assertions.Expect(hint).ToBeVisibleAsync();
        await hint.GetByRole(AriaRole.Button, new() { Name = "Got it" }).ClickAsync();
        await Assertions.Expect(hint).ToHaveCountAsync(0);
        Assert.Equal("seen", await page.EvaluateAsync<string>("localStorage.getItem('gamer.firstplay.tic-tac-toe')"));

        await page.GotoAsync(web.BaseUrl + "/games/tic-tac-toe");
        await Assertions.Expect(page.GetByRole(AriaRole.Heading, new() { Name = "Tic-Tac-Toe", Level = 1 })).ToBeVisibleAsync();
        await Assertions.Expect(hint).ToHaveCountAsync(0);

        await page.GotoAsync(web.BaseUrl + "/games/tic-tac-toe/help");
        await page.GetByRole(AriaRole.Button, new() { Name = "Show the first-play hint again" }).ClickAsync();
        await Assertions.Expect(page.GetByRole(AriaRole.Status)).ToContainTextAsync("next time");

        await page.GotoAsync(web.BaseUrl + "/games/tic-tac-toe");
        await Assertions.Expect(hint).ToBeVisibleAsync();
        await context.CloseAsync();
    }

    [Fact]
    public async Task InGameHelpLinkOpensTheSamePageInANewTabAndKeepsTheGame()
    {
        IBrowserContext context = await web.Browser.NewContextAsync(new() { ReducedMotion = ReducedMotion.Reduce });
        IPage page = await context.NewPageAsync();
        await page.GotoAsync(web.BaseUrl + "/games/checkers");
        await page.GetByRole(AriaRole.Button, new() { Name = "Start game" }).ClickAsync();

        IPage help = await context.RunAndWaitForPageAsync(() => page.Locator("a.help-link").ClickAsync());

        await Assertions.Expect(help.GetByRole(AriaRole.Heading, new() { Name = "How to play Checkers", Level = 1 })).ToBeVisibleAsync();
        await Assertions.Expect(page.GetByRole(AriaRole.Table, new() { Name = "Checkers board" })).ToBeVisibleAsync();
        await context.CloseAsync();
    }
}
