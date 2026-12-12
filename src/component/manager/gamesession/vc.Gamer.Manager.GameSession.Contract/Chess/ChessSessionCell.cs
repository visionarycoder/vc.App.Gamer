namespace vc.Gamer.Manager.GameSession.Contract;

/// <summary>A square as the player sees it; <paramref name="Name"/> is its accessible name, such as "E2, white pawn" or "E4, empty".</summary>
public sealed record ChessSessionCell(ChessSessionSquare Square, ChessSessionPiece? Piece, string Name);
