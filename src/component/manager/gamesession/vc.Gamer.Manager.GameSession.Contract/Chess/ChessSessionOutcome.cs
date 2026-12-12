namespace vc.Gamer.Manager.GameSession.Contract;

/// <summary>The result the rules reported, unaltered. Only checkmate has a winner; every other kind is a draw.</summary>
public sealed record ChessSessionOutcome(ChessSessionOutcomeKind Kind, ChessSessionSide? Winner);
