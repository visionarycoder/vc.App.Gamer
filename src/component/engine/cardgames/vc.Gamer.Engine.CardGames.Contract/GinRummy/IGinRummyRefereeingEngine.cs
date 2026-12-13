using vc.Ifx.Component;

namespace vc.Gamer.Engine.CardGames.Contract.GinRummy;

/// <summary>
/// Two-player Gin Rummy for one device: ten-card hands, draw then discard, knock at 10 deadwood or fewer, gin, undercut, no
/// layoff and no exposed melds, played to <see cref="GinRules.TargetScore"/> (CEO decisions OQ-08, OQ-17, OQ-18). Every
/// operation is pure and synchronous. A rejection is a failed response whose error carries one of <see cref="GinReasonCodes"/>;
/// the supplied state is never changed. The Engine never shuffles: a deal is made from an arrangement the caller supplies.
/// </summary>
public interface IGinRummyRefereeingEngine
{
    /// <summary>
    /// Starts a game from <paramref name="arrangement"/>, a permutation of 0 to <see cref="GinRules.DeckSize"/> minus 1 over the
    /// canonical deck order (suit Clubs, Diamonds, Hearts, Spades, then Ace to King). Player Two deals. Entries alternate between
    /// the hands, the non-dealer first (even positions to the non-dealer, odd to the dealer) for 20 cards; the next entry turns
    /// up the discard pile and the remaining 31 form the stock, first entry on top (GIN-BR-001). The non-dealer plays first, and
    /// the hand-over is not yet confirmed. Allowed with no game or after a game is over, not during play.
    /// </summary>
    ComponentResponse<GinState> Start(GinState current, IReadOnlyList<int> arrangement);

    /// <summary>Deals the next hand of the same game: the other player deals, scores carry over. Allowed only after a hand that did not end the game.</summary>
    ComponentResponse<GinState> NextHand(GinState current, IReadOnlyList<int> arrangement);

    /// <summary>
    /// Applies a move by the active player. The hand-over must be confirmed first (<see cref="GinMoveKind.Reveal"/>). A turn is
    /// one draw from the stock top or the discard top (never a card the same player discarded) and one discard (GIN-BR-002).
    /// The discard, knock and gin kinds end the turn: the next player is hidden again. A knock needs deadwood of 10 or fewer
    /// after the discard, a gin deadwood 0. A knock with deadwood 0 counts as gin. When the stock is empty after a discard the
    /// hand ends as a draw with no score.
    /// </summary>
    ComponentResponse<GinState> Apply(GinState state, GinMove move);

    /// <summary>
    /// Finds the best meld arrangement of up to 11 distinct cards: fewest deadwood points, Ace 1, cards 2 to 10 their pips,
    /// Jack, Queen and King 10 (GIN-BR-003, GIN-BR-004).
    /// </summary>
    /// <summary>
    /// Every move the active player may make now, each one accepted by <see cref="Apply"/>: the reveal while the hand-over is
    /// unconfirmed, then the draws, then every discard with the knock or gin where it is allowed. Dealing the next hand is not a
    /// move and is not listed. Rejected when no hand is in play.
    /// </summary>
    ComponentResponse<IReadOnlyList<GinMove>> LegalMoves(GinState state);

    ComponentResponse<GinAnalysis> Analyze(IReadOnlyList<GinCard> hand);

    /// <summary>Returns what the players may see in <paramref name="state"/>; hidden hands are never included.</summary>
    ComponentResponse<GinView> ViewOf(GinState state);

    /// <summary>
    /// Returns the position as text. Example: <c>phase=play;dealer=2;active=1;stage=draw;shown=0;score=0|0;h1=…;h2=…;stock=…;disc=…;result=-</c>.
    /// A card is a rank (A 2-9 T J Q K) and a suit (C D H S) separated by spaces; a discard adds <c>.1</c> or <c>.2</c> for the
    /// player who discarded it; the result is <c>kind:knocker:scorer:points</c>, with <c>-</c> for none.
    /// </summary>
    ComponentResponse<string> Snapshot(GinState state);

    /// <summary>Rebuilds a state from <see cref="Snapshot"/> text, rejecting any position that cannot occur in play.</summary>
    ComponentResponse<GinState> Restore(string snapshot);
}
