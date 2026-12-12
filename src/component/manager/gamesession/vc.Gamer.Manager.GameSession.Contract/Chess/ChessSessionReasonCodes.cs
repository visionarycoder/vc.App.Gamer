namespace vc.Gamer.Manager.GameSession.Contract;

/// <summary>Codes carried by the errors and faults of a failed operation.</summary>
public static class ChessSessionReasonCodes
{
    public const string NoActiveGame = "CHS-NO-ACTIVE-GAME";
    public const string GameInProgress = "CHS-GAME-IN-PROGRESS";
    public const string WrongSide = "CHS-WRONG-SIDE";
    public const string OutsideBoard = "CHS-OUTSIDE-BOARD";
    public const string NotYourPiece = "CHS-NOT-YOUR-PIECE";
    public const string IllegalMove = "CHS-ILLEGAL-MOVE";
    public const string LeavesKingInCheck = "CHS-LEAVES-KING-IN-CHECK";
    public const string CastleNotAllowed = "CHS-CASTLE-NOT-ALLOWED";
    public const string CastleBlocked = "CHS-CASTLE-BLOCKED";
    public const string CastleFromCheck = "CHS-CASTLE-FROM-CHECK";
    public const string CastleThroughCheck = "CHS-CASTLE-THROUGH-CHECK";
    public const string UnknownSession = "SESSION-UNKNOWN";
    public const string SessionChanged = "SESSION-CHANGED";
    public const string StateInvalid = "SESSION-STATE-INVALID";
}
