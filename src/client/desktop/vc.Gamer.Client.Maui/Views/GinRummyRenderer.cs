using vc.Gamer.Client.Maui.ViewModels;

namespace vc.Gamer.Client.Maui.Views;

public sealed class GinRummyRenderer(GinRummyViewModel model) : GameRenderer
{
    protected override MotionFamily Family => MotionFamily.Card;

    protected override View Build()
    {
        VerticalStackLayout layout = new() { Spacing = 12 };
        VerticalStackLayout table = new() { Spacing = 8 };
        SemanticProperties.SetDescription(table, "Table");
        table.Add(Action(model.Stock, model.DrawStockAsync));
        table.Add(Action(model.Discard, model.DrawDiscardAsync));
        layout.Add(table);

        switch (model.Screen)
        {
            case GinRummyViewModel.GinScreen.HandOver:
                layout.Add(Heading(model.HandOverHeading));
                layout.Add(Paragraph(model.HandOverInstruction));
                layout.Add(Paragraph(model.HandOverCounts));
                layout.Add(Action(model.Reveal, model.RevealAsync));
                break;
            case GinRummyViewModel.GinScreen.Hand:
                layout.Add(Heading(model.HandHeading));
                layout.Add(Paragraph(model.HandSummary));
                HorizontalStackLayout cards = new() { Spacing = 6 };
                foreach (PresentedControl card in model.HandCards)
                {
                    cards.Add(Action(card, () =>
                    {
                        model.Choose(card.Key!);
                        return Task.CompletedTask;
                    }, 56));
                }

                layout.Add(new ScrollView { Orientation = ScrollOrientation.Horizontal, Content = cards });
                foreach (PresentedControl action in model.Actions)
                {
                    layout.Add(Action(action, ActionFor(action.Key!)));
                }

                break;
            case GinRummyViewModel.GinScreen.Result:
                layout.Add(Heading(model.ResultHeading));
                foreach (PresentedControl hand in model.ResultHands)
                {
                    layout.Add(Text(hand));
                }

                layout.Add(Action(model.Next, model.NextAsync));
                break;
            default:
                break;
        }

        return layout;
    }

    private Func<Task> ActionFor(string key) => key switch
    {
        "knock" => model.KnockAsync,
        "gin" => model.GinAsync,
        _ => model.DiscardAsync,
    };
}
