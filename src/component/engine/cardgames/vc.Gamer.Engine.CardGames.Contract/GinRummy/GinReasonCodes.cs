namespace vc.Gamer.Engine.CardGames.Contract.GinRummy;

/// <summary>Stable codes carried by the errors of a rejected operation.</summary>
public static class GinReasonCodes
{
    public const string NoActiveGame = "GIN-NO-ACTIVE-GAME";
    public const string GameInProgress = "GIN-GAME-IN-PROGRESS";
    public const string NoFinishedHand = "GIN-NO-FINISHED-HAND";
    public const string InvalidArrangement = "GIN-INVALID-ARRANGEMENT";
    public const string NotYourTurn = "GIN-NOT-YOUR-TURN";
    public const string HandHidden = "GIN-HAND-HIDDEN";
    public const string AlreadyRevealed = "GIN-ALREADY-REVEALED";
    public const string WrongStage = "GIN-WRONG-STAGE";
    public const string OwnDiscard = "GIN-OWN-DISCARD";
    public const string CardNotInHand = "GIN-CARD-NOT-IN-HAND";
    public const string DeadwoodTooHigh = "GIN-DEADWOOD-TOO-HIGH";
    public const string NotGin = "GIN-NOT-GIN";
    public const string InvalidHand = "GIN-INVALID-HAND";
    public const string InvalidSnapshot = "GIN-INVALID-SNAPSHOT";
}
