namespace vc.Gamer.Manager.CheckersSession.Contract;

/// <summary>Codes carried by the errors and faults of a failed operation.</summary>
public static class CheckersSessionReasonCodes
{
    public const string NoActiveGame = "CHK-NO-ACTIVE-GAME";
    public const string GameInProgress = "CHK-GAME-IN-PROGRESS";
    public const string WrongTurn = "CHK-WRONG-TURN";
    public const string NotYourPiece = "CHK-NOT-YOUR-PIECE";
    public const string OutsideBoard = "CHK-OUTSIDE-BOARD";
    public const string IllegalMove = "CHK-ILLEGAL-MOVE";
    public const string MandatoryCapture = "CHK-MANDATORY-CAPTURE";
    public const string UnknownSession = "SESSION-UNKNOWN";
    public const string SessionChanged = "SESSION-CHANGED";
    public const string StateInvalid = "SESSION-STATE-INVALID";
}
