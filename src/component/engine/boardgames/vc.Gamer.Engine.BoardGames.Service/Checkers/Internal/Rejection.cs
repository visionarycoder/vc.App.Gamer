using vc.Gamer.Engine.BoardGames.Contract.Checkers;
using vc.Ifx.Component;
using vc.Ifx.Errors;

namespace vc.Gamer.Engine.BoardGames.Service.Checkers.Internal;

internal static class Rejection
{
    public static ComponentResponse<T> Of<T>(string code, string name, string description, bool recoverable = true) =>
        new(false, default, new ErrorCollection([new Error(name, new(code), description, recoverable ? IsRecoverableError.Yes : IsRecoverableError.No)]));

    public static ComponentResponse<T> NoActiveGame<T>() =>
        Of<T>(CheckersReasonCodes.NoActiveGame, nameof(CheckersReasonCodes.NoActiveGame), "No game is in progress. Start a game first.");

    public static ComponentResponse<T> GameInProgress<T>() =>
        Of<T>(CheckersReasonCodes.GameInProgress, nameof(CheckersReasonCodes.GameInProgress), "A game is in progress and cannot be replaced.");

    public static ComponentResponse<T> WrongTurn<T>(CheckersSide attempted, CheckersSide active) =>
        Of<T>(CheckersReasonCodes.WrongTurn, nameof(CheckersReasonCodes.WrongTurn), $"It is not {attempted}'s turn; {active} is to move.");

    public static ComponentResponse<T> NotYourPiece<T>(CheckersSide side, CheckersSquare square) =>
        Of<T>(CheckersReasonCodes.NotYourPiece, nameof(CheckersReasonCodes.NotYourPiece), $"{square} does not hold a {side} piece.");

    public static ComponentResponse<T> OutsideBoard<T>(CheckersSquare square) =>
        Of<T>(CheckersReasonCodes.OutsideBoard, nameof(CheckersReasonCodes.OutsideBoard), $"{square} is outside the board. Columns are A to H and rows are 1 to 8.");

    public static ComponentResponse<T> IllegalMove<T>(CheckersSquare from, CheckersSquare to) =>
        Of<T>(CheckersReasonCodes.IllegalMove, nameof(CheckersReasonCodes.IllegalMove), $"{from} cannot move to {to}.");

    public static ComponentResponse<T> MandatoryCapture<T>(string detail) =>
        Of<T>(CheckersReasonCodes.MandatoryCapture, nameof(CheckersReasonCodes.MandatoryCapture), detail);

    public static ComponentResponse<T> InvalidSnapshot<T>() =>
        Of<T>(CheckersReasonCodes.InvalidSnapshot, nameof(CheckersReasonCodes.InvalidSnapshot), "The stored game is not a position that can occur in play.", recoverable: false);
}
