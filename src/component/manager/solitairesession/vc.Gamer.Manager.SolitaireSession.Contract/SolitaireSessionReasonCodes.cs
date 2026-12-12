namespace vc.Gamer.Manager.SolitaireSession.Contract;

/// <summary>Codes carried by the errors and faults of a failed operation.</summary>
public static class SolitaireSessionReasonCodes
{
    public const string NoActiveGame = "SOL-NO-ACTIVE-GAME";
    public const string GameInProgress = "SOL-GAME-IN-PROGRESS";
    public const string InvalidPile = "SOL-INVALID-PILE";
    public const string EmptySource = "SOL-EMPTY-SOURCE";
    public const string NotEnoughCards = "SOL-NOT-ENOUGH-CARDS";
    public const string FaceDown = "SOL-FACE-DOWN";
    public const string NotARun = "SOL-NOT-A-RUN";
    public const string SingleCardOnly = "SOL-SINGLE-CARD-ONLY";
    public const string TableauMismatch = "SOL-TABLEAU-MISMATCH";
    public const string KingOnly = "SOL-KING-ONLY";
    public const string FoundationMismatch = "SOL-FOUNDATION-MISMATCH";
    public const string NothingToDraw = "SOL-NOTHING-TO-DRAW";
    public const string NoRecycleLeft = "SOL-NO-RECYCLE-LEFT";
    public const string UnknownSession = "SESSION-UNKNOWN";
    public const string SessionChanged = "SESSION-CHANGED";
    public const string StateInvalid = "SESSION-STATE-INVALID";
    public const string ArrangementUnavailable = "SESSION-ARRANGEMENT-UNAVAILABLE";
}
