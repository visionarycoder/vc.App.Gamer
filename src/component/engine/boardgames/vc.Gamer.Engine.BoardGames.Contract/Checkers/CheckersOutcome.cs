namespace vc.Gamer.Engine.BoardGames.Contract.Checkers;

/// <summary>The result of a finished game. A draw has no winner. <paramref name="Reason"/> is a sentence such as "Black has no legal move."</summary>
public sealed record CheckersOutcome(CheckersOutcomeKind Kind, CheckersSide? Winner, string Reason);
