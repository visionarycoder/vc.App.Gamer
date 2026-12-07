using Gamer.Games.TicTacToe;

namespace Gamer.Games.TicTacToe.Tests;

/// <summary>
/// Plays coordinate sequences with alternating marks starting from X, exactly as the
/// acceptance scenarios describe them.
/// </summary>
internal static class Sequences
{
    /// <summary>Starts a game and plays each coordinate as the active mark, in order.</summary>
    /// <param name="game">The session to play.</param>
    /// <param name="coordinates">Successive coordinate texts, starting with X.</param>
    /// <returns>The last attempt outcome.</returns>
    public static MoveAttempt PlayFromNewGame(TicTacToeGame game, params string[] coordinates)
    {
        if (game.CanNewGame)
        {
            game.NewGame();
        }

        var mark = Mark.X;
        MoveAttempt last = default;
        foreach (var coordinate in coordinates)
        {
            last = game.Play(mark, coordinate);
            if (last.Accepted)
            {
                mark = mark.OpponentOf();
            }
        }

        return last;
    }
}
