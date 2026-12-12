namespace vc.Gamer.Engine.CardGames.Contract.Solitaire;

/// <summary>Stable codes carried by the errors of a rejected operation.</summary>
public static class SolitaireReasonCodes
{
    public const string NoActiveGame = "SOL-NO-ACTIVE-GAME";
    public const string GameInProgress = "SOL-GAME-IN-PROGRESS";
    public const string InvalidArrangement = "SOL-INVALID-ARRANGEMENT";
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
    public const string InvalidSnapshot = "SOL-INVALID-SNAPSHOT";
}
