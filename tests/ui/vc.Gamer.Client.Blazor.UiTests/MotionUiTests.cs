using Microsoft.Playwright;

namespace vc.Gamer.Client.Blazor.UiTests;

[Collection("web")]
public sealed class MotionUiTests(WebClientFixture web)
{
    private async Task<IPage> OpenAsync(string route, string start, ReducedMotion motion)
    {
        IPage page = await web.Browser.NewPageAsync(new() { ReducedMotion = motion });
        await page.GotoAsync(web.BaseUrl + route);
        await page.GetByRole(AriaRole.Button, new() { Name = start }).ClickAsync();
        return page;
    }

    private static Task<string> DurationAsync(IPage page, string selector) =>
        page.Locator(selector).First.EvaluateAsync<string>("e => getComputedStyle(e).animationDuration");

    [Theory]
    [InlineData("/games/solitaire", "Deal", ".card-face")]
    [InlineData("/games/five-card-stud", "Deal", ".card-face")]
    [InlineData("/games/tic-tac-toe", "Start game", ".cell")]
    public async Task FamilyMotionRunsNormallyAndIsOffUnderReducedMotion(string route, string start, string selector)
    {
        IPage normal = await OpenAsync(route, start, ReducedMotion.NoPreference);
        if (selector == ".cell")
        {
            await normal.Locator(".cell").First.ClickAsync();
            selector = ".cell .mark";
        }

        await normal.WaitForSelectorAsync(selector);
        Assert.NotEqual("0s", await DurationAsync(normal, selector));

        IPage reduced = await OpenAsync(route, start, ReducedMotion.Reduce);
        if (selector == ".cell .mark")
        {
            await reduced.Locator(".cell").First.ClickAsync();
        }

        await reduced.WaitForSelectorAsync(selector);
        Assert.Equal("0s", await DurationAsync(reduced, selector));
    }

    [Fact]
    public async Task CardFamilyGamesShareOneArriveAnimation()
    {
        string[] names = new string[3];
        (string Route, string Start)[] games = [("/games/solitaire", "Deal"), ("/games/five-card-stud", "Deal")];
        for (int i = 0; i < games.Length; i++)
        {
            IPage page = await OpenAsync(games[i].Route, games[i].Start, ReducedMotion.NoPreference);
            await page.WaitForSelectorAsync(".card-face");
            names[i] = await page.Locator(".card-face").First.EvaluateAsync<string>("e => getComputedStyle(e).animationName");
        }

        Assert.Equal("card-arrive", names[0]);
        Assert.Equal(names[0], names[1]);
    }
}
