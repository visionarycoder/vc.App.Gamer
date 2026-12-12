namespace vc.Gamer.Manager.GameSession.Contract;

/// <summary>
/// Everything a client shows for one session: the 32 dark squares from row 8 down to row 1 (A to H within a row), whose turn it is,
/// the steps allowed now, the piece that must keep capturing, the result once finished, and a status sentence.
/// </summary>
public sealed record CheckersSessionView(
    string SessionId,
    IReadOnlyList<CheckersSessionSquare> Squares,
    CheckersSessionSide? ActiveSide,
    CheckersSessionOutcome? Outcome,
    IReadOnlyList<CheckersSessionMoveOption> LegalMoves,
    CheckersSessionPosition? ChainFrom,
    string Status) : GameSessionView(SessionId, Status);
