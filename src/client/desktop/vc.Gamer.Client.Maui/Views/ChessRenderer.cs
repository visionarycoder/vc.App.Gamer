using vc.Gamer.Client.Maui.ViewModels;

namespace vc.Gamer.Client.Maui.Views;

public sealed class ChessRenderer(ChessViewModel model) : GameRenderer
{
    protected override MotionFamily Family => MotionFamily.Board;

    protected override View Build()
    {
        Grid board = new() { ColumnSpacing = 2, RowSpacing = 2, HorizontalOptions = LayoutOptions.Start };
        SemanticProperties.SetDescription(board, "Chess board");
        for (int index = 0; index < 9; index++)
        {
            board.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            board.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        }

        for (int file = 0; file < 8; file++)
        {
            Label header = new() { Text = ((char)('A' + file)).ToString(), HorizontalTextAlignment = TextAlignment.Center };
            SemanticProperties.SetDescription(header, $"File {(char)('A' + file)}");
            board.Add(header, file + 1, 0);
        }

        IReadOnlyList<PresentedControl> squares = model.Squares;
        for (int row = 0; row < 8; row++)
        {
            Label rank = new() { Text = (8 - row).ToString(System.Globalization.CultureInfo.InvariantCulture), VerticalTextAlignment = TextAlignment.Center };
            SemanticProperties.SetDescription(rank, $"Rank {8 - row}");
            board.Add(rank, 0, row + 1);
            for (int column = 0; column < 8; column++)
            {
                PresentedControl square = squares[(row * 8) + column];
                board.Add(Action(square, () => model.ClickAsync(square.Key!), 52), column + 1, row + 1);
            }
        }

        VerticalStackLayout layout = new() { Spacing = 12, Children = { Paragraph(model.Hint), board } };
        if (model.CanPlayAgain)
        {
            layout.Add(Action(new PresentedControl(ChessViewModel.PlayAgainKey, "Play again", "Play again"), model.PlayAgainAsync));
        }

        return layout;
    }
}
