using vc.Ifx.Component;

namespace vc.Gamer.Engine.CardGames.Contract.FiveCardStud;

/// <summary>
/// Two-player Five-Card Stud as deal and showdown (FCS-BR-001 to 005). Every operation is pure and synchronous. A rejection is
/// a failed response whose error carries one of <see cref="StudReasonCodes"/>; the supplied state is never changed.
/// The Engine never shuffles: a deal is made from an arrangement the caller supplies.
/// </summary>
public interface IFiveCardStudRefereeingEngine
{
    /// <summary>
    /// Deals a new hand from <paramref name="arrangement"/>, a permutation of 0 to <see cref="StudDeck.Size"/> minus 1 over the
    /// canonical deck order (suit Clubs, Diamonds, Hearts, Spades, then Ace to King within a suit). Cards are dealt one at a
    /// time, face up, alternating from Player One: entries 0, 2, 4, 6, 8 go to Player One and 1, 3, 5, 7, 9 to Player Two; the
    /// rest of the deck stays undealt. Allowed with no hand or after a showdown, not while a dealt hand awaits its showdown.
    /// </summary>
    ComponentResponse<StudState> Deal(StudState current, IReadOnlyList<int> arrangement);

    /// <summary>Turns a dealt hand into a showdown: both hands are ranked and compared (FCS-BR-002, FCS-BR-003).</summary>
    ComponentResponse<StudState> Showdown(StudState state);

    /// <summary>Ranks exactly five distinct cards (FCS-BR-002).</summary>
    ComponentResponse<StudHandValue> Evaluate(IReadOnlyList<StudCard> cards);

    /// <summary>
    /// Ranks two five-card hands and decides the result: the higher category wins; equal categories compare the ordered
    /// kickers; equal ranks tie and the pot is split. Suits never break a tie, and the two hands may hold identical cards (FCS-BR-003).
    /// </summary>
    ComponentResponse<StudShowdownResult> Compare(IReadOnlyList<StudCard> playerOne, IReadOnlyList<StudCard> playerTwo);

    ComponentResponse<StudView> ViewOf(StudState state);

    /// <summary>
    /// Returns the position as text: <c>phase=dealt|showdown;one=…;two=…</c>. A card is a rank (A 2-9 T J Q K) and a suit
    /// (C D H S); the five cards of a hand are separated by spaces in dealt order.
    /// </summary>
    ComponentResponse<string> Snapshot(StudState state);

    /// <summary>Rebuilds a state from <see cref="Snapshot"/> text, rejecting any position that cannot occur in play.</summary>
    ComponentResponse<StudState> Restore(string snapshot);
}
