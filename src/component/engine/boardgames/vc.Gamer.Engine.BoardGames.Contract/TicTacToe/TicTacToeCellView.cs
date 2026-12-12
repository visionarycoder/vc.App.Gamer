namespace vc.Gamer.Engine.BoardGames.Contract.TicTacToe;

/// <summary>A cell as a viewer sees it. <paramref name="Name"/> is the accessible name, such as "A1, empty" or "A1, X".</summary>
public sealed record TicTacToeCellView(TicTacToeCell Cell, TicTacToeMark? Mark, string Name);
