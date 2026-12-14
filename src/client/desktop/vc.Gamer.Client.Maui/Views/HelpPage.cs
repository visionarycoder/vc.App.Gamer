using vc.Gamer.Client.Maui.ViewModels;
using vc.Gamer.Manager.Catalog.Contract;

namespace vc.Gamer.Client.Maui.Views;

/// <summary>A game's help page (UI-FR-006): headings, then Goal, Rules, Controls and Tips; closing pops back to where the player was.</summary>
public sealed class HelpPage : ContentPage
{
    private readonly HelpViewModel model;
    private readonly FirstPlayCoach coach;
    private readonly VerticalStackLayout body = new() { Padding = 20, Spacing = 10 };

    public HelpPage(string gameKey, ICatalogManager catalog)
    {
        model = new HelpViewModel(catalog, gameKey);
        coach = new FirstPlayCoach(new PreferencesFirstPlayStore(), gameKey);
        Title = "How to play";
        Content = new ScrollView { Content = body };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await model.LoadAsync(CancellationToken.None);
        Draw();
    }

    private static Label Heading(string text, int size, SemanticHeadingLevel level)
    {
        Label label = new() { Text = text, FontSize = size, FontAttributes = FontAttributes.Bold };
        SemanticProperties.SetHeadingLevel(label, level);
        return label;
    }

    private void Draw()
    {
        Title = model.Title;
        body.Children.Clear();
        Button close = new() { Text = "Close help", AutomationId = "close-help", HorizontalOptions = LayoutOptions.Start };
        SemanticProperties.SetDescription(close, "Close help and go back");
        close.Clicked += async (_, _) => await Navigation.PopAsync();
        body.Add(close);
        body.Add(Heading(model.Title, 28, SemanticHeadingLevel.Level1));
        if (model.Failed)
        {
            Label failed = new() { Text = "There is no help for that game.", AutomationId = "help-message" };
            body.Add(failed);
            SemanticScreenReader.Announce(failed.Text);
            return;
        }

        foreach (HelpSection section in model.Sections)
        {
            body.Add(Heading(section.Heading, 22, SemanticHeadingLevel.Level2));
            foreach (string line in section.Lines)
            {
                body.Add(new Label { Text = section.Lines.Count > 1 ? $"• {line}" : line });
            }
        }

        body.Add(Heading("First-play hints", 22, SemanticHeadingLevel.Level2));
        Label status = new();
        Button replay = new() { Text = "Show the first-play hint again", AutomationId = "replay-hint", HorizontalOptions = LayoutOptions.Start };
        replay.Clicked += (_, _) =>
        {
            coach.Replay();
            status.Text = $"The hint will show the next time you open {model.Title["How to play ".Length..]}.";
            SemanticScreenReader.Announce(status.Text);
        };
        body.Add(replay);
        body.Add(status);
    }
}
