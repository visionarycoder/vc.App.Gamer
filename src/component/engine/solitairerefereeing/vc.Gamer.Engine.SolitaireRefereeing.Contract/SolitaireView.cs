namespace vc.Gamer.Engine.SolitaireRefereeing.Contract;

/// <summary>
/// What a viewer may see: the stock count, the whole waste (last is top), the pass in use, seven tableau piles and four
/// foundations (last is top), the outcome once finished, and a status sentence.
/// </summary>
public sealed record SolitaireView(
    int Pass,
    int PassLimit,
    int StockCount,
    IReadOnlyList<SolitaireCardView> Waste,
    IReadOnlyList<IReadOnlyList<SolitaireCardView>> Tableau,
    IReadOnlyList<IReadOnlyList<SolitaireCardView>> Foundations,
    SolitaireOutcome? Outcome,
    string Status);
