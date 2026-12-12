namespace vc.Gamer.Engine.BoardGames.Contract.Chess;

/// <summary>A square as a viewer sees it. <paramref name="Name"/> is the accessible name, such as "E2, white pawn" or "E4, empty".</summary>
public sealed record ChessSquareView(ChessSquare Square, ChessPiece? Piece, string Name);
