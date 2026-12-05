namespace Gamer.Engine;

/// <summary>Whether a move attempt was accepted or rejected.</summary>
public enum MoveOutcome
{
    /// <summary>The mark was placed and the game advanced.</summary>
    Accepted,

    /// <summary>The attempt was rejected; the board, turn and result are unchanged.</summary>
    Rejected,
}

/// <summary>
/// The outcome of one move attempt. A rejected attempt consumes neither a cell
/// nor a turn and leaves the board, the active mark and any result unchanged.
/// </summary>
/// <param name="Outcome">Accepted or rejected.</param>
/// <param name="Reason">The rejection reason, present only when rejected.</param>
public sealed record MoveAttempt(MoveOutcome Outcome, RejectionReason? Reason)
{
    /// <summary>The accepted outcome.</summary>
    public static MoveAttempt Accepted => new(MoveOutcome.Accepted, null);

    /// <summary>Creates a rejected outcome with its reason.</summary>
    public static MoveAttempt Rejected(RejectionReason reason) => new(MoveOutcome.Rejected, reason);

    /// <summary>True when the mark was placed.</summary>
    public bool IsAccepted => Outcome == MoveOutcome.Accepted;

    /// <summary>True when the attempt was rejected.</summary>
    public bool IsRejected => Outcome == MoveOutcome.Rejected;
}
