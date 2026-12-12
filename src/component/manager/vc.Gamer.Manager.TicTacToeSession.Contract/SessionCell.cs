namespace vc.Gamer.Manager.TicTacToeSession.Contract;

/// <summary>A cell as the player sees it; <paramref name="Name"/> is its accessible name, such as "A1, empty" or "A1, X".</summary>
public sealed record SessionCell(SessionPosition Position, SessionMark? Mark, string Name);
