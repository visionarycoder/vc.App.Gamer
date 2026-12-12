namespace vc.Gamer.Util.Randomness.Service.Internal;

/// <summary>The SplitMix64 generator, written out so results never depend on the runtime's own random classes.</summary>
internal sealed class SplitMix64(ulong seed)
{
    private ulong state = seed;

    public ulong Next()
    {
        unchecked
        {
            state += 0x9E3779B97F4A7C15UL;
            ulong z = state;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return z ^ (z >> 31);
        }
    }

    /// <summary>Returns a value from 0 to <paramref name="bound"/> minus 1 without modulo bias.</summary>
    public ulong NextBelow(ulong bound)
    {
        ulong excess = ((ulong.MaxValue % bound) + 1) % bound;
        ulong largest = ulong.MaxValue - excess;
        ulong value;
        do
        {
            value = Next();
        }
        while (value > largest);

        return value % bound;
    }
}
