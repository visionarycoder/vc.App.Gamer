namespace vc.Gamer.Engine.BoardGames.Contract.Chess;

/// <summary>The result of a finished game. Only checkmate has a winner; every other kind is a draw.</summary>
public sealed record ChessOutcome(ChessOutcomeKind Kind, ChessSide? Winner);
