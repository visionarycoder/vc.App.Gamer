using vc.Ifx.Component;

namespace vc.Gamer.Util.Randomness.Contract;

/// <summary>
/// Arrangements of the integers 0 to count minus 1, each exactly once. The caller maps the integers onto its own items
/// (a deck, a list of seats): shuffling is the whole permutation, and drawing is taking the first entries.
/// A rejection is a failed response whose error carries one of <see cref="RandomnessReasonCodes"/>.
/// </summary>
public interface IRandomnessUtil
{
    /// <summary>Returns an arrangement from the implementation's own source: random in production, a seeded stream or a fixed order in tests.</summary>
    ComponentResponse<IReadOnlyList<int>> CreatePermutation(int count);

    /// <summary>
    /// Returns the arrangement defined by <paramref name="seed"/>. The algorithm is fixed and identical on every platform
    /// and runtime: a SplitMix64 stream from the seed drives a Fisher-Yates shuffle from the last position down to 1, taking
    /// each position by unbiased rejection sampling, over the identity arrangement.
    /// </summary>
    ComponentResponse<IReadOnlyList<int>> CreateSeededPermutation(int count, ulong seed);
}
