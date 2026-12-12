using vc.Gamer.Util.Randomness.Contract;
using vc.Gamer.Util.Randomness.Service.Internal;
using vc.Ifx.Component;

namespace vc.Gamer.Util.Randomness.Service;

/// <summary>
/// The test form: <see cref="CreatePermutation"/> continues one seeded stream, so the same seed and the same sequence of
/// calls always give the same arrangements.
/// </summary>
public sealed class SeededRandomnessUtil(ulong seed) : IRandomnessUtil
{
    private readonly object gate = new();
    private readonly SplitMix64 stream = new(seed);

    public ComponentResponse<IReadOnlyList<int>> CreatePermutation(int count)
    {
        lock (gate)
        {
            return Arrangement.Shuffle(count, stream.NextBelow);
        }
    }

    public ComponentResponse<IReadOnlyList<int>> CreateSeededPermutation(int count, ulong seed)
    {
        var own = new SplitMix64(seed);
        return Arrangement.Shuffle(count, own.NextBelow);
    }
}
