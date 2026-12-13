using vc.Gamer.Client.Maui.ViewModels;
using vc.Gamer.Manager.Catalog.Contract;

namespace vc.Gamer.Client.Maui.Views;

public partial class CatalogPage : ContentPage
{
    private readonly IServiceProvider services;
    private readonly CatalogViewModel model;

    public CatalogPage(IServiceProvider services, ICatalogManager catalog)
    {
        this.services = services;
        model = new CatalogViewModel(catalog, [.. GameScreens.All.Select(screen => screen.Key)]);
        InitializeComponent();
        DeckPicker.ItemsSource = DeckImages.Decks.Select(deck => deck.Name).ToList();
        DeckPicker.SelectedIndex = Math.Max(0, DeckImages.Decks.ToList().FindIndex(deck => deck.Key == DeckImages.Key));
        DeckPicker.SelectedIndexChanged += (_, _) =>
        {
            if (DeckPicker.SelectedIndex >= 0)
            {
                DeckImages.Key = DeckImages.Decks[DeckPicker.SelectedIndex].Key;
            }
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await model.LoadAsync(CancellationToken.None);
        Draw();
    }

    private void Draw()
    {
        Groups.Children.Clear();
        MessageLabel.IsVisible = model.Failed;
        MessageLabel.Text = "The list of games could not be loaded.";
        if (model.Failed)
        {
            SemanticScreenReader.Announce(MessageLabel.Text);
        }

        foreach (CatalogGroup group in model.Groups)
        {
            Label heading = new() { Text = group.Heading, FontSize = 22, FontAttributes = FontAttributes.Bold };
            SemanticProperties.SetHeadingLevel(heading, SemanticHeadingLevel.Level2);
            VerticalStackLayout section = new() { Spacing = 6, Children = { heading } };
            foreach (CatalogItem item in group.Items)
            {
                if (item.IsPlayable)
                {
                    Button button = new() { Text = item.Name, AutomationId = $"game-{item.GameKey}", HorizontalOptions = LayoutOptions.Start, ImageSource = FluentIcons.Image(FluentIcons.Games) };
                    SemanticProperties.SetDescription(button, item.Name);
                    button.Clicked += async (_, _) => await OpenAsync(item.GameKey);
                    section.Add(button);
                }
                else
                {
                    Label label = new() { Text = item.Text };
                    SemanticProperties.SetDescription(label, item.Text);
                    section.Add(label);
                }
            }

            Groups.Add(section);
        }
    }

    private async Task OpenAsync(string gameKey)
    {
        GameScreen screen = GameScreens.All.Single(candidate => candidate.Key == gameKey);

        // Each game owns a scope so its game state is discarded when the player leaves.
        IServiceScope scope = services.CreateScope();
        await Navigation.PushAsync(new GamePage(screen, scope));
    }
}
