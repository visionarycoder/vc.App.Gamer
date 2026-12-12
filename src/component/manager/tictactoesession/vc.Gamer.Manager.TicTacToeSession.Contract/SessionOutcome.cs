namespace vc.Gamer.Manager.TicTacToeSession.Contract;

/// <summary>The result the rules reported, unaltered. A win lists every completed line; a draw has no winner and no lines.</summary>
public sealed record SessionOutcome(SessionOutcomeKind Kind, SessionMark? Winner, IReadOnlyList<IReadOnlyList<SessionPosition>> WinningLines);
