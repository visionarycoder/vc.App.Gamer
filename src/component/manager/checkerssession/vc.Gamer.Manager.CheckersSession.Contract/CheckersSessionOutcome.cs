namespace vc.Gamer.Manager.CheckersSession.Contract;

/// <summary>The result the rules reported, unaltered. A draw has no winner.</summary>
public sealed record CheckersSessionOutcome(CheckersSessionOutcomeKind Kind, CheckersSessionSide? Winner, string Reason);
