using vc.Gamer.Util.Randomness.Contract;
using vc.Gamer.Util.Randomness.Service.Internal;
using vc.Ifx.Component;

namespace vc.Gamer.Util.Randomness.Service;

/// <summary>The fixture form: every request returns the order supplied at construction, so a test controls the arrangement exactly.</summary>
public sealed class FixtureRandomnessUtil : IRandomnessUtil
{
    private readonly int[] order;

    public FixtureRandomnessUtil(IReadOnlyList<int> order)
    {
        ArgumentNullException.ThrowIfNull(order);
        this.order = [.. order];
    }

    public ComponentResponse<IReadOnlyList<int>> CreatePermutation(int count)
    {
        if (count != order.Length)
        {
            return Arrangement.InvalidCount(count);
        }

        return order.Order().SequenceEqual(Enumerable.Range(0, count))
            ? new ComponentResponse<IReadOnlyList<int>>(true, [.. order])
            : Arrangement.InvalidOrder();
    }

    public ComponentResponse<IReadOnlyList<int>> CreateSeededPermutation(int count, ulong seed) => CreatePermutation(count);
}
