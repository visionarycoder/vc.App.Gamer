namespace vc.Gamer.Engine.BoardGames.Contract.Chess;

/// <summary>
/// What a viewer may see: 64 squares in display order (rank 8 to rank 1, file A to H within a rank),
/// the side to move during play, whether the side to move is in check and where its king stands, the outcome once finished, and a status sentence.
/// </summary>
public sealed record ChessView(
    IReadOnlyList<ChessSquareView> Squares,
    ChessSide? ActiveSide,
    bool InCheck,
    ChessSquare? CheckedKing,
    ChessOutcome? Outcome,
    string Status);
