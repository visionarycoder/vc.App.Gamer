using Gamer.Ifx;

namespace Gamer.Games.TicTacToe;

/// <summary>
/// Registers Tic-Tac-Toe in the shell catalog: a board game, key "tic-tac-toe".
/// </summary>
public sealed class TicTacToeFactory : IGameFactory
{
    /// <summary>The stable catalog key for Tic-Tac-Toe.</summary>
    public const string GameKey = "tic-tac-toe";

    /// <summary>The catalog identity declared by this game.</summary>
    public static GameDescriptor Descriptor { get; } =
        new(GameKey, "Tic-Tac-Toe", GameCategory.Board);

    GameDescriptor IGameFactory.Descriptor => Descriptor;

    /// <summary>Creates a fresh session governed by the Tic-Tac-Toe rules engine.</summary>
    /// <returns>A new session; call NewGame to start play.</returns>
    public IGameSession CreateSession() => new TicTacToeGame();
}
