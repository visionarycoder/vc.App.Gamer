using Deque.AxeCore.Commons;
using Deque.AxeCore.Playwright;
using Microsoft.Playwright;

namespace vc.Gamer.Client.Blazor.UiTests;

[Collection("web")]
public sealed class AccessibilityUiTests(WebClientFixture web)
{
    public static TheoryData<string, string> Pages => new()
    {
        { "/", "Choose a game" },
        { "/games/tic-tac-toe", "Tic-Tac-Toe" },
        { "/games/checkers", "Checkers" },
        { "/games/chess", "Chess" },
        { "/games/solitaire", "Solitaire" },
        { "/games/gin-rummy", "Gin Rummy" },
        { "/games/five-card-stud", "Five-Card Stud" },
        { "/games/chess/help", "How to play Chess" },
    };

    [Theory]
    [MemberData(nameof(Pages))]
    public async Task PageHasNoAxeViolationsInEitherThemeAndKeyboardReachesContent(string path, string heading)
    {
        foreach (string scheme in new[] { "light", "dark" })
        {
            IBrowserContext context = await web.Browser.NewContextAsync(new() { ColorScheme = scheme == "dark" ? ColorScheme.Dark : ColorScheme.Light });
            IPage page = await context.NewPageAsync();
            await page.GotoAsync(web.BaseUrl + path);
            await Assertions.Expect(page.GetByRole(AriaRole.Heading, new() { Name = heading }).First).ToBeVisibleAsync();

            AxeResult result = await page.RunAxe(new AxeRunOptions { RunOnly = new RunOnlyOptions { Type = "tag", Values = ["wcag2a", "wcag2aa", "wcag21aa"] } });
            Assert.True(result.Violations.Length == 0, $"{path} [{scheme}]: " + string.Join("; ", result.Violations.Select(v => $"{v.Id} ({v.Nodes.Length}): {v.Nodes.FirstOrDefault()?.Target}")));

            await page.Keyboard.PressAsync("Tab");
            Assert.NotEqual("BODY", await page.EvaluateAsync<string>("document.activeElement.tagName"));
            await context.CloseAsync();
        }
    }
}
