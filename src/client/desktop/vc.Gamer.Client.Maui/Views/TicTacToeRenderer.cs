using vc.Gamer.Client.Maui.ViewModels;

namespace vc.Gamer.Client.Maui.Views;

public sealed class TicTacToeRenderer(TicTacToeViewModel model) : GameRenderer
{
    protected override MotionFamily Family => MotionFamily.Board;

    protected override View Build()
    {
        Grid board = new() { ColumnSpacing = 0, RowSpacing = 0, HorizontalOptions = LayoutOptions.Start };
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
            board.Add(BoardSquare(cell, () => model.PlaceAsync(cell.Key!), 88, "tic_tac_toe"), index % 3, index / 3);
        }

        VerticalStackLayout layout = new() { Spacing = 12, Children = { OnBoard(board, "tic_tac_toe", 88, 3) } };
        if (model.CanPlayAgain)
        {
            layout.Add(Action(new PresentedControl(TicTacToeViewModel.PlayAgainKey, "Play again", "Play again"), model.PlayAgainAsync));
        }

        return layout;
    }
}
