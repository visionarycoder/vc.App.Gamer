namespace vc.Gamer.Engine.BoardGames.Contract.Checkers;

/// <summary>
/// What a viewer may see. <paramref name="Squares"/> lists the 32 dark squares from row 8 down to row 1, A to H within a row.
/// <paramref name="ChainFrom"/> is set while the active side must keep capturing with that piece.
/// </summary>
public sealed record CheckersView(
    IReadOnlyList<CheckersSquareView> Squares,
    CheckersSide? ActiveSide,
    CheckersOutcome? Outcome,
    IReadOnlyList<CheckersMoveOption> LegalMoves,
    CheckersSquare? ChainFrom,
    string Status);
