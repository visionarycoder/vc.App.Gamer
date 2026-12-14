using vc.Gamer.Client.Maui.ViewModels;

namespace vc.Gamer.Client.Maui.Views;

public sealed class ChessRenderer(ChessViewModel model) : GameRenderer
{
    protected override MotionFamily Family => MotionFamily.Board;

    protected override View Build()
    {
        Grid board = new() { ColumnSpacing = 0, RowSpacing = 0, HorizontalOptions = LayoutOptions.Start };
        SemanticProperties.SetDescription(board, "Chess board");
        for (int index = 0; index < 8; index++)
        {
            board.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            board.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        }

        IReadOnlyList<PresentedControl> squares = model.Squares;
        for (int row = 0; row < 8; row++)
        {
            for (int column = 0; column < 8; column++)
            {
                PresentedControl square = squares[(row * 8) + column];
                board.Add(BoardSquare(square, () => model.ClickAsync(square.Key!), 52, "chess"), column, row);
            }
        }
        VerticalStackLayout layout = new() { Spacing = 12, Children = { Paragraph(model.Hint), OnBoard(board, "chess", 52, 8) } };
        if (model.CanPlayAgain)
        {
            layout.Add(Action(new PresentedControl(ChessViewModel.PlayAgainKey, "Play again", "Play again"), model.PlayAgainAsync));
        }

        return layout;
    }
}
