namespace vc.Gamer.Engine.TicTacToeRefereeing.Contract;

/// <summary>The result of a finished game. A draw has no winner and no lines; a win lists every completed line.</summary>
public sealed record TicTacToeOutcome(
    TicTacToeOutcomeKind Kind,
    TicTacToeMark? Winner,
    IReadOnlyList<IReadOnlyList<TicTacToeCell>> WinningLines);
