using vc.Gamer.Util.Randomness.Contract;
using vc.Gamer.Util.Randomness.Service;
using vc.Ifx.Component;

namespace vc.Gamer.Util.Randomness.Tests;

public sealed class RandomnessUtilTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(7)]
    [InlineData(52)]
    public void EveryFormYieldsEachIntegerExactlyOnce(int count)
    {
        IRandomnessUtil[] forms = [new RandomnessUtil(), new SeededRandomnessUtil(5), new FixtureRandomnessUtil([.. Enumerable.Range(0, count).Reverse()])];

        foreach (IRandomnessUtil form in forms)
        {
            Assert.Equal(Enumerable.Range(0, count), Ok(form.CreatePermutation(count)).Order());
        }

        Assert.Equal(Enumerable.Range(0, count), Ok(new RandomnessUtil().CreateSeededPermutation(count, 9)).Order());
    }

    [Fact]
    public void SeededArrangementIsTheSameEveryTimeAndMatchesTheGoldenValue()
    {
        int[] golden = [0, 9, 5, 8, 6, 4, 7, 2, 1, 3];

        Assert.Equal(golden, Ok(new RandomnessUtil().CreateSeededPermutation(10, 42)));
        Assert.Equal(golden, Ok(new SeededRandomnessUtil(0).CreateSeededPermutation(10, 42)));
        Assert.Equal(Ok(new RandomnessUtil().CreateSeededPermutation(52, 7)), Ok(new RandomnessUtil().CreateSeededPermutation(52, 7)));
        Assert.NotEqual(Ok(new RandomnessUtil().CreateSeededPermutation(52, 7)), Ok(new RandomnessUtil().CreateSeededPermutation(52, 8)));
    }

    [Fact]
    public void SeededFormContinuesOneStreamAndReplaysFromTheSameSeed()
    {
        var first = new SeededRandomnessUtil(11);
        var second = new SeededRandomnessUtil(11);

        IReadOnlyList<int> a = Ok(first.CreatePermutation(52));
        IReadOnlyList<int> b = Ok(first.CreatePermutation(52));

        Assert.NotEqual(a, b);
        Assert.Equal(a, Ok(second.CreatePermutation(52)));
        Assert.Equal(b, Ok(second.CreatePermutation(52)));
    }

    [Fact]
    public void RandomFormGivesDifferentArrangements()
    {
        var util = new RandomnessUtil();

        Assert.NotEqual(Ok(util.CreatePermutation(52)), Ok(util.CreatePermutation(52)));
    }

    [Fact]
    public void FixtureFormReturnsTheSuppliedOrderAndRejectsAMismatch()
    {
        var fixture = new FixtureRandomnessUtil([2, 0, 1]);

        Assert.Equal([2, 0, 1], Ok(fixture.CreatePermutation(3)));
        Assert.Equal([2, 0, 1], Ok(fixture.CreateSeededPermutation(3, 99)));
        AssertRejected(fixture.CreatePermutation(4), RandomnessReasonCodes.InvalidCount);
        AssertRejected(new FixtureRandomnessUtil([0, 0, 1]).CreatePermutation(3), RandomnessReasonCodes.InvalidOrder);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(RandomnessLimits.MaxCount + 1)]
    public void CountOutsideTheLimitsIsRejected(int count)
    {
        AssertRejected(new RandomnessUtil().CreatePermutation(count), RandomnessReasonCodes.InvalidCount);
        AssertRejected(new RandomnessUtil().CreateSeededPermutation(count, 1), RandomnessReasonCodes.InvalidCount);
        AssertRejected(new SeededRandomnessUtil(1).CreatePermutation(count), RandomnessReasonCodes.InvalidCount);
    }

    [Fact]
    public void FirstPositionIsRoughlyUniformAcrossSeeds()
    {
        int[] counts = new int[4];
        for (ulong seed = 0; seed < 2000; seed++)
        {
            counts[Ok(new RandomnessUtil().CreateSeededPermutation(4, seed))[0]]++;
        }

        Assert.All(counts, count => Assert.InRange(count, 400, 600));
    }

    private static IReadOnlyList<int> Ok(ComponentResponse<IReadOnlyList<int>> response)
    {
        Assert.True(response.Success);
        return response.Value!;
    }

    private static void AssertRejected(ComponentResponse<IReadOnlyList<int>> response, string code)
    {
        Assert.False(response.Success);
        Assert.Equal(code, Assert.Single(response.ErrorsCollection).Code.Value);
    }
}
