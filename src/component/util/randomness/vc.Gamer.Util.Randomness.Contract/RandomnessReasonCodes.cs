namespace vc.Gamer.Util.Randomness.Contract;

/// <summary>Stable codes carried by the errors of a rejected operation.</summary>
public static class RandomnessReasonCodes
{
    /// <summary>The count is negative, above <see cref="RandomnessLimits.MaxCount"/>, or not the size of a fixture order.</summary>
    public const string InvalidCount = "RND-INVALID-COUNT";

    /// <summary>A fixture order is not a permutation of 0 to count minus 1.</summary>
    public const string InvalidOrder = "RND-INVALID-ORDER";
}
