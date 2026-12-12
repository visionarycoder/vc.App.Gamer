using vc.Gamer.Engine.CardGames.Contract.GinRummy;
using vc.Gamer.Engine.CardGames.Service.GinRummy;
using vc.Ifx.Component;

namespace vc.Gamer.Engine.CardGames.Tests.GinRummy;

public sealed class GinRummyRefereeingEngineTests
{
    private const string Ranks = "A23456789TJQK";
    private const string Suits = "CDHS";
    private const string Knockable = "9C 9D 9H 2S 3S 4S 5S 8D AC AD 2H";
    private const string Loose = "KC QD JH TS 8C 6D 4H 3C 2D 7S";
    private const string ThreeSets = "KC KD KH QC QD QH JC JD JH";

    private static readonly IGinRummyRefereeingEngine Engine = new GinRummyRefereeingEngine();
    private static readonly int[] Identity = [.. Enumerable.Range(0, 52)];

    private static GinCard Card(string token) => new(Ranks.IndexOf(token[0], StringComparison.Ordinal) + 1, (GinSuit)Suits.IndexOf(token[1], StringComparison.Ordinal));

    private static List<GinCard> Cards(string tokens) => [.. tokens.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(Card)];

    private static T Ok<T>(ComponentResponse<T> response)
    {
        Assert.True(response.Success, string.Join(',', response.ErrorsCollection.Select(e => e.Code.Value)));
        return response.Value!;
    }

    private static void Rejected<T>(ComponentResponse<T> response, string code)
    {
        Assert.False(response.Success);
        Assert.Equal(code, Assert.Single(response.ErrorsCollection).Code.Value);
    }

    private static string Text(GinState state) => Ok(Engine.Snapshot(state));

    // Builds an in-play position; unlisted cards fill the stock (the first stockCount of them) and the remainder lies beneath the discard pile.
    private static GinState Snap(string one, string two, string discard = "7H", int active = 1, bool discardStage = false, string score = "0|0", int stockCount = 20, string? marker = null)
    {
        string[] used = [.. $"{one} {two} {discard}".Split(' ')];
        string[] rest = [.. from s in Suits from r in Ranks let t = $"{r}{s}" where !used.Contains(t) select t];
        string stock = string.Join(' ', rest.Take(stockCount));
        string under = string.Join(' ', rest.Skip(stockCount).Select(t => t + ".1"));
        string disc = (under + " " + (marker is null ? discard : $"{discard}.{marker}")).Trim();
        string text = $"phase=play;dealer={3 - active};active={active};stage={(discardStage ? "discard" : "draw")};shown=1;score={score};h1={one};h2={two};stock={stock};disc={disc};result=-";
        return Ok(Engine.Restore(text));
    }

    private static GinState Started() => Ok(Engine.Start(GinState.NoGame, Identity));

    private static GinState Finished(string one, string two, string discarding, GinMoveKind kind, string score = "0|0")
    {
        GinState state = Snap(one, two, discardStage: true, score: score);
        GinMove move = new(kind, GinPlayer.One, Card(discarding));
        return Ok(Engine.Apply(state, move));
    }

    // GIN-AC-01
    [Fact]
    public void StartDealsTenEachTurnsUpOneAndLeavesThirtyOneInStockWithTheNonDealerFirstAndHandHidden()
    {
        GinState state = Started();

        Assert.Equal(GinPhase.InPlay, state.Phase);
        Assert.Equal(10, state.HandOne.Count);
        Assert.Equal(10, state.HandTwo.Count);
        Assert.Equal(31, state.Stock.Count);
        Assert.Equal(Card("8D"), Assert.Single(state.Discards).Card);
        Assert.Equal(GinPlayer.Two, state.Dealer);
        Assert.Equal(GinPlayer.One, state.Active);
        Assert.Equal(GinStage.Draw, state.Stage);
        Assert.False(state.Revealed);
        Assert.Equal(52, state.HandOne.Concat(state.HandTwo).Concat(state.Stock).Append(state.Discards[0].Card).Distinct().Count());
    }

    [Fact]
    public void StartRejectsABadArrangementAndAGameAlreadyInProgress()
    {
        Rejected(Engine.Start(GinState.NoGame, [.. Enumerable.Range(0, 51)]), GinReasonCodes.InvalidArrangement);
        Rejected(Engine.Start(GinState.NoGame, [.. Enumerable.Repeat(1, 52)]), GinReasonCodes.InvalidArrangement);
        Rejected(Engine.Start(Started(), Identity), GinReasonCodes.GameInProgress);
    }

    [Fact]
    public void TheSameArrangementIsDeterministicAndDifferentOnesDealDifferently()
    {
        GinState reversed = Ok(Engine.Start(GinState.NoGame, [.. Enumerable.Range(0, 52).Reverse()]));

        Assert.Equal(Text(Started()), Text(Started()));
        Assert.NotEqual(Text(Started()), Text(reversed));
    }

    // GIN-BR-007: a hidden hand shows no cards; once revealed only the active hand is visible.
    [Fact]
    public void HandsAreHiddenUntilTheIncomingPlayerRevealsAndTheOtherHandIsNeverShown()
    {
        GinState state = Started();
        GinView hidden = Ok(Engine.ViewOf(state));

        Assert.True(hidden.HandHidden);
        Assert.Null(hidden.ActiveHand);
        Assert.Equal(10, hidden.HandSizeOne);
        Assert.Equal(10, hidden.HandSizeTwo);
        Assert.Equal(31, hidden.StockCount);
        Assert.Equal(Card("8D"), hidden.DiscardTop!.Card);

        Rejected(Engine.Apply(state, GinMove.DrawStock(GinPlayer.One)), GinReasonCodes.HandHidden);
        Rejected(Engine.Apply(state, GinMove.Reveal(GinPlayer.Two)), GinReasonCodes.NotYourTurn);

        GinState shown = Ok(Engine.Apply(state, GinMove.Reveal(GinPlayer.One)));
        GinView view = Ok(Engine.ViewOf(shown));
        Assert.False(view.HandHidden);
        Assert.Equal(10, view.ActiveHand!.Cards.Count);
        Rejected(Engine.Apply(shown, GinMove.Reveal(GinPlayer.One)), GinReasonCodes.AlreadyRevealed);
    }

    // GIN-AC-02
    [Fact]
    public void DrawingFromTheStockOrTheDiscardGivesElevenCardsAndMovesToDiscard()
    {
        GinState shown = Ok(Engine.Apply(Started(), GinMove.Reveal(GinPlayer.One)));

        GinState fromStock = Ok(Engine.Apply(shown, GinMove.DrawStock(GinPlayer.One)));
        Assert.Equal(11, fromStock.HandOne.Count);
        Assert.Equal(30, fromStock.Stock.Count);
        Assert.Equal(GinStage.Discard, fromStock.Stage);
        Assert.Equal(Card("8D"), Assert.Single(fromStock.Discards).Card);

        GinState fromDiscard = Ok(Engine.Apply(shown, GinMove.DrawDiscard(GinPlayer.One)));
        Assert.Equal(11, fromDiscard.HandOne.Count);
        Assert.Contains(Card("8D"), fromDiscard.HandOne);
        Assert.Empty(fromDiscard.Discards);
        Assert.Equal(31, fromDiscard.Stock.Count);
    }

    [Fact]
    public void DrawingOutOfTurnOrOutOfStageIsRejectedAndLeavesTheStateUnchanged()
    {
        GinState shown = Ok(Engine.Apply(Started(), GinMove.Reveal(GinPlayer.One)));
        string before = Text(shown);

        Rejected(Engine.Apply(shown, GinMove.DrawStock(GinPlayer.Two)), GinReasonCodes.NotYourTurn);
        Rejected(Engine.Apply(shown, GinMove.Discard(GinPlayer.One, shown.HandOne[0])), GinReasonCodes.WrongStage);
        Assert.Equal(before, Text(shown));

        GinState drawn = Ok(Engine.Apply(shown, GinMove.DrawStock(GinPlayer.One)));
        Rejected(Engine.Apply(drawn, GinMove.DrawStock(GinPlayer.One)), GinReasonCodes.WrongStage);
        Rejected(Engine.Apply(drawn, GinMove.DrawDiscard(GinPlayer.One)), GinReasonCodes.WrongStage);
    }

    [Fact]
    public void TheCardJustDiscardedCannotBeDrawnBackByItsOwner()
    {
        GinState state = Snap("AC 2C 4C 6C 8C TC QC 2D 4D 6D", "3C 5C 7C 9C JC KC AD 3D 5D 7D", discard: "KH", marker: "1");

        Rejected(Engine.Apply(state, GinMove.DrawDiscard(GinPlayer.One)), GinReasonCodes.OwnDiscard);
        Assert.True(Engine.Apply(state, GinMove.DrawStock(GinPlayer.One)).Success);
    }

    // GIN-AC-03
    [Fact]
    public void DiscardingPutsTheCardOnTopHandsTheTurnOverAndHidesTheHand()
    {
        GinState drawn = Ok(Engine.Apply(Ok(Engine.Apply(Started(), GinMove.Reveal(GinPlayer.One))), GinMove.DrawStock(GinPlayer.One)));
        GinCard card = drawn.HandOne[3];

        GinState next = Ok(Engine.Apply(drawn, GinMove.Discard(GinPlayer.One, card)));

        Assert.Equal(10, next.HandOne.Count);
        Assert.Equal(card, next.Discards[^1].Card);
        Assert.Equal(GinPlayer.Two, next.Active);
        Assert.Equal(GinStage.Draw, next.Stage);
        Assert.False(next.Revealed);
        Assert.Null(Ok(Engine.ViewOf(next)).ActiveHand);
    }

    [Fact]
    public void DiscardingACardNotInHandOrForTheWrongPlayerIsRejected()
    {
        GinState state = Snap(Knockable, Loose, discardStage: true);

        Rejected(Engine.Apply(state, GinMove.Discard(GinPlayer.One, Card("KS"))), GinReasonCodes.CardNotInHand);
        Rejected(Engine.Apply(state, GinMove.Discard(GinPlayer.Two, Card("KC"))), GinReasonCodes.NotYourTurn);
    }

    // GIN-AC-04
    [Fact]
    public void AnalyzeFindsSetsRunsAndDeadwood()
    {
        GinAnalysis setAndRun = Ok(Engine.Analyze(Cards("9C 9D 9H 2S 3S 4S 5S 8D AC AD")));
        Assert.Equal(2, setAndRun.Melds.Count);
        Assert.Equal(10, setAndRun.DeadwoodPoints);

        Assert.Equal(0, Ok(Engine.Analyze(Cards("AS 2S 3S 4D 5D 6D 7D KC KD KH"))).DeadwoodPoints);
    }

    [Fact]
    public void AceIsLowOnlyAndRunsDoNotWrap()
    {
        GinAnalysis analysis = Ok(Engine.Analyze(Cards("JS QS KS AS 2C 4C 6C 8C TD 3H")));

        Assert.Single(analysis.Melds);
        Assert.Equal(1 + 2 + 4 + 6 + 8 + 10 + 3, analysis.DeadwoodPoints);
        Assert.Equal(61, Ok(Engine.Analyze(Cards("QS KS AS 2S 5C 7C 9C JD 3H 4D"))).DeadwoodPoints);
    }

    [Fact]
    public void AnalyzeChoosesTheArrangementWithTheLeastDeadwood()
    {
        GinAnalysis analysis = Ok(Engine.Analyze(Cards("5C 5D 5H 5S 6S 7S 2C 3D 4H KC")));

        Assert.Equal(2 + 3 + 4 + 10, analysis.DeadwoodPoints);
        Assert.Equal(2, analysis.Melds.Count);
    }

    [Fact]
    public void AnalyzeRejectsDuplicatesAndOversizedHands()
    {
        Rejected(Engine.Analyze(Cards("5C 5C")), GinReasonCodes.InvalidHand);
        Rejected(Engine.Analyze(Cards("AC 2C 3C 4C 5C 6C 7C 8C 9C TC JC QC")), GinReasonCodes.InvalidHand);
    }

    // GIN-AC-05
    [Fact]
    public void KnockWithTenDeadwoodIsAcceptedAndWinsTheDifference()
    {
        GinState after = Finished(Knockable, Loose, "2H", GinMoveKind.Knock);

        Assert.Equal(GinPhase.HandOver, after.Phase);
        Assert.Equal(new GinHandResult(GinResultKind.Knock, GinPlayer.One, GinPlayer.One, 60), after.Result);
        Assert.Equal(60, after.ScoreOne);
        Assert.Equal(0, after.ScoreTwo);
    }

    [Fact]
    public void KnockWithElevenDeadwoodIsRejectedWithAReasonAndTheViewMarksWhichCardsMayKnock()
    {
        GinState state = Snap(Knockable, Loose, discardStage: true);
        string before = Text(state);

        Rejected(Engine.Apply(state, GinMove.Knock(GinPlayer.One, Card("AC"))), GinReasonCodes.DeadwoodTooHigh);
        Assert.Equal(before, Text(state));

        GinHandView hand = Ok(Engine.ViewOf(state)).ActiveHand!;
        Assert.True(hand.Cards.Single(c => c.Card.Card == Card("2H")).CanKnock);
        Assert.False(hand.Cards.Single(c => c.Card.Card == Card("AC")).CanKnock);
    }

    [Fact]
    public void GinWinsTheBonusPlusOpponentDeadwoodAndNeedsZeroDeadwood()
    {
        const string gin = "9C 9D 9H 2S 3S 4S 5S 6D 7D 8D KC";
        const string opponent = "KD QD JH TS 8C 5D 4H 3C 2D 7S";

        GinState after = Finished(gin, opponent, "KC", GinMoveKind.Gin);

        Assert.Equal(new GinHandResult(GinResultKind.Gin, GinPlayer.One, GinPlayer.One, 25 + 69), after.Result);
        Assert.Equal(94, after.ScoreOne);
        Rejected(Engine.Apply(Snap(Knockable, Loose, discardStage: true), GinMove.Gin(GinPlayer.One, Card("2H"))), GinReasonCodes.NotGin);
    }

    [Fact]
    public void KnockingWithZeroDeadwoodCountsAsGin()
    {
        GinState after = Finished("9C 9D 9H 2S 3S 4S 5S 6D 7D 8D KC", "KD QD JH TS 8C 5D 4H 3C 2D 7S", "KC", GinMoveKind.Knock);

        Assert.Equal(GinResultKind.Gin, after.Result!.Kind);
    }

    [Fact]
    public void UndercutGivesTheDefenderTheBonusPlusTheDifference()
    {
        GinState after = Finished(Knockable, ThreeSets + " AS", "2H", GinMoveKind.Knock);

        Assert.Equal(new GinHandResult(GinResultKind.Undercut, GinPlayer.One, GinPlayer.Two, 25 + 9), after.Result);
        Assert.Equal(0, after.ScoreOne);
        Assert.Equal(34, after.ScoreTwo);
    }

    [Fact]
    public void EqualDeadwoodIsATieAndNobodyScores()
    {
        GinState after = Finished(Knockable, ThreeSets + " TS", "2H", GinMoveKind.Knock);

        Assert.Equal(GinResultKind.Tie, after.Result!.Kind);
        Assert.Equal(0, after.ScoreOne + after.ScoreTwo);
        Assert.Equal(GinPhase.HandOver, after.Phase);
    }

    [Fact]
    public void ThereIsNoLayoffTheDefendersDeadwoodIsNotReduced()
    {
        // The defender's 6S 7S would extend the knocker's 2S-5S run, but layoff is not allowed.
        GinState after = Finished(Knockable, "6S 7S KD QD JH TC 8C 5D 4H 3C", "2H", GinMoveKind.Knock);

        Assert.Equal(GinResultKind.Knock, after.Result!.Kind);
        Assert.Equal(63, after.Result.Points);
    }

    // GIN-AC-06
    [Fact]
    public void ReachingTheTargetEndsTheGameAndNamesTheWinner()
    {
        GinState after = Finished("9C 9D 9H 2S 3S 4S 5S 6D 7D 8D KC", "KD QD JH TS 8C 5D 4H 3C 2D 7S", "KC", GinMoveKind.Gin, score: "20|0");

        Assert.Equal(GinPhase.GameOver, after.Phase);
        Assert.Equal(114, after.ScoreOne);
        GinView view = Ok(Engine.ViewOf(after));
        Assert.Equal(GinPlayer.One, view.Winner);
        Rejected(Engine.NextHand(after, Identity), GinReasonCodes.NoFinishedHand);
        Assert.Equal(GinPhase.InPlay, Ok(Engine.Start(after, Identity)).Phase);
        Assert.Equal(0, Ok(Engine.Start(after, Identity)).ScoreOne);
    }

    [Fact]
    public void BelowTheTargetTheNextHandAlternatesTheDealerAndKeepsScores()
    {
        GinState after = Finished(Knockable, Loose, "2H", GinMoveKind.Knock);
        GinView over = Ok(Engine.ViewOf(after));

        Assert.Null(over.Winner);
        Assert.Equal(GinResultKind.Knock, over.Result!.Kind);
        Assert.Equal(10, over.Result.HandOne.Cards.Count);
        Assert.Equal(10, over.Result.HandTwo.Cards.Count);

        GinState next = Ok(Engine.NextHand(after, Identity));
        Assert.Equal(GinPhase.InPlay, next.Phase);
        Assert.Equal(GinPlayer.One, next.Dealer);
        Assert.Equal(GinPlayer.Two, next.Active);
        Assert.Equal(60, next.ScoreOne);
        Assert.False(next.Revealed);
        Rejected(Engine.NextHand(next, Identity), GinReasonCodes.NoFinishedHand);
    }

    [Fact]
    public void AnEmptyStockEndsTheHandAsADrawWithoutScoring()
    {
        GinState state = Snap(Loose, "KD QC JS TH 8D 6C 4S 3H 2C 7D", discard: "AH", stockCount: 1, score: "10|20");

        GinState drawn = Ok(Engine.Apply(state, GinMove.DrawStock(GinPlayer.One)));
        GinState after = Ok(Engine.Apply(drawn, GinMove.Discard(GinPlayer.One, Card("KC"))));

        Assert.Equal(GinPhase.HandOver, after.Phase);
        Assert.Equal(GinResultKind.Draw, after.Result!.Kind);
        Assert.Equal(0, after.Result.Points);
        Assert.Equal(10, after.ScoreOne);
        Assert.Equal(20, after.ScoreTwo);
    }

    [Fact]
    public void FinishedHandsRevealBothHandsAndRejectFurtherMoves()
    {
        GinState after = Finished(Knockable, Loose, "2H", GinMoveKind.Knock);

        Assert.False(Engine.Apply(after, GinMove.DrawStock(GinPlayer.Two)).Success);
        Assert.False(Engine.Apply(GinState.NoGame, GinMove.Reveal(GinPlayer.One)).Success);
        Assert.Null(Ok(Engine.ViewOf(after)).ActiveHand);
    }

    [Fact]
    public void SnapshotsRoundTripAndBadTextIsRejected()
    {
        GinState state = Snap(Knockable, Loose, discardStage: true, score: "30|40");
        GinState finished = Finished(Knockable, Loose, "2H", GinMoveKind.Knock);

        Assert.Equal(Text(state), Text(Ok(Engine.Restore(Text(state)))));
        Assert.Equal(Text(finished), Text(Ok(Engine.Restore(Text(finished)))));
        Rejected(Engine.Restore("nonsense"), GinReasonCodes.InvalidSnapshot);
        Rejected(Engine.Restore(Text(state).Replace("result=-", "result=zzz", StringComparison.Ordinal)), GinReasonCodes.InvalidSnapshot);
    }
}
