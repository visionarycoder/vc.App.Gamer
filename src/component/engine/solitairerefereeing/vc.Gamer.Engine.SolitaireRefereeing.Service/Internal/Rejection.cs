using vc.Gamer.Engine.SolitaireRefereeing.Contract;
using vc.Ifx.Component;
using vc.Ifx.Errors;

namespace vc.Gamer.Engine.SolitaireRefereeing.Service.Internal;

internal static class Rejection
{
    public static ComponentResponse<T> Of<T>(string code, string name, string description, bool recoverable = true) =>
        new(false, default, new ErrorCollection([new Error(name, new(code), description, recoverable ? IsRecoverableError.Yes : IsRecoverableError.No)]));

    public static ComponentResponse<T> NoActiveGame<T>() =>
        Of<T>(SolitaireReasonCodes.NoActiveGame, nameof(SolitaireReasonCodes.NoActiveGame), "No game is in progress. Start a new deal first.");

    public static ComponentResponse<T> GameInProgress<T>() =>
        Of<T>(SolitaireReasonCodes.GameInProgress, nameof(SolitaireReasonCodes.GameInProgress), "A game is in progress and cannot be replaced.");

    public static ComponentResponse<T> InvalidArrangement<T>() =>
        Of<T>(SolitaireReasonCodes.InvalidArrangement, nameof(SolitaireReasonCodes.InvalidArrangement), $"A deal needs an arrangement of the numbers 0 to {SolitaireDeck.Size - 1}, each once.", recoverable: false);

    public static ComponentResponse<T> InvalidPile<T>(string description) =>
        Of<T>(SolitaireReasonCodes.InvalidPile, nameof(SolitaireReasonCodes.InvalidPile), description);

    public static ComponentResponse<T> EmptySource<T>() =>
        Of<T>(SolitaireReasonCodes.EmptySource, nameof(SolitaireReasonCodes.EmptySource), "That pile has no cards to move.");

    public static ComponentResponse<T> NotEnoughCards<T>(int count) =>
        Of<T>(SolitaireReasonCodes.NotEnoughCards, nameof(SolitaireReasonCodes.NotEnoughCards), $"The pile has fewer than {count} cards.");

    public static ComponentResponse<T> FaceDown<T>() =>
        Of<T>(SolitaireReasonCodes.FaceDown, nameof(SolitaireReasonCodes.FaceDown), "Face-down cards cannot be moved.");

    public static ComponentResponse<T> NotARun<T>() =>
        Of<T>(SolitaireReasonCodes.NotARun, nameof(SolitaireReasonCodes.NotARun), "Only a run that goes down by one in alternating colors can move together.");

    public static ComponentResponse<T> SingleCardOnly<T>() =>
        Of<T>(SolitaireReasonCodes.SingleCardOnly, nameof(SolitaireReasonCodes.SingleCardOnly), "Only one card at a time can leave the waste or go to or from a foundation.");

    public static ComponentResponse<T> TableauMismatch<T>(SolitaireCard moved, SolitaireCard? top) =>
        Of<T>(SolitaireReasonCodes.TableauMismatch, nameof(SolitaireReasonCodes.TableauMismatch), $"{Cards.Name(moved)} cannot go on {(top is null ? "that pile" : Cards.Name(top))}. A tableau pile builds down by one in alternating colors.");

    public static ComponentResponse<T> KingOnly<T>(SolitaireCard moved) =>
        Of<T>(SolitaireReasonCodes.KingOnly, nameof(SolitaireReasonCodes.KingOnly), $"{Cards.Name(moved)} cannot go on an empty pile. Only a King, or a run starting with a King, can.");

    public static ComponentResponse<T> FoundationMismatch<T>(SolitaireCard moved) =>
        Of<T>(SolitaireReasonCodes.FoundationMismatch, nameof(SolitaireReasonCodes.FoundationMismatch), $"{Cards.Name(moved)} cannot go on that foundation. A foundation starts with an Ace and builds up by one in one suit.");

    public static ComponentResponse<T> NothingToDraw<T>() =>
        Of<T>(SolitaireReasonCodes.NothingToDraw, nameof(SolitaireReasonCodes.NothingToDraw), "The stock and the waste are both empty.");

    public static ComponentResponse<T> NoRecycleLeft<T>() =>
        Of<T>(SolitaireReasonCodes.NoRecycleLeft, nameof(SolitaireReasonCodes.NoRecycleLeft), $"The stock is empty and all {SolitaireDeck.PassLimit} passes are used. The waste cannot turn over again.");

    public static ComponentResponse<T> InvalidSnapshot<T>() =>
        Of<T>(SolitaireReasonCodes.InvalidSnapshot, nameof(SolitaireReasonCodes.InvalidSnapshot), "The stored game is not a position that can occur in play.", recoverable: false);
}
