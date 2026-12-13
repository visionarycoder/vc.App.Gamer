using vc.Gamer.Client.Maui.ViewModels;

namespace vc.Gamer.Client.Maui.Views;

public sealed class CheckersRenderer(CheckersViewModel model) : GameRenderer
{
    protected override MotionFamily Family => MotionFamily.Board;

    protected override View Build()
    {
        Grid board = new() { ColumnSpacing = 2, RowSpacing = 2, HorizontalOptions = LayoutOptions.Start };
        SemanticProperties.SetDescription(board, "Checkers board");
        for (int index = 0; index < 8; index++)
        {
            board.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            board.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        }

        IReadOnlyList<IReadOnlyList<PresentedControl?>> rows = model.Rows;
        for (int row = 0; row < rows.Count; row++)
        {
            for (int column = 0; column < rows[row].Count; column++)
            {
                if (rows[row][column] is { } square)
                {
                    board.Add(Action(square, () => model.ChooseAsync(square.Key!), 52), column, row);
                }
                else
                {
                    board.Add(new BoxView { Color = Color.FromArgb("#D8D8D8"), WidthRequest = 52, HeightRequest = 52 }, column, row);
                }
            }
        }

        VerticalStackLayout layout = new()
        {
            Spacing = 12,
            Children = { Paragraph("Select a piece, then select the square to move it to."), board },
        };
        if (model.CanPlayAgain)
        {
            layout.Add(Action(new PresentedControl(CheckersViewModel.PlayAgainKey, "Play again", "Play again"), model.PlayAgainAsync));
        }

        return layout;
    }
}
