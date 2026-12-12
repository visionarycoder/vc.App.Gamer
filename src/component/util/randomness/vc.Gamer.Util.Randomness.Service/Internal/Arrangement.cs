using vc.Gamer.Util.Randomness.Contract;
using vc.Ifx.Component;
using vc.Ifx.Errors;

namespace vc.Gamer.Util.Randomness.Service.Internal;

internal static class Arrangement
{
    public static ComponentResponse<IReadOnlyList<int>> Shuffle(int count, Func<ulong, ulong> nextBelow)
    {
        if (count is < 0 or > RandomnessLimits.MaxCount)
        {
            return InvalidCount(count);
        }

        int[] items = [.. Enumerable.Range(0, count)];
        for (int position = count - 1; position > 0; position--)
        {
            int other = (int)nextBelow((ulong)position + 1);
            (items[position], items[other]) = (items[other], items[position]);
        }

        return new ComponentResponse<IReadOnlyList<int>>(true, items);
    }

    public static ComponentResponse<IReadOnlyList<int>> InvalidCount(int count) =>
        Rejection(RandomnessReasonCodes.InvalidCount, nameof(RandomnessReasonCodes.InvalidCount), $"{count} is not a valid count. Use 0 to {RandomnessLimits.MaxCount}.");

    public static ComponentResponse<IReadOnlyList<int>> InvalidOrder() =>
        Rejection(RandomnessReasonCodes.InvalidOrder, nameof(RandomnessReasonCodes.InvalidOrder), "The fixture order is not an arrangement of 0 to count minus 1.");

    private static ComponentResponse<IReadOnlyList<int>> Rejection(string code, string name, string description) =>
        new(false, null, new ErrorCollection([new Error(name, new(code), description, IsRecoverableError.Yes)]));
}
