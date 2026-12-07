namespace Gamer.Games.TicTacToe;

/// <summary>
/// The two player roles. None is the zero value so an uninitialized mark is an empty cell, never X.
/// </summary>
public enum Mark
{
    /// <summary>No mark: an empty cell or no active player.</summary>
    None = 0,

    /// <summary>The X role. X moves first in every game.</summary>
    X = 1,

    /// <summary>The O role.</summary>
    O = 2,
}

/// <summary>Mark helpers for the Tic-Tac-Toe rules.</summary>
public static class Marks
{
    /// <summary>Returns the opposing role, or None for None.</summary>
    /// <param name="mark">The mark to oppose.</param>
    /// <returns>The other playing mark.</returns>
    public static Mark OpponentOf(this Mark mark) => mark switch
    {
        Mark.X => Mark.O,
        Mark.O => Mark.X,
        _ => Mark.None,
    };
}
