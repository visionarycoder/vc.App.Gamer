using vc.Gamer.Engine.BoardGames.Contract.TicTacToe;
using vc.Ifx.Component;
using vc.Ifx.Errors;

namespace vc.Gamer.Engine.BoardGames.Service.TicTacToe.Internal;

internal static class Rejection
{
    public static ComponentResponse<T> Of<T>(string code, string name, string description, bool recoverable = true) =>
        new(false, default, new ErrorCollection([new Error(name, new(code), description, recoverable ? IsRecoverableError.Yes : IsRecoverableError.No)]));

    public static ComponentResponse<T> NoActiveGame<T>() =>
        Of<T>(TicTacToeReasonCodes.NoActiveGame, nameof(TicTacToeReasonCodes.NoActiveGame), "No game is in progress. Start a game first.");

    public static ComponentResponse<T> GameInProgress<T>() =>
        Of<T>(TicTacToeReasonCodes.GameInProgress, nameof(TicTacToeReasonCodes.GameInProgress), "A game is in progress and cannot be replaced.");

    public static ComponentResponse<T> WrongTurn<T>(TicTacToeMark attempted, TicTacToeMark active) =>
        Of<T>(TicTacToeReasonCodes.WrongTurn, nameof(TicTacToeReasonCodes.WrongTurn), $"It is not {attempted}'s turn; {active} is to move.");

    public static ComponentResponse<T> OutsideBoard<T>(TicTacToeCell cell) =>
        Of<T>(TicTacToeReasonCodes.OutsideBoard, nameof(TicTacToeReasonCodes.OutsideBoard), $"{cell} is outside the board. Columns are A to C and rows are 1 to 3.");

    public static ComponentResponse<T> CellOccupied<T>(TicTacToeCell cell) =>
        Of<T>(TicTacToeReasonCodes.CellOccupied, nameof(TicTacToeReasonCodes.CellOccupied), $"{cell} is already occupied.");

    public static ComponentResponse<T> InvalidSnapshot<T>() =>
        Of<T>(TicTacToeReasonCodes.InvalidSnapshot, nameof(TicTacToeReasonCodes.InvalidSnapshot), "The stored game is not a position that can occur in play.", recoverable: false);
}
