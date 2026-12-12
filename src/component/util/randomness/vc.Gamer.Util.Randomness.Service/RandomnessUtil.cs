using System.Security.Cryptography;
using vc.Gamer.Util.Randomness.Contract;
using vc.Gamer.Util.Randomness.Service.Internal;
using vc.Ifx.Component;

namespace vc.Gamer.Util.Randomness.Service;

/// <summary>The production form: <see cref="CreatePermutation"/> uses the operating system's cryptographic random source.</summary>
public sealed class RandomnessUtil : IRandomnessUtil
{
    public ComponentResponse<IReadOnlyList<int>> CreatePermutation(int count) =>
        Arrangement.Shuffle(count, bound => (ulong)RandomNumberGenerator.GetInt32(0, (int)bound));

    public ComponentResponse<IReadOnlyList<int>> CreateSeededPermutation(int count, ulong seed)
    {
        var stream = new SplitMix64(seed);
        return Arrangement.Shuffle(count, stream.NextBelow);
    }
}
