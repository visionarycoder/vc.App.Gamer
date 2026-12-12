namespace vc.Gamer.Manager.GameSession.Contract;

/// <summary>The result the rules reported, unaltered. A win lists every completed line; a draw has no winner and no lines.</summary>
public sealed record TicTacToeSessionOutcome(TicTacToeSessionOutcomeKind Kind, TicTacToeSessionMark? Winner, IReadOnlyList<IReadOnlyList<TicTacToeSessionPosition>> WinningLines);
