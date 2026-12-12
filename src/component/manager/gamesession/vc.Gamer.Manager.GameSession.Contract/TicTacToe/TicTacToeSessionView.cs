namespace vc.Gamer.Manager.GameSession.Contract;

/// <summary>Everything a client shows for one session: nine cells row by row, whose turn it is, the result once finished, and a status sentence.</summary>
public sealed record TicTacToeSessionView(
    string SessionId,
    IReadOnlyList<TicTacToeSessionCell> Cells,
    TicTacToeSessionMark? ActiveMark,
    TicTacToeSessionOutcome? Outcome,
    string Status) : GameSessionView(SessionId, Status);
