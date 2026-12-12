namespace vc.Gamer.Manager.GameSession.Contract;

/// <summary>
/// Everything a client shows for one session: 64 squares in display order (rank 8 to rank 1, file A to H within a rank),
/// whose turn it is, whether that side is in check and where its king stands, the result once finished, and a status sentence.
/// </summary>
public sealed record ChessSessionView(
    string SessionId,
    IReadOnlyList<ChessSessionCell> Cells,
    ChessSessionSide? ActiveSide,
    bool InCheck,
    ChessSessionSquare? CheckedKing,
    ChessSessionOutcome? Outcome,
    string Status) : GameSessionView(SessionId, Status);
