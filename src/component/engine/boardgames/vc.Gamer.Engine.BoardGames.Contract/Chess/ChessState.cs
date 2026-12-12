namespace vc.Gamer.Engine.BoardGames.Contract.Chess;

/// <summary>
/// An immutable game position. <paramref name="Board"/> has 64 entries, A1 B1 .. H1 A2 .. H8.
/// <paramref name="PositionHistory"/> holds a key for each position since the last capture or pawn move, ending with the current one.
/// Obtain states only from <see cref="NoGame"/> and the Engine operations.
/// </summary>
public sealed record ChessState(
    ChessPhase Phase,
    IReadOnlyList<ChessPiece?> Board,
    ChessSide ActiveSide,
    ChessCastlingRights Castling,
    ChessSquare? EnPassantTarget,
    int HalfmoveClock,
    int FullmoveNumber,
    IReadOnlyList<string> PositionHistory)
{
    /// <summary>The position before any game has started.</summary>
    public static ChessState NoGame { get; } = new(ChessPhase.NoGame, new ChessPiece?[64], ChessSide.White, ChessCastlingRights.None, null, 0, 1, []);
}
