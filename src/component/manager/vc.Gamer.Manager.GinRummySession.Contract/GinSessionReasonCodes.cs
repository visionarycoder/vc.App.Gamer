namespace vc.Gamer.Manager.GinRummySession.Contract;

/// <summary>Codes carried by the errors and faults of a failed operation.</summary>
public static class GinSessionReasonCodes
{
    public const string NoActiveGame = "GIN-NO-ACTIVE-GAME";
    public const string GameInProgress = "GIN-GAME-IN-PROGRESS";
    public const string NoFinishedHand = "GIN-NO-FINISHED-HAND";
    public const string NotYourTurn = "GIN-NOT-YOUR-TURN";
    public const string HandHidden = "GIN-HAND-HIDDEN";
    public const string AlreadyRevealed = "GIN-ALREADY-REVEALED";
    public const string WrongStage = "GIN-WRONG-STAGE";
    public const string OwnDiscard = "GIN-OWN-DISCARD";
    public const string CardNotInHand = "GIN-CARD-NOT-IN-HAND";
    public const string DeadwoodTooHigh = "GIN-DEADWOOD-TOO-HIGH";
    public const string NotGin = "GIN-NOT-GIN";
    public const string UnknownSession = "SESSION-UNKNOWN";
    public const string SessionChanged = "SESSION-CHANGED";
    public const string StateInvalid = "SESSION-STATE-INVALID";
    public const string ArrangementUnavailable = "SESSION-ARRANGEMENT-UNAVAILABLE";
}
