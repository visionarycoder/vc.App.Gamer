using vc.Gamer.Engine.CardGames.Contract.Solitaire;
using vc.Gamer.Manager.GameSession.Contract;

namespace vc.Gamer.Manager.GameSession.Service.Adapters.Solitaire.Internal;

internal static class ViewMapper
{
    public static SolitaireSessionView ToSessionView(string sessionId, SolitaireView view) => new(
        sessionId,
        view.Pass,
        view.PassLimit,
        view.StockCount,
        [.. view.Waste.Select(ToCard)],
        [.. view.Tableau.Select(pile => (IReadOnlyList<SolitaireSessionCard>)[.. pile.Select(ToCard)])],
        [.. view.Foundations.Select(pile => (IReadOnlyList<SolitaireSessionCard>)[.. pile.Select(ToCard)])],
        view.Outcome is null ? null : new SolitaireSessionOutcome(view.Outcome.Kind == SolitaireOutcomeKind.Win ? SolitaireSessionOutcomeKind.Win : SolitaireSessionOutcomeKind.Stuck, view.Outcome.Reason),
        view.Status);

    public static SolitairePile ToEngine(SolitaireSessionPile pile) => new(
        pile.Kind switch
        {
            SolitaireSessionPileKind.Waste => SolitairePileKind.Waste,
            SolitaireSessionPileKind.Tableau => SolitairePileKind.Tableau,
            SolitaireSessionPileKind.Foundation => SolitairePileKind.Foundation,
            _ => (SolitairePileKind)(-1),
        },
        pile.Index);

    public static SolitaireSessionPile ToSession(SolitairePile pile) => new((SolitaireSessionPileKind)(int)pile.Kind, pile.Index);

    private static SolitaireSessionCard ToCard(SolitaireCardView card) => new(
        card.FaceUp,
        card.Card?.Rank ?? 0,
        card.Card is null ? null : (SolitaireSessionSuit)(int)card.Card.Suit,
        card.Label,
        card.Name);
}
