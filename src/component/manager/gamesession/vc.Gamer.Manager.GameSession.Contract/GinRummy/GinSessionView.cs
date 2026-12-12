namespace vc.Gamer.Manager.GameSession.Contract;

/// <summary>A card as the player sees it. <paramref name="Name"/> is the accessible name such as "Seven of Hearts"; <paramref name="Label"/> is the short form such as "7♥".</summary>
public sealed record GinSessionCard(int Rank, GinSessionSuit Suit, string Label, string Name);

/// <summary>A card in a shown hand; the knock and gin flags say whether discarding it would let the hand knock or go gin.</summary>
public sealed record GinSessionHandCard(GinSessionCard Card, bool InMeld, bool CanKnock, bool CanGin);

/// <summary>A shown hand with its melds and its deadwood points.</summary>
public sealed record GinSessionHand(IReadOnlyList<GinSessionHandCard> Cards, IReadOnlyList<IReadOnlyList<GinSessionCard>> Melds, int Deadwood);

/// <summary>The finished hand with both hands laid open. <paramref name="Scorer"/> is null when nobody scores.</summary>
public sealed record GinSessionResult(GinSessionResultKind Kind, GinSessionPlayer? Knocker, GinSessionPlayer? Scorer, int Points, GinSessionHand HandOne, GinSessionHand HandTwo);

/// <summary>
/// Everything a client shows for one session. While a hand is in play only the active player's hand is present, and only after
/// the hand-over is confirmed (<paramref name="HandHidden"/> is true until then); the other hand is never present. Stock count,
/// top discard and hand sizes are public. A finished hand lays both hands open in <paramref name="Result"/>.
/// </summary>
public sealed record GinSessionView(
    string SessionId,
    GinSessionPhase Phase,
    GinSessionPlayer? Active,
    GinSessionStage? Stage,
    bool HandHidden,
    int ScoreOne,
    int ScoreTwo,
    int TargetScore,
    int StockCount,
    GinSessionCard? DiscardTop,
    int DiscardCount,
    int HandSizeOne,
    int HandSizeTwo,
    GinSessionHand? ActiveHand,
    GinSessionResult? Result,
    GinSessionPlayer? Winner,
    string Status) : GameSessionView(SessionId, Status);
