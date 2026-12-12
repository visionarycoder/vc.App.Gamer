namespace vc.Gamer.Manager.FiveCardStudSession.Contract;

/// <summary>Codes carried by the errors and faults of a failed operation.</summary>
public static class StudSessionReasonCodes
{
    public const string NoActiveGame = "FCS-NO-ACTIVE-GAME";
    public const string HandInProgress = "FCS-HAND-IN-PROGRESS";
    public const string AlreadyShown = "FCS-ALREADY-SHOWN";
    public const string UnknownSession = "SESSION-UNKNOWN";
    public const string SessionChanged = "SESSION-CHANGED";
    public const string StateInvalid = "SESSION-STATE-INVALID";
    public const string ArrangementUnavailable = "SESSION-ARRANGEMENT-UNAVAILABLE";
}
