using vc.Gamer.Client.Maui.ViewModels;

namespace vc.Gamer.Client.Maui.Views;

public sealed class SolitaireRenderer(SolitaireViewModel model) : GameRenderer
{
    protected override MotionFamily Family => MotionFamily.Card;

    protected override View Build()
    {
        HorizontalStackLayout foundations = new() { Spacing = 16 };
        SemanticProperties.SetDescription(foundations, "Foundations");
        foreach (PilePresentation pile in model.FoundationPiles)
        {
            foundations.Add(Pile(pile));
        }

        HorizontalStackLayout stockAndWaste = new() { Spacing = 16, Children = { Action(model.Stock, model.DrawAsync), Pile(model.WastePile) } };
        SemanticProperties.SetDescription(stockAndWaste, "Stock and waste");

        HorizontalStackLayout tableau = new() { Spacing = 16 };
        SemanticProperties.SetDescription(tableau, "Tableau");
        foreach (PilePresentation pile in model.TableauPiles)
        {
            tableau.Add(Pile(pile));
        }

        VerticalStackLayout layout = new()
        {
            Spacing = 16,
            Children = { new HorizontalStackLayout { Spacing = 40, Children = { stockAndWaste, foundations } }, new ScrollView { Orientation = ScrollOrientation.Horizontal, Content = tableau } },
        };
        if (model.HasSelection)
        {
            layout.Add(Action(new PresentedControl("cancel", "Cancel selection", "Cancel selection"), () =>
            {
                model.CancelSelection();
                return Task.CompletedTask;
            }));
        }

        if (model.CanStartNewDeal)
        {
            layout.Add(Action(new PresentedControl(SolitaireViewModel.NewDealKey, "New deal", "New deal"), model.NewDealAsync));
        }

        return layout;
    }

    private VerticalStackLayout Pile(PilePresentation pile)
    {
        VerticalStackLayout column = new() { Spacing = 4, WidthRequest = 150 };
        SemanticProperties.SetDescription(column, pile.Name);
        if (pile.EmptyText is not null)
        {
            column.Add(Paragraph(pile.EmptyText));
        }

        foreach (PresentedControl item in pile.Items)
        {
            column.Add(item.Key is null ? Text(item) : Action(item, () => model.ActivateAsync(item.Key)));
        }

        if (pile.Target is { } target)
        {
            column.Add(Action(target, () => model.ActivateAsync(target.Key!)));
        }

        return column;
    }
}
