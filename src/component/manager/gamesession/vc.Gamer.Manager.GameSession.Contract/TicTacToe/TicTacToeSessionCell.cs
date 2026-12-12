namespace vc.Gamer.Manager.GameSession.Contract;

/// <summary>A cell as the player sees it; <paramref name="Name"/> is its accessible name, such as "A1, empty" or "A1, X".</summary>
public sealed record TicTacToeSessionCell(TicTacToeSessionPosition Position, TicTacToeSessionMark? Mark, string Name);
