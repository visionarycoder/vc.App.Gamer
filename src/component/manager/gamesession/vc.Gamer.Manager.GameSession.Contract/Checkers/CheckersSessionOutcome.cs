namespace vc.Gamer.Manager.GameSession.Contract;

/// <summary>The result the rules reported, unaltered. A draw has no winner.</summary>
public sealed record CheckersSessionOutcome(CheckersSessionOutcomeKind Kind, CheckersSessionSide? Winner, string Reason);
