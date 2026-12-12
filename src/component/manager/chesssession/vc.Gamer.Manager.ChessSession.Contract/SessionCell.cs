namespace vc.Gamer.Manager.ChessSession.Contract;

/// <summary>A square as the player sees it; <paramref name="Name"/> is its accessible name, such as "E2, white pawn" or "E4, empty".</summary>
public sealed record SessionCell(SessionSquare Square, SessionPiece? Piece, string Name);
