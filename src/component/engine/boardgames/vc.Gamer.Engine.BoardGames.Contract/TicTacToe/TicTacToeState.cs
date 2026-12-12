namespace vc.Gamer.Engine.BoardGames.Contract.TicTacToe;

/// <summary>
/// An immutable game position. Cells run A1 B1 C1 A2 B2 C2 A3 B3 C3. Obtain states only from
/// <see cref="NoGame"/> and the Engine operations.
/// </summary>
public sealed record TicTacToeState(
    TicTacToePhase Phase,
    IReadOnlyList<TicTacToeMark?> Cells,
    TicTacToeMark? ActiveMark)
{
    /// <summary>The position before any game has started.</summary>
    public static TicTacToeState NoGame { get; } = new(TicTacToePhase.NoGame, new TicTacToeMark?[9], null);
}
