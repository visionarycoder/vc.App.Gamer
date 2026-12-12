namespace vc.Gamer.Engine.FiveCardStudRefereeing.Contract;

/// <summary>Stable codes carried by the errors of a rejected operation.</summary>
public static class StudReasonCodes
{
    public const string NoActiveGame = "FCS-NO-ACTIVE-GAME";
    public const string HandInProgress = "FCS-HAND-IN-PROGRESS";
    public const string AlreadyShown = "FCS-ALREADY-SHOWN";
    public const string InvalidArrangement = "FCS-INVALID-ARRANGEMENT";
    public const string InvalidHand = "FCS-INVALID-HAND";
    public const string InvalidSnapshot = "FCS-INVALID-SNAPSHOT";
}
