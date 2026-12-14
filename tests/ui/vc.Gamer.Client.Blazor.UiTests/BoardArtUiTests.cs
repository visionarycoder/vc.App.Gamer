using Microsoft.Playwright;

namespace vc.Gamer.Client.Blazor.UiTests;

[Collection("web")]
public sealed class BoardArtUiTests(WebClientFixture web)
{
    // Set GAMER_SHOTS to a folder to keep screenshots for a visual check.
    private static async Task ShotAsync(IPage page, string name)
    {
        if (Environment.GetEnvironmentVariable("GAMER_SHOTS") is { Length: > 0 } folder)
        {
            await page.WaitForTimeoutAsync(500);
            Directory.CreateDirectory(folder);
            await page.ScreenshotAsync(new() { Path = Path.Combine(folder, name + ".png"), FullPage = true });
        }
    }

    private async Task<IPage> OpenAsync(string route, string theme)
    {
        IPage page = await web.Browser.NewPageAsync(new() { ViewportSize = new() { Width = 1000, Height = 1000 } });
        await page.AddInitScriptAsync($"localStorage.setItem('gamer.deck','{theme}')");
        await page.GotoAsync(web.BaseUrl + route);
        await page.GetByRole(AriaRole.Button, new() { Name = "Start game" }).ClickAsync();
        await page.WaitForSelectorAsync(".board-art");
        return page;
    }

    private static async Task AssertImagesLoadAsync(IPage page, string selector)
    {
        string[] urls = await page.Locator(selector).EvaluateAllAsync<string[]>("els => els.map(e => getComputedStyle(e).backgroundImage.replace(/^url\\(\"?|\"?\\)$/g, ''))");
        Assert.NotEmpty(urls);
        using HttpClient http = new();
        foreach (string url in urls.Distinct())
        {
            Assert.EndsWith(".png", url, StringComparison.Ordinal);
            Assert.Equal(System.Net.HttpStatusCode.OK, (await http.GetAsync(url)).StatusCode);
        }
    }

    [Theory]
    [InlineData("heritage")]
    [InlineData("midnight")]
    public async Task ChessShowsThemedBoardAndPiecesAndStaysPlayable(string theme)
    {
        IPage page = await OpenAsync("/games/chess", theme);

        await Assertions.Expect(page.Locator(".board-art")).ToHaveCSSAsync("background-image", new System.Text.RegularExpressions.Regex($"boards/{theme}/chess\\.png"));
        await AssertImagesLoadAsync(page, ".board-art, .piece-art");
        await Assertions.Expect(page.Locator(".piece-art")).ToHaveCountAsync(32);
        await ShotAsync(page, $"chess-{theme}");

        await page.GetByRole(AriaRole.Button, new() { Name = "E2, White pawn" }).ClickAsync();
        await page.GetByRole(AriaRole.Button, new() { Name = "E4" }).ClickAsync();
        await Assertions.Expect(page.GetByRole(AriaRole.Status)).ToHaveTextAsync("Black to move.");
        await ShotAsync(page, $"chess-{theme}-moved");
    }

    [Theory]
    [InlineData("heritage")]
    [InlineData("midnight")]
    public async Task CheckersShowsThemedBoardAndPieces(string theme)
    {
        IPage page = await OpenAsync("/games/checkers", theme);

        await AssertImagesLoadAsync(page, ".board-art, .piece-art");
        await Assertions.Expect(page.Locator(".piece-art")).ToHaveCountAsync(24);
        await page.GetByRole(AriaRole.Button, new() { Name = "C3, Red man" }).ClickAsync();
        await ShotAsync(page, $"checkers-{theme}");
    }

    [Fact]
    public async Task TicTacToeMarksUseTheThemeAndTheBoardKeepsKeyboardOperation()
    {
        IPage page = await OpenAsync("/games/tic-tac-toe", "midnight");

        await AssertImagesLoadAsync(page, ".board-art");
        await page.Locator(".cell").First.FocusAsync();
        await page.Keyboard.PressAsync("Enter");
        await Assertions.Expect(page.Locator(".cell .mark")).ToHaveCountAsync(1);
        await Assertions.Expect(page.Locator(".cell .mark")).ToHaveTextAsync("X");
        await AssertImagesLoadAsync(page, ".piece-art");
        await ShotAsync(page, "tic-tac-toe-midnight");
    }

    [Fact]
    public async Task HomeShowsOneGamerTitleAndAVisibleThemeSwitch()
    {
        IPage page = await web.Browser.NewPageAsync(new() { ViewportSize = new() { Width = 1000, Height = 700 } });
        await page.GotoAsync(web.BaseUrl);

        await Assertions.Expect(page.GetByText("Gamer", new() { Exact = true })).ToHaveCountAsync(1);
        await Assertions.Expect(page.GetByRole(AriaRole.Button, new() { Name = "Switch between light and dark theme" })).ToBeVisibleAsync();
        await ShotAsync(page, "home");
    }
}
