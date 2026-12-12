using Microsoft.Extensions.DependencyInjection;
using vc.Gamer.Client.Maui.ViewModels;
using vc.Gamer.Hosting.Composition;
using vc.Gamer.Manager.CheckersSession.Contract;
using vc.Gamer.Manager.SolitaireSession.Contract;
using vc.Gamer.Manager.TicTacToeSession.Contract;
using vc.Gamer.Util.Randomness.Contract;
using vc.Gamer.Util.Randomness.Service;

namespace vc.Gamer.Client.Maui.Tests;

public sealed class MauiViewModelTests
{
    private static ServiceProvider Provider()
    {
        ServiceCollection services = new();
        services.AddGamer();
        services.AddSingleton<IRandomnessUtil>(new FixtureRandomnessUtil([.. Enumerable.Range(0, 52)]));
        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task TicTacToe_WinOffersPlayAgainAndMovesFocusToIt()
    {
        using ServiceProvider provider = Provider();
        TicTacToeViewModel model = new(provider.CreateScope().ServiceProvider.GetRequiredService<ITicTacToeSessionManager>());
        await model.StartAsync();

        foreach (int move in new[] { 0, 3, 1, 4, 2 })
        {
            await model.PlaceAsync(model.Cells[move].Key!);
        }

        Assert.True(model.CanPlayAgain);
        Assert.Equal(TicTacToeViewModel.PlayAgainKey, model.FocusKey);
        Assert.Contains(model.Cells, cell => cell.Name.EndsWith("in winning line", StringComparison.Ordinal));

        await model.PlayAgainAsync();

        Assert.False(model.CanPlayAgain);
        Assert.All(model.Cells, cell => Assert.EndsWith("empty", cell.Name, StringComparison.Ordinal));
    }

    [Fact]
    public async Task Checkers_SelectionShowsDestinationsAndSelectingAgainCancels()
    {
        using ServiceProvider provider = Provider();
        CheckersViewModel model = new(provider.CreateScope().ServiceProvider.GetRequiredService<ICheckersSessionManager>());
        await model.StartAsync();
        PresentedControl[] squares() => [.. model.Rows.SelectMany(r => r).OfType<PresentedControl>()];

        await model.ChooseAsync(squares().First(s => s.Name.StartsWith("C3,", StringComparison.Ordinal)).Key!);

        Assert.Contains(squares(), s => s.Name == "C3, Red man, selected");
        Assert.Contains(squares(), s => s.Name == "D4, empty, legal destination");

        await model.ChooseAsync(squares().First(s => s.Name.StartsWith("C3,", StringComparison.Ordinal)).Key!);

        Assert.DoesNotContain(squares(), s => s.Name.EndsWith("selected", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Solitaire_RejectedMoveShowsTheManagersReasonAndCancelClearsSelection()
    {
        using ServiceProvider provider = Provider();
        SolitaireViewModel model = new(provider.CreateScope().ServiceProvider.GetRequiredService<ISolitaireSessionManager>());
        await model.StartAsync();

        string first = model.TableauPiles[0].Items.First(i => i.Key is not null).Key!;
        await model.ActivateAsync(first);
        Assert.True(model.HasSelection);

        await model.ActivateAsync(model.TableauPiles[1].Items.Last(i => i.Key is not null).Key!);
        Assert.NotNull(model.Rejection);

        Assert.Contains("cannot go on", model.Rejection, StringComparison.Ordinal);

        await model.ActivateAsync(first);
        Assert.True(model.HasSelection);
        model.CancelSelection();
        Assert.False(model.HasSelection);
        Assert.Null(model.Rejection);
    }
}
