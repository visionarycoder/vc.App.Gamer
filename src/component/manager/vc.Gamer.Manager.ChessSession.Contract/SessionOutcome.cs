namespace vc.Gamer.Manager.ChessSession.Contract;

/// <summary>The result the rules reported, unaltered. Only checkmate has a winner; every other kind is a draw.</summary>
public sealed record SessionOutcome(SessionOutcomeKind Kind, SessionSide? Winner);
