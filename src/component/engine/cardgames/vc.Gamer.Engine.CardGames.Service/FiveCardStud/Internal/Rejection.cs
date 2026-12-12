using vc.Gamer.Engine.CardGames.Contract.FiveCardStud;
using vc.Ifx.Component;
using vc.Ifx.Errors;

namespace vc.Gamer.Engine.CardGames.Service.FiveCardStud.Internal;

internal static class Rejection
{
    public static ComponentResponse<T> Of<T>(string code, string name, string description, bool recoverable = true) =>
        new(false, default, new ErrorCollection([new Error(name, new(code), description, recoverable ? IsRecoverableError.Yes : IsRecoverableError.No)]));

    public static ComponentResponse<T> NoActiveGame<T>() =>
        Of<T>(StudReasonCodes.NoActiveGame, nameof(StudReasonCodes.NoActiveGame), "No hand is dealt. Start a new deal first.");

    public static ComponentResponse<T> HandInProgress<T>() =>
        Of<T>(StudReasonCodes.HandInProgress, nameof(StudReasonCodes.HandInProgress), "A dealt hand is waiting for its showdown and cannot be replaced.");

    public static ComponentResponse<T> AlreadyShown<T>() =>
        Of<T>(StudReasonCodes.AlreadyShown, nameof(StudReasonCodes.AlreadyShown), "The showdown has already happened. Start a new deal.");

    public static ComponentResponse<T> InvalidArrangement<T>() =>
        Of<T>(StudReasonCodes.InvalidArrangement, nameof(StudReasonCodes.InvalidArrangement), $"A deal needs an arrangement of the numbers 0 to {StudDeck.Size - 1}, each once.", recoverable: false);

    public static ComponentResponse<T> InvalidHand<T>() =>
        Of<T>(StudReasonCodes.InvalidHand, nameof(StudReasonCodes.InvalidHand), $"A hand is exactly {StudDeck.HandSize} different cards from one deck.");

    public static ComponentResponse<T> InvalidSnapshot<T>() =>
        Of<T>(StudReasonCodes.InvalidSnapshot, nameof(StudReasonCodes.InvalidSnapshot), "The stored hand is not a position that can occur in play.", recoverable: false);
}
