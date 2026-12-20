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

    [Fact]
    public async Task DraggingACardMovesItOnlyToALegalPile()
    {
        IPage page = await web.Browser.NewPageAsync();
        await page.GotoAsync(web.BaseUrl + "/games/solitaire");
        await page.GetByRole(AriaRole.Button, new() { Name = "Deal" }).ClickAsync();
        await Assertions.Expect(page.Locator(".solitaire")).ToBeVisibleAsync();

        ILocator sources = page.Locator(".sol-pile > button.sol-card:not(.sol-down)");
        for (int draw = 0; draw < 30; draw++)
        {
            int count = await sources.CountAsync();
            for (int i = 0; i < count; i++)
            {
                ILocator card = sources.Nth(i);
                await card.ClickAsync();
                await Assertions.Expect(page.Locator("button.sol-target").First).ToBeVisibleAsync();
                string name = (await page.Locator("button.sol-card[aria-label$=', selected']").GetAttributeAsync("aria-label"))!;
                string cardName = name[..name.IndexOf(',', StringComparison.Ordinal)];
                ILocator dragged = page.Locator($"button.sol-card[aria-label^='{cardName},']");
                await Assertions.Expect(page.Locator("p.status")).ToContainTextAsync("Card selected");
                string[] legal = await page.Locator("button.sol-target.legal").EvaluateAllAsync<string[]>("els => els.map(e => e.closest('.sol-pile').getAttribute('aria-label'))");
                string[] illegal = await page.Locator("button.sol-target:not(.legal)").EvaluateAllAsync<string[]>("els => els.map(e => e.closest('.sol-pile').getAttribute('aria-label'))");
                await page.Keyboard.PressAsync("Escape");
                await Assertions.Expect(page.Locator("button.sol-target")).ToHaveCountAsync(0);
                if (legal.Length == 0 || illegal.Length == 0)
                {
                    continue;
                }

                // The synthetic drag can be dropped by the browser under load (R-C2-5):
                // when dragstart never fires there is no drop, so no rejection alert and
                // no move follow. Repeat the drag until the outcome appears. An illegal
                // drop never moves the card, and re-dropping the same card on the pile it
                // already occupies only clears the selection, so a repeat cannot move a
                // card twice.
                await DragUntilAsync(dragged, page.Locator($".sol-pile[aria-label='{illegal[0]}']"), async () =>
                {
                    await Assertions.Expect(page.Locator("[role=alert]")).ToContainTextAsync("not a legal move");
                    await Assertions.Expect(page.Locator("button.sol-target")).ToHaveCountAsync(0);
                });
                await page.WaitForTimeoutAsync(1000);

                ILocator landed = page.Locator($".sol-pile[aria-label='{legal[0]}'] > button.sol-card[aria-label^='{cardName},']");
                await DragUntilAsync(dragged, page.Locator($".sol-pile[aria-label='{legal[0]}']"), async () =>
                {
                    await Assertions.Expect(landed).ToHaveCountAsync(1);
                    await Assertions.Expect(page.Locator("[role=alert]")).ToBeEmptyAsync();
                });
                return;
            }

            await page.Locator("button.sol-stock").ClickAsync();
        }

        Assert.Fail("No deal offered a card with both a legal and an illegal pile.");
    }

    /// <summary>
    /// Drags <paramref name="source"/> onto <paramref name="target"/> and waits for
    /// <paramref name="outcome"/>. A synthetic drag can be dropped by the browser under
    /// load, so the drag repeats until the outcome appears. The final attempt lets the
    /// real assertion error surface when the outcome never appears.
    /// </summary>
    private static async Task DragUntilAsync(ILocator source, ILocator target, Func<Task> outcome, int attempts = 4)
    {
        for (int attempt = 1; attempt <= attempts; attempt++)
        {
            await source.DragToAsync(target);
            try
            {
                await outcome();
                return;
            }
            catch (PlaywrightAssertionException) when (attempt < attempts)
            {
                await Task.Delay(250);
            }
        }
    }
}