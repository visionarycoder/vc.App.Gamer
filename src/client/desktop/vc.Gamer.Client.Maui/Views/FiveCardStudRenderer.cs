using vc.Gamer.Client.Maui.ViewModels;

namespace vc.Gamer.Client.Maui.Views;

public sealed class FiveCardStudRenderer(FiveCardStudViewModel model) : GameRenderer
{
    protected override MotionFamily Family => MotionFamily.Card;

    protected override View Build()
    {
        VerticalStackLayout layout = new()
        {
            Spacing = 16,
            Children =
            {
                Hand(model.PlayerOneHeading, model.PlayerOneCards, model.PlayerOneRank, model.PlayerOneWon),
                Hand(model.PlayerTwoHeading, model.PlayerTwoCards, model.PlayerTwoRank, model.PlayerTwoWon),
            },
        };
        layout.Add(model.ShowdownCalled
            ? Action(new PresentedControl(FiveCardStudViewModel.NewDealKey, "New deal", "New deal"), model.NewDealAsync)
            : Action(new PresentedControl("showdown", "Showdown", "Showdown"), model.ShowdownAsync));
        return layout;
    }

    private VerticalStackLayout Hand(string heading, IReadOnlyList<PresentedControl> cards, string? rank, bool won)
    {
        HorizontalStackLayout row = new() { Spacing = 8 };
        SemanticProperties.SetDescription(row, $"{heading} cards");
        foreach (PresentedControl card in cards)
        {
            if (DeckImages.Face(card.Text) is { } face)
            {
                Image image = new() { Source = face, HeightRequest = 101, BackgroundColor = won ? Color.FromArgb("#FFE680") : Colors.Transparent };
                SemanticProperties.SetDescription(image, card.Name);
                row.Add(image);
                continue;
            }

            Label label = Text(card, 24);
            label.BackgroundColor = won ? Color.FromArgb("#FFE680") : Color.FromArgb("#F2F2F2");
            label.Padding = new Thickness(10, 8);
            row.Add(label);
        }

        VerticalStackLayout section = new() { Spacing = 6, Children = { Heading(heading), row } };
        if (rank is not null)
        {
            section.Add(Paragraph(rank));
        }

        return section;
    }
}
