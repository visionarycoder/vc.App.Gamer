namespace vc.Gamer.Engine.GinRummyRefereeing.Contract;

/// <summary>The best meld arrangement of a hand: disjoint melds, the cards left over and their point total (GIN-BR-003, GIN-BR-004).</summary>
public sealed record GinAnalysis(IReadOnlyList<IReadOnlyList<GinCard>> Melds, IReadOnlyList<GinCard> Deadwood, int DeadwoodPoints);

/// <summary>A card in a shown hand. The knock and gin flags say whether discarding this card would let the hand knock or gin.</summary>
public sealed record GinHandCardView(GinCardView Card, bool InMeld, bool CanKnock, bool CanGin);

/// <summary>A shown hand with its melds (each a list of card views) and deadwood points.</summary>
public sealed record GinHandView(IReadOnlyList<GinHandCardView> Cards, IReadOnlyList<IReadOnlyList<GinCardView>> Melds, int Deadwood);

/// <summary>The finished hand with both hands laid open.</summary>
public sealed record GinHandResultView(GinResultKind Kind, GinPlayer? Knocker, GinPlayer? Scorer, int Points, GinHandView HandOne, GinHandView HandTwo);

/// <summary>
/// What the two players may see. While a hand is in play <paramref name="ActiveHand"/> is present only after the hand-over was
/// confirmed and the other hand is never present; only hand sizes, the stock count and the top discard are public. A finished
/// hand lays both hands open in <paramref name="Result"/>. <paramref name="Winner"/> is set once the game is over.
/// </summary>
public sealed record GinView(
    GinPhase Phase,
    GinPlayer? Active,
    GinStage? Stage,
    bool HandHidden,
    int ScoreOne,
    int ScoreTwo,
    int TargetScore,
    int StockCount,
    GinCardView? DiscardTop,
    int DiscardCount,
    int HandSizeOne,
    int HandSizeTwo,
    GinHandView? ActiveHand,
    GinHandResultView? Result,
    GinPlayer? Winner,
    string Status);
