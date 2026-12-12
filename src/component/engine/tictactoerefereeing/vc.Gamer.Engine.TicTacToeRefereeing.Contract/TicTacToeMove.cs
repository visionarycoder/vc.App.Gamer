namespace vc.Gamer.Engine.TicTacToeRefereeing.Contract;

/// <summary>A request to place <paramref name="Mark"/> at <paramref name="Cell"/>.</summary>
public sealed record TicTacToeMove(TicTacToeMark Mark, TicTacToeCell Cell);
