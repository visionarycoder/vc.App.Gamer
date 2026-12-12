namespace vc.Gamer.Manager.ChessSession.Contract;

/// <summary>
/// Everything a client shows for one session: 64 squares in display order (rank 8 to rank 1, file A to H within a rank),
/// whose turn it is, whether that side is in check and where its king stands, the result once finished, and a status sentence.
/// </summary>
public sealed record SessionView(
    string SessionId,
    IReadOnlyList<SessionCell> Cells,
    SessionSide? ActiveSide,
    bool InCheck,
    SessionSquare? CheckedKing,
    SessionOutcome? Outcome,
    string Status);
