using vc.Gamer.Engine.CardGames.Contract.GinRummy;
using vc.Ifx.Component;
using vc.Ifx.Errors;

namespace vc.Gamer.Engine.CardGames.Service.GinRummy.Internal;

internal static class Rejection
{
    public static ComponentResponse<T> Of<T>(string code, string description, bool recoverable = true) =>
        new(false, default, new ErrorCollection([new Error(code, new(code), description, recoverable ? IsRecoverableError.Yes : IsRecoverableError.No)]));

    public static ComponentResponse<T> NoActiveGame<T>() =>
        Of<T>(GinReasonCodes.NoActiveGame, "No hand is in progress.");

    public static ComponentResponse<T> GameInProgress<T>() =>
        Of<T>(GinReasonCodes.GameInProgress, "A game is in progress and cannot be replaced.");

    public static ComponentResponse<T> NoFinishedHand<T>() =>
        Of<T>(GinReasonCodes.NoFinishedHand, "The next hand can be dealt only after a hand that did not end the game.");

    public static ComponentResponse<T> InvalidArrangement<T>() =>
        Of<T>(GinReasonCodes.InvalidArrangement, $"A deal needs an arrangement of the numbers 0 to {GinRules.DeckSize - 1}, each once.", recoverable: false);

    public static ComponentResponse<T> NotYourTurn<T>(GinPlayer active) =>
        Of<T>(GinReasonCodes.NotYourTurn, $"It is {Cards.PlayerName(active)}'s turn.");

    public static ComponentResponse<T> HandHidden<T>() =>
        Of<T>(GinReasonCodes.HandHidden, "Confirm the hand-over before playing.");

    public static ComponentResponse<T> AlreadyRevealed<T>() =>
        Of<T>(GinReasonCodes.AlreadyRevealed, "The hand-over is already confirmed.");

    public static ComponentResponse<T> WrongStage<T>(GinStage expected) =>
        Of<T>(GinReasonCodes.WrongStage, expected == GinStage.Draw ? "Discard a card first: a turn is one draw and then one discard." : "Draw a card first: a turn is one draw and then one discard.");

    public static ComponentResponse<T> OwnDiscard<T>() =>
        Of<T>(GinReasonCodes.OwnDiscard, "You cannot take the card you just discarded.");

    public static ComponentResponse<T> CardNotInHand<T>() =>
        Of<T>(GinReasonCodes.CardNotInHand, "That card is not in your hand.");

    public static ComponentResponse<T> DeadwoodTooHigh<T>(int points) =>
        Of<T>(GinReasonCodes.DeadwoodTooHigh, $"You cannot knock with {points} deadwood points; knocking needs {GinRules.KnockLimit} or fewer after the discard.");

    public static ComponentResponse<T> NotGin<T>(int points) =>
        Of<T>(GinReasonCodes.NotGin, $"You cannot go gin with {points} deadwood points; every remaining card must be in a meld.");

    public static ComponentResponse<T> InvalidHand<T>() =>
        Of<T>(GinReasonCodes.InvalidHand, "A hand is up to 11 distinct playing cards.");

    public static ComponentResponse<T> InvalidSnapshot<T>() =>
        Of<T>(GinReasonCodes.InvalidSnapshot, "The saved game is not a position that can occur in play.", recoverable: false);
}
