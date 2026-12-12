namespace vc.Gamer.Manager.GameSession.Contract;

/// <summary>
/// Everything a client shows for one session: the pass in use, the stock count, the waste (last is top), seven tableau piles
/// and four foundations (last is top), the result once finished, and a status sentence.
/// </summary>
public sealed record SolitaireSessionView(
    string SessionId,
    int Pass,
    int PassLimit,
    int StockCount,
    IReadOnlyList<SolitaireSessionCard> Waste,
    IReadOnlyList<IReadOnlyList<SolitaireSessionCard>> Tableau,
    IReadOnlyList<IReadOnlyList<SolitaireSessionCard>> Foundations,
    SolitaireSessionOutcome? Outcome,
    string Status) : GameSessionView(SessionId, Status);
