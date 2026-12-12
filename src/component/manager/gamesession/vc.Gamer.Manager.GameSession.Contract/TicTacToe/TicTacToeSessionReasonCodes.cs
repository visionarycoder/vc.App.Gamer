namespace vc.Gamer.Manager.GameSession.Contract;

/// <summary>Codes carried by the errors and faults of a failed operation.</summary>
public static class TicTacToeSessionReasonCodes
{
    public const string NoActiveGame = "TTT-NO-ACTIVE-GAME";
    public const string GameInProgress = "TTT-GAME-IN-PROGRESS";
    public const string WrongTurn = "TTT-WRONG-TURN";
    public const string OutsideBoard = "TTT-OUTSIDE-BOARD";
    public const string CellOccupied = "TTT-CELL-OCCUPIED";
    public const string UnknownSession = "SESSION-UNKNOWN";
    public const string SessionChanged = "SESSION-CHANGED";
    public const string StateInvalid = "SESSION-STATE-INVALID";
}
