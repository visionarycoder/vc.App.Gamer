namespace vc.Gamer.Manager.GameSession.Contract;

/// <summary>Reason codes common to every game session.</summary>
public static class GameSessionReasonCodes
{
    public const string UnknownSession = "SESSION-UNKNOWN";
    public const string SessionChanged = "SESSION-CHANGED";
    public const string StateInvalid = "SESSION-STATE-INVALID";
    public const string ArrangementUnavailable = "SESSION-ARRANGEMENT-UNAVAILABLE";
    public const string UnknownGame = "SESSION-UNKNOWN-GAME";
    public const string GameNotAvailable = "SESSION-GAME-NOT-AVAILABLE";
    public const string ActionNotSupported = "SESSION-ACTION-NOT-SUPPORTED";
    public const string EngineUnavailable = "SESSION-ENGINE-UNAVAILABLE";
    public const string ViewMismatch = "SESSION-VIEW-MISMATCH";
}
