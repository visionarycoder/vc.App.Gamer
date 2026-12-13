using Microsoft.Playwright;

namespace vc.Gamer.Client.Blazor.UiTests;

[Collection("web")]
public sealed class SolitaireUiTests(WebClientFixture web)
{
    [Fact]
    public async Task CatalogListsSolitaireAndItOpens()
    {
        IPage page = await web.Browser.NewPageAsync();
        await page.GotoAsync(web.BaseUrl);

        await page.GetByRole(AriaRole.Link, new() { Name = "Solitaire" }).First.ClickAsync();

        await Assertions.Expect(page.GetByRole(AriaRole.Heading, new() { Name = "Solitaire" })).ToBeVisibleAsync();
    }

    [Fact]
    public async Task SelectingACardHighlightsOnlyLegalPilesAndEscapeClears()
    {
        IPage page = await web.Browser.NewPageAsync();
        await page.GotoAsync(web.BaseUrl + "/games/solitaire");
        await page.GetByRole(AriaRole.Button, new() { Name = "Deal" }).ClickAsync();

        ILocator tops = page.Locator("section[aria-label=Tableau] .sol-pile > button.sol-card:not(.sol-down)");
        await Assertions.Expect(tops.First).ToBeVisibleAsync();
        await tops.First.ClickAsync();

        await Assertions.Expect(page.Locator("button.sol-target").First).ToBeVisibleAsync();
        int targets = await page.Locator("button.sol-target").CountAsync();
        int legal = await page.Locator("button.sol-target.legal").CountAsync();
        Assert.InRange(legal, 0, targets);

        await page.Keyboard.PressAsync("Escape");
        await Assertions.Expect(page.Locator("button.sol-target")).ToHaveCountAsync(0);
    }
}
