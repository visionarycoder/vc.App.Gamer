using vc.Ifx.Component;

namespace vc.Gamer.Engine.CardGames.Contract.Solitaire;

/// <summary>
/// The Klondike draw-one rules with a three-pass stock (ADR-021). Every operation is pure and synchronous. A rejection is a
/// failed response whose error carries one of <see cref="SolitaireReasonCodes"/>; the supplied state is never changed.
/// The Engine never shuffles: a deal is made from an arrangement the caller supplies.
/// </summary>
public interface ISolitaireRefereeingEngine
{
    /// <summary>
    /// Deals a new game from <paramref name="arrangement"/>, a permutation of 0 to <see cref="SolitaireDeck.Size"/> minus 1 over
    /// the canonical deck order (suit Clubs, Diamonds, Hearts, Spades, then Ace to King within a suit). The first card goes to
    /// pile 1, the next two to pile 2, and so on to pile 7, the last card of each pile face up; the remaining 24 form the stock,
    /// first entry on top. Allowed with no game or after a win or a stuck result, not during play (SOL-BR-001, SOL-BR-007).
    /// </summary>
    ComponentResponse<SolitaireState> Start(SolitaireState current, IReadOnlyList<int> arrangement);

    /// <summary>
    /// Draws or moves cards. A draw takes the top stock card to the waste; on an empty stock it turns the waste over (same draw
    /// order, no shuffle) while fewer than <see cref="SolitaireDeck.PassLimit"/> passes are used. A move relocates a face-up
    /// run to a tableau pile or one card to a foundation; the card newly on top of a tableau pile is turned face up.
    /// </summary>
    ComponentResponse<SolitaireState> Apply(SolitaireState state, SolitaireMove move);

    /// <summary>
    /// Every draw and move the player may make now, each one accepted by <see cref="Apply"/>. A move of a face-up run is listed once per
    /// legal run length. Rejected when no game is in play.
    /// </summary>
    ComponentResponse<IReadOnlyList<SolitaireMove>> LegalMoves(SolitaireState state);

    ComponentResponse<SolitaireView> ViewOf(SolitaireState state);

    /// <summary>
    /// Returns the position as text: <c>pass=N;stock=…;waste=…;found=a|b|c|d;tab=t1|…|t7</c>. A card is a rank
    /// (A 2-9 T J Q K) and a suit (C D H S); piles list cards separated by spaces, the stock top first, the waste, foundations
    /// and tableau piles bottom first; a face-down tableau card has a leading asterisk.
    /// </summary>
    ComponentResponse<string> Snapshot(SolitaireState state);

    /// <summary>
    /// Rebuilds a state from <see cref="Snapshot"/> text, rejecting any position that cannot occur in play. The phase is derived:
    /// won with 52 cards on the foundations, stuck when nothing can be drawn, turned over or usefully moved, otherwise in play.
    /// </summary>
    ComponentResponse<SolitaireState> Restore(string snapshot);
}
