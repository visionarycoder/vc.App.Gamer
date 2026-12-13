using vc.Gamer.Client.Maui.ViewModels;

namespace vc.Gamer.Client.Maui.Views;

public sealed class TicTacToeRenderer(TicTacToeViewModel model) : GameRenderer
{
    protected override MotionFamily Family => MotionFamily.Board;

    protected override View Build()
    {
        Grid board = new() { ColumnSpacing = 4, RowSpacing = 4, HorizontalOptions = LayoutOptions.Start };
        SemanticProperties.SetDescription(board, "Tic-Tac-Toe board");
        for (int index = 0; index < 3; index++)
        {
            board.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            board.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        }

        IReadOnlyList<PresentedControl> cells = model.Cells;
        for (int index = 0; index < cells.Count; index++)
        {
            PresentedControl cell = cells[index];
            board.Add(Action(cell, () => model.PlaceAsync(cell.Key!), 72), index % 3, index / 3);
        }

        VerticalStackLayout layout = new() { Spacing = 12, Children = { board } };
        if (model.CanPlayAgain)
        {
            layout.Add(Action(new PresentedControl(TicTacToeViewModel.PlayAgainKey, "Play again", "Play again"), model.PlayAgainAsync));
        }

        return layout;
    }
}
