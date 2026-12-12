namespace vc.Gamer.Manager.TicTacToeSession.Contract;

/// <summary>Everything a client shows for one session: nine cells row by row, whose turn it is, the result once finished, and a status sentence.</summary>
public sealed record SessionView(
    string SessionId,
    IReadOnlyList<SessionCell> Cells,
    SessionMark? ActiveMark,
    SessionOutcome? Outcome,
    string Status);
