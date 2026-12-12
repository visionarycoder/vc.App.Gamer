namespace vc.Gamer.Engine.BoardGames.Contract.Checkers;

/// <summary>
/// An immutable game position. <paramref name="Squares"/> holds the 32 dark squares row by row from row 1 (A1 C1 E1 G1, B2 D2 F2 H2, ...).
/// <paramref name="QuietPlies"/> counts consecutive moves with no capture and no man move. Obtain states only from
/// <see cref="NoGame"/> and the Engine operations.
/// </summary>
public sealed record CheckersState(
    CheckersPhase Phase,
    IReadOnlyList<CheckersPiece?> Squares,
    CheckersSide? ActiveSide,
    CheckersSide? Winner,
    CheckersSquare? ChainFrom,
    int QuietPlies)
{
    /// <summary>The position before any game has started.</summary>
    public static CheckersState NoGame { get; } = new(CheckersPhase.NoGame, new CheckersPiece?[32], null, null, null, 0);
}
