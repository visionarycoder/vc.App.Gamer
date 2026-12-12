namespace vc.Gamer.Engine.BoardGames.Contract.Chess;

/// <summary>Stable codes carried by the errors of a rejected operation (CHS-BR-008).</summary>
public static class ChessReasonCodes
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
    public const string InvalidSnapshot = "CHS-INVALID-SNAPSHOT";
}
