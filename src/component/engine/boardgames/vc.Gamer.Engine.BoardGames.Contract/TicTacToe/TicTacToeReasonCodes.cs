namespace vc.Gamer.Engine.BoardGames.Contract.TicTacToe;

/// <summary>Stable codes carried by the errors of a rejected operation.</summary>
public static class TicTacToeReasonCodes
{
    public const string NoActiveGame = "TTT-NO-ACTIVE-GAME";
    public const string GameInProgress = "TTT-GAME-IN-PROGRESS";
    public const string WrongTurn = "TTT-WRONG-TURN";
    public const string OutsideBoard = "TTT-OUTSIDE-BOARD";
    public const string CellOccupied = "TTT-CELL-OCCUPIED";
    public const string InvalidSnapshot = "TTT-INVALID-SNAPSHOT";
}
