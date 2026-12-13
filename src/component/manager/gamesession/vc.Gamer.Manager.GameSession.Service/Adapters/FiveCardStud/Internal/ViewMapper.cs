using vc.Gamer.Engine.CardGames.Contract.FiveCardStud;
using vc.Gamer.Manager.GameSession.Contract;

namespace vc.Gamer.Manager.GameSession.Service.Adapters.FiveCardStud.Internal;

internal static class ViewMapper
{
    public static StudSessionView ToSessionView(string sessionId, StudView view) => new(
        sessionId,
        view.Phase == StudPhase.Showdown,
        ToHand(view.PlayerOne),
        ToHand(view.PlayerTwo),
        view.Outcome is null ? null : new StudSessionOutcome((StudSessionOutcomeKind)(int)view.Outcome.Kind, view.Outcome.Reason),
        view.Status);

    private static StudSessionHand ToHand(StudHandView hand) => new(
        [.. hand.Cards.Select(card => new StudSessionCard(card.Card.Rank, (StudSessionSuit)(int)card.Card.Suit, card.Label, card.Name))],
        hand.Value is null ? null : new StudSessionRank((StudSessionHandCategory)(int)hand.Value.Category, hand.Value.Description));
}
