using vc.Gamer.Engine.CardGames.Contract.FiveCardStud;
using vc.Gamer.Engine.CardGames.Service.FiveCardStud;
using vc.Ifx.Component;

namespace vc.Gamer.Engine.CardGames.Tests.FiveCardStud;

public sealed class FiveCardStudRefereeingEngineTests
{
    private readonly FiveCardStudRefereeingEngine engine = new();

    private static StudCard[] Hand(string text) => [.. text.Split(' ').Select(token => new StudCard("A23456789TJQK".IndexOf(token[0], StringComparison.Ordinal) + 1, (StudSuit)"CDHS".IndexOf(token[1], StringComparison.Ordinal)))];

    private static T Ok<T>(ComponentResponse<T> response)
    {
        Assert.True(response.Success, string.Join(',', response.ErrorsCollection.Select(e => e.Code.Value)));
        return response.Value!;
    }

    private static string Code<T>(ComponentResponse<T> response)
    {
        Assert.False(response.Success);
        return response.ErrorsCollection.Single().Code.Value;
    }

    private static int[] Identity() => [.. Enumerable.Range(0, StudDeck.Size)];

    // FCS-AC-01
    [Fact]
    public void DealGivesEachPlayerFiveFaceUpCardsFromOneDeckAlternatingFromPlayerOne()
    {
        StudState state = Ok(engine.Deal(StudState.NoGame, Identity()));

        Assert.Equal(StudPhase.Dealt, state.Phase);
        Assert.Equal(["AC", "3C", "5C", "7C", "9C"], state.PlayerOne.Select(Token));
        Assert.Equal(["2C", "4C", "6C", "8C", "TC"], state.PlayerTwo.Select(Token));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void NoCardIsDealtTwiceForAnyShuffle(int seed)
    {
        int[] arrangement = Identity();
        new Random(seed).Shuffle(arrangement);
        Assert.False(arrangement.SequenceEqual(Identity()));

        StudState state = Ok(engine.Deal(StudState.NoGame, arrangement));

        Assert.Equal(StudDeck.HandSize, state.PlayerOne.Count);
        Assert.Equal(StudDeck.HandSize, state.PlayerTwo.Count);
        Assert.Equal(2 * StudDeck.HandSize, state.PlayerOne.Concat(state.PlayerTwo).Distinct().Count());
    }

    [Fact]
    public void DealRejectsAnArrangementThatIsNotAPermutation()
    {
        Assert.Equal(StudReasonCodes.InvalidArrangement, Code(engine.Deal(StudState.NoGame, [.. Enumerable.Range(0, 51)])));
        Assert.Equal(StudReasonCodes.InvalidArrangement, Code(engine.Deal(StudState.NoGame, [.. Enumerable.Repeat(0, 52)])));
    }

    [Fact]
    public void DealIsRejectedWhileADealtHandAwaitsItsShowdownButAllowedAfterIt()
    {
        StudState dealt = Ok(engine.Deal(StudState.NoGame, Identity()));

        Assert.Equal(StudReasonCodes.HandInProgress, Code(engine.Deal(dealt, Identity())));
        StudState shown = Ok(engine.Showdown(dealt));
        Assert.Equal(StudPhase.Dealt, dealt.Phase);

        StudState again = Ok(engine.Deal(shown, [.. Identity().Reverse()]));
        Assert.Equal(StudPhase.Dealt, again.Phase);
        Assert.Equal("KS", Token(again.PlayerOne[0]));
    }

    // FCS-AC-02
    [Theory]
    [InlineData("9H 8H 7H 6H 5H", StudHandCategory.StraightFlush, "9")]
    [InlineData("TS JS QS KS AS", StudHandCategory.StraightFlush, "14")]
    [InlineData("AH 2H 3H 4H 5H", StudHandCategory.StraightFlush, "5")]
    [InlineData("9S 9H 9D 9C 2S", StudHandCategory.FourOfAKind, "9 2")]
    [InlineData("KS KH KD 4C 4S", StudHandCategory.FullHouse, "13 4")]
    [InlineData("AH JH 8H 4H 2H", StudHandCategory.Flush, "14 11 8 4 2")]
    [InlineData("AS 2D 3H 4C 5S", StudHandCategory.Straight, "5")]
    [InlineData("TS JD QH KC AS", StudHandCategory.Straight, "14")]
    [InlineData("5S 6D 7H 8C 9S", StudHandCategory.Straight, "9")]
    [InlineData("7S 7H 7D KC 2S", StudHandCategory.ThreeOfAKind, "7 13 2")]
    [InlineData("KS KH 4D 4C 9S", StudHandCategory.TwoPair, "13 4 9")]
    [InlineData("8S 8H AD 5C 3S", StudHandCategory.OnePair, "8 14 5 3")]
    [InlineData("AS JD 8H 4C 2S", StudHandCategory.HighCard, "14 11 8 4 2")]
    [InlineData("QS KD AH 2C 3S", StudHandCategory.HighCard, "14 13 12 3 2")]
    public void EveryFixtureHandIsRankedCorrectly(string hand, StudHandCategory category, string ranks)
    {
        StudHandValue value = Ok(engine.Evaluate(Hand(hand)));

        Assert.Equal(category, value.Category);
        Assert.Equal(ranks, string.Join(' ', value.Ranks));
    }

    [Fact]
    public void WheelIsFiveHighAndBroadwayIsAceHigh()
    {
        Assert.Equal("Straight, Five high", Ok(engine.Evaluate(Hand("AS 2D 3H 4C 5S"))).Description);
        Assert.Equal("Straight, Ace high", Ok(engine.Evaluate(Hand("TS JD QH KC AS"))).Description);
        Assert.Equal("Full house, Kings over Fours", Ok(engine.Evaluate(Hand("KS KH KD 4C 4S"))).Description);
        Assert.Equal("Four of a kind, Sixes", Ok(engine.Evaluate(Hand("6S 6H 6D 6C 4S"))).Description);
    }

    [Fact]
    public void EvaluateRejectsAnythingButFiveDistinctCards()
    {
        Assert.Equal(StudReasonCodes.InvalidHand, Code(engine.Evaluate(Hand("AS 2D 3H 4C"))));
        Assert.Equal(StudReasonCodes.InvalidHand, Code(engine.Evaluate(Hand("AS AS 3H 4C 5S"))));
        Assert.Equal(StudReasonCodes.InvalidHand, Code(engine.Evaluate([new StudCard(0, StudSuit.Clubs), .. Hand("2D 3H 4C 5S")])));
    }

    // FCS-AC-03
    [Theory]
    [InlineData("KS KH 4D 4C 9S", "AS AH 2D 5C 7S", StudOutcomeKind.PlayerOneWins, StudOutcomeReasons.HigherCategory)]
    [InlineData("AS AH 2D 5C 7S", "KS KH 4D 4C 9S", StudOutcomeKind.PlayerTwoWins, StudOutcomeReasons.HigherCategory)]
    [InlineData("AH JH 8H 4H 2H", "5S 6D 7H 8C 9S", StudOutcomeKind.PlayerOneWins, StudOutcomeReasons.HigherCategory)]
    [InlineData("TS JD QH KC AS", "AH JH 8H 4H 2H", StudOutcomeKind.PlayerTwoWins, StudOutcomeReasons.HigherCategory)]
    [InlineData("8S 8H AD 5C 3S", "8D 8C KD 5S 3H", StudOutcomeKind.PlayerOneWins, StudOutcomeReasons.HigherKickers)]
    [InlineData("8S 8H KD 5C 3S", "8D 8C KS 5S 4H", StudOutcomeKind.PlayerTwoWins, StudOutcomeReasons.HigherKickers)]
    [InlineData("9S 9H 4D 4C 2S", "9D 9C 4S 4H 3C", StudOutcomeKind.PlayerTwoWins, StudOutcomeReasons.HigherKickers)]
    [InlineData("AS 2D 3H 4C 5S", "2S 3D 4H 5C 6S", StudOutcomeKind.PlayerTwoWins, StudOutcomeReasons.HigherKickers)]
    [InlineData("KS KH KD 2C 2S", "QS QH QD AC AS", StudOutcomeKind.PlayerOneWins, StudOutcomeReasons.HigherKickers)]
    public void TheStrongerHandWinsAndKickersDecideEqualCategories(string one, string two, StudOutcomeKind kind, string reason)
    {
        StudShowdownResult result = Ok(engine.Compare(Hand(one), Hand(two)));

        Assert.Equal(new StudOutcome(kind, reason), result.Outcome);
    }

    // FCS-AC-04
    [Fact]
    public void IdenticalRanksTieWithSplitPotAndSuitsDoNotBreakIt()
    {
        StudShowdownResult result = Ok(engine.Compare(Hand("AS KH 9D 5C 2S"), Hand("AC KD 9H 5S 2D")));

        Assert.Equal(new StudOutcome(StudOutcomeKind.Tie, StudOutcomeReasons.EqualHands), result.Outcome);
        Assert.Equal(StudOutcomeKind.Tie, Ok(engine.Compare(Hand("AS KH 9D 5C 2S"), Hand("AS KH 9D 5C 2S"))).Outcome.Kind);
    }

    [Fact]
    public void ShowdownAnnouncesTheTieAndTheSplitPot()
    {
        StudState state = Ok(engine.Restore("phase=dealt;one=AS KH 9D 5C 2S;two=AC KD 9H 5S 2D"));

        StudView view = Ok(engine.ViewOf(Ok(engine.Showdown(state))));

        Assert.Equal(StudOutcomeKind.Tie, view.Outcome!.Kind);
        Assert.Contains("Tie", view.Status, StringComparison.Ordinal);
        Assert.Contains("split equally", view.Status, StringComparison.Ordinal);
        Assert.Equal("High card, Ace", view.PlayerOne.Value!.Description);
    }

    [Fact]
    public void ShowdownNamesTheWinnerAndRanksBothHands()
    {
        StudState state = Ok(engine.Restore("phase=dealt;one=KS KH 4D 4C 9S;two=AS AH 2D 5C 7S"));

        StudView view = Ok(engine.ViewOf(Ok(engine.Showdown(state))));

        Assert.Equal(StudOutcomeKind.PlayerOneWins, view.Outcome!.Kind);
        Assert.Equal("Two pair, Kings and Fours", view.PlayerOne.Value!.Description);
        Assert.Equal("One pair, Aces", view.PlayerTwo.Value!.Description);
        Assert.StartsWith("Player One wins", view.Status, StringComparison.Ordinal);
    }

    [Fact]
    public void DealtViewShowsCardsButNoRanksOrOutcome()
    {
        StudView view = Ok(engine.ViewOf(Ok(engine.Deal(StudState.NoGame, Identity()))));

        Assert.Equal(5, view.PlayerOne.Cards.Count);
        Assert.Equal("Ace of Clubs", view.PlayerOne.Cards[0].Name);
        Assert.Equal("A\u2663", view.PlayerOne.Cards[0].Label);
        Assert.Null(view.PlayerOne.Value);
        Assert.Null(view.Outcome);
    }

    [Fact]
    public void ShowdownNeedsADealtHandAndHappensOnce()
    {
        StudState dealt = Ok(engine.Deal(StudState.NoGame, Identity()));

        Assert.Equal(StudReasonCodes.NoActiveGame, Code(engine.Showdown(StudState.NoGame)));
        Assert.Equal(StudReasonCodes.AlreadyShown, Code(engine.Showdown(Ok(engine.Showdown(dealt)))));
    }

    [Fact]
    public void SnapshotRoundTripsAndRestoreRejectsImpossiblePositions()
    {
        StudState shown = Ok(engine.Showdown(Ok(engine.Deal(StudState.NoGame, Identity()))));

        StudState restored = Ok(engine.Restore(Ok(engine.Snapshot(shown))));

        Assert.Equal(StudPhase.Showdown, restored.Phase);
        Assert.Equal(shown.PlayerOne, restored.PlayerOne);
        Assert.Equal(shown.PlayerTwo, restored.PlayerTwo);
        Assert.Equal(StudReasonCodes.NoActiveGame, Code(engine.Snapshot(StudState.NoGame)));
        Assert.Equal(StudReasonCodes.InvalidSnapshot, Code(engine.Restore("phase=dealt;one=AS KH 9D 5C 2S;two=AS KD 9H 5S 2D")));
        Assert.Equal(StudReasonCodes.InvalidSnapshot, Code(engine.Restore("phase=dealt;one=AS KH 9D 5C;two=AC KD 9H 5S 2D")));
        Assert.Equal(StudReasonCodes.InvalidSnapshot, Code(engine.Restore("phase=over;one=AS KH 9D 5C 2S;two=AC KD 9H 5S 2D")));
        Assert.Equal(StudReasonCodes.InvalidSnapshot, Code(engine.Restore("nonsense")));
    }

    private static string Token(StudCard card) => $"{"A23456789TJQK"[card.Rank - 1]}{"CDHS"[(int)card.Suit]}";
}
