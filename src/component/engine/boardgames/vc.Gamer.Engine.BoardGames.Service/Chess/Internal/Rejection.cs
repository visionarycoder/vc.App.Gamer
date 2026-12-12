using vc.Gamer.Engine.BoardGames.Contract.Chess;
using vc.Ifx.Component;
using vc.Ifx.Errors;

namespace vc.Gamer.Engine.BoardGames.Service.Chess.Internal;

internal static class Rejection
{
    public static ComponentResponse<T> Of<T>(string code, string name, string description, bool recoverable = true) =>
        new(false, default, new ErrorCollection([new Error(name, new(code), description, recoverable ? IsRecoverableError.Yes : IsRecoverableError.No)]));

    public static ComponentResponse<T> NoActiveGame<T>() =>
        Of<T>(ChessReasonCodes.NoActiveGame, nameof(ChessReasonCodes.NoActiveGame), "No game is in progress. Start a game first.");

    public static ComponentResponse<T> GameInProgress<T>() =>
        Of<T>(ChessReasonCodes.GameInProgress, nameof(ChessReasonCodes.GameInProgress), "A game is in progress and cannot be replaced.");

    public static ComponentResponse<T> WrongSide<T>(ChessSide attempted, ChessSide active) =>
        Of<T>(ChessReasonCodes.WrongSide, nameof(ChessReasonCodes.WrongSide), $"It is not {attempted}'s turn; {active} is to move.");

    public static ComponentResponse<T> OutsideBoard<T>(ChessSquare square) =>
        Of<T>(ChessReasonCodes.OutsideBoard, nameof(ChessReasonCodes.OutsideBoard), $"{square} is outside the board. Files are A to H and ranks are 1 to 8.");

    public static ComponentResponse<T> NotYourPiece<T>(ChessSquare square, ChessSide side) =>
        Of<T>(ChessReasonCodes.NotYourPiece, nameof(ChessReasonCodes.NotYourPiece), $"There is no {side.ToString().ToLowerInvariant()} piece on {square}.");

    public static ComponentResponse<T> IllegalMove<T>(ChessSquare from, ChessSquare to) =>
        Of<T>(ChessReasonCodes.IllegalMove, nameof(ChessReasonCodes.IllegalMove), $"The piece on {from} cannot move to {to}.");

    public static ComponentResponse<T> LeavesKingInCheck<T>() =>
        Of<T>(ChessReasonCodes.LeavesKingInCheck, nameof(ChessReasonCodes.LeavesKingInCheck), "That move would leave your king in check.");

    public static ComponentResponse<T> Castle<T>(string code, string name, string description) => Of<T>(code, name, description);

    public static ComponentResponse<T> InvalidSnapshot<T>() =>
        Of<T>(ChessReasonCodes.InvalidSnapshot, nameof(ChessReasonCodes.InvalidSnapshot), "The stored game is not a position that can occur in play.", recoverable: false);
}
