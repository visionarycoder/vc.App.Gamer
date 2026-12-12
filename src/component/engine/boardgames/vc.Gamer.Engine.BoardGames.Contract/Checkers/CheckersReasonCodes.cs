namespace vc.Gamer.Engine.BoardGames.Contract.Checkers;

/// <summary>Stable codes carried by the errors of a rejected operation.</summary>
public static class CheckersReasonCodes
{
    public const string NoActiveGame = "CHK-NO-ACTIVE-GAME";
    public const string GameInProgress = "CHK-GAME-IN-PROGRESS";
    public const string WrongTurn = "CHK-WRONG-TURN";
    public const string NotYourPiece = "CHK-NOT-YOUR-PIECE";
    public const string OutsideBoard = "CHK-OUTSIDE-BOARD";
    public const string IllegalMove = "CHK-ILLEGAL-MOVE";
    public const string MandatoryCapture = "CHK-MANDATORY-CAPTURE";
    public const string InvalidSnapshot = "CHK-INVALID-SNAPSHOT";
}
