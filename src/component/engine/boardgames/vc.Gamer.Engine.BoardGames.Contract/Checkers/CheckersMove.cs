namespace vc.Gamer.Engine.BoardGames.Contract.Checkers;

/// <summary>
/// One step of a turn: a plain diagonal step, or one jump. A capture chain is several jumps by the same piece;
/// the turn passes only after the last one.
/// </summary>
public sealed record CheckersMove(CheckersSide Side, CheckersSquare From, CheckersSquare To);
