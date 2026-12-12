namespace vc.Gamer.Engine.BoardGames.Contract.Chess;

/// <summary>
/// A request by <paramref name="Side"/> to move the piece on <paramref name="From"/> to <paramref name="To"/>.
/// Castling is the king's two-square move; en passant is the pawn's diagonal move; promotion is automatic.
/// </summary>
public sealed record ChessMove(ChessSide Side, ChessSquare From, ChessSquare To);
