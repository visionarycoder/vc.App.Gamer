namespace vc.Gamer.Engine.BoardGames.Contract.TicTacToe;

/// <summary>A request to place <paramref name="Mark"/> at <paramref name="Cell"/>.</summary>
public sealed record TicTacToeMove(TicTacToeMark Mark, TicTacToeCell Cell);
