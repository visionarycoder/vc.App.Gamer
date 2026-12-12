namespace vc.Gamer.Manager.CheckersSession.Contract;

/// <summary>A dark square as the player sees it; <paramref name="Name"/> is its accessible name, such as "B3, Red man" or "A1, empty".</summary>
public sealed record CheckersSessionSquare(CheckersSessionPosition Position, CheckersSessionPiece? Piece, string Name);
