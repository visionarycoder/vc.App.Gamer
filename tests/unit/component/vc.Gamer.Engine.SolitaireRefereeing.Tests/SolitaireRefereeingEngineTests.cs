using vc.Gamer.Engine.SolitaireRefereeing.Contract;
using vc.Gamer.Engine.SolitaireRefereeing.Service;
using vc.Ifx.Component;

namespace vc.Gamer.Engine.SolitaireRefereeing.Tests;

public sealed class SolitaireRefereeingEngineTests
{
    private static readonly ISolitaireRefereeingEngine Engine = new SolitaireRefereeingEngine();
    private static readonly int[] Identity = [.. Enumerable.Range(0, 52)];
    private static readonly string[] None4 = ["", "", "", ""];
    private static readonly string[] None7 = ["", "", "", "", "", "", ""];

    // Builds a position from the listed placements; every other card goes to the stock (or, with restInWaste, beneath the waste cards).
    private static SolitaireState Pos(int pass, string stock = "", string waste = "", string[]? found = null, string[]? tab = null, bool restInWaste = false)
    {
        found ??= None4;
        tab ??= None7;
        string[] used = [.. new[] { stock, waste }.Concat(found).Concat(tab).SelectMany(p => p.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Select(t => t.TrimStart('*'))];
        string rest = string.Join(' ', from s in "CDHS" from r in "A23456789TJQK" let c = $"{r}{s}" where !used.Contains(c) select c);
        string text = restInWaste
            ? $"pass={pass};stock={stock};waste={rest} {waste};found={string.Join('|', found)};tab={string.Join('|', tab)}"
            : $"pass={pass};stock={stock} {rest};waste={waste};found={string.Join('|', found)};tab={string.Join('|', tab)}";
        return Ok(Engine.Restore(text.Replace("  ", " ").Replace("= ", "=").Replace(" ;", ";")));
    }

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

    private static string Text(SolitaireState state) => Ok(Engine.Snapshot(state));

    private static SolitaireState Moved(SolitaireState state, SolitairePile from, SolitairePile to, int count = 1) =>
        Ok(Engine.Apply(state, SolitaireMove.Move(from, to, count)));

    private static void RejectedUnchanged(SolitaireState state, SolitaireMove move, string code)
    {
        string before = Text(state);
        Rejected(Engine.Apply(state, move), code);
        Assert.Equal(before, Text(state));
    }

    // SOL-AC-01
    [Fact]
    public void StartDealsSevenPilesTwentyFourStockEmptyWasteAndFoundations()
    {
        SolitaireState state = Ok(Engine.Start(SolitaireState.NoGame, Identity));

        Assert.Equal(SolitairePhase.InPlay, state.Phase);
        Assert.Equal(1, state.Pass);
        Assert.Equal(24, state.Stock.Count);
        Assert.Empty(state.Waste);
        Assert.All(state.Foundations, f => Assert.Empty(f));
        for (int i = 0; i < 7; i++)
        {
            Assert.Equal(i + 1, state.Tableau[i].Count);
            Assert.True(state.Tableau[i][^1].FaceUp);
            Assert.All(state.Tableau[i].Take(i), c => Assert.False(c.FaceUp));
        }

        Assert.Equal("pass=1;stock=3H 4H 5H 6H 7H 8H 9H TH JH QH KH AS 2S 3S 4S 5S 6S 7S 8S 9S TS JS QS KS;waste=;found=|||;tab=AC|*2C 3C|*4C *5C 6C|*7C *8C *9C TC|*JC *QC *KC *AD 2D|*3D *4D *5D *6D *7D 8D|*9D *TD *JD *QD *KD *AH 2H", Text(state));
        Assert.Equal(52, Ok(Engine.ViewOf(state)).StockCount + 28);
    }

    [Fact]
    public void StartRejectsBadArrangementsAndAGameInPlay()
    {
        Rejected(Engine.Start(SolitaireState.NoGame, [.. Enumerable.Range(0, 51)]), SolitaireReasonCodes.InvalidArrangement);
        Rejected(Engine.Start(SolitaireState.NoGame, [.. Enumerable.Repeat(3, 52)]), SolitaireReasonCodes.InvalidArrangement);
        Rejected(Engine.Start(Ok(Engine.Start(SolitaireState.NoGame, Identity)), Identity), SolitaireReasonCodes.GameInProgress);
        Rejected(Engine.Apply(SolitaireState.NoGame, SolitaireMove.Draw), SolitaireReasonCodes.NoActiveGame);
    }

    [Fact]
    public void ArrangementDecidesTheDeal()
    {
        SolitaireState reversed = Ok(Engine.Start(SolitaireState.NoGame, [.. Identity.Reverse()]));

        Assert.Equal(new SolitaireCard(13, SolitaireSuit.Spades), reversed.Tableau[0][0].Card);
    }

    // SOL-AC-02
    [Fact]
    public void DrawMovesOneCardAndTheWasteTurnsOverUpToThreePasses()
    {
        SolitaireState state = Ok(Engine.Start(SolitaireState.NoGame, Identity));
        SolitaireCard first = state.Stock[0];

        state = Ok(Engine.Apply(state, SolitaireMove.Draw));
        Assert.Equal(23, state.Stock.Count);
        Assert.Equal(first, Assert.Single(state.Waste));

        for (int i = 0; i < 23; i++)
        {
            state = Ok(Engine.Apply(state, SolitaireMove.Draw));
        }

        Assert.Empty(state.Stock);
        Assert.Equal(24, state.Waste.Count);

        state = Ok(Engine.Apply(state, SolitaireMove.Draw));
        Assert.Equal(2, state.Pass);
        Assert.Empty(state.Waste);
        Assert.Equal(first, state.Stock[0]);
        Assert.Equal(24, state.Stock.Count);
    }

    [Fact]
    public void NoTurnOverAfterTheThirdPassAndNothingToDrawWhenBothPilesAreEmpty()
    {
        SolitaireState third = Pos(3, waste: "9H", tab: ["AC", "", "", "", "", "", ""], restInWaste: true);
        Rejected(Engine.Apply(third, SolitaireMove.Draw), SolitaireReasonCodes.NoRecycleLeft);

        SolitaireState second = Pos(2, waste: "9H", tab: ["AC", "", "", "", "", "", ""], restInWaste: true);
        Assert.Equal(3, Ok(Engine.Apply(second, SolitaireMove.Draw)).Pass);

        string[] found = ["AC 2C 3C 4C 5C 6C 7C 8C 9C TC JC QC KC", "", "", ""];
        found = [found[0], "AD 2D 3D 4D 5D 6D 7D 8D 9D TD JD QD KD", "AH 2H 3H 4H 5H 6H 7H 8H 9H TH JH QH KH", "AS 2S 3S 4S 5S 6S 7S 8S 9S TS JS QS"];
        SolitaireState bare = Pos(1, found: found, tab: ["KS", "", "", "", "", "", ""]);
        Assert.Empty(bare.Stock);
        Rejected(Engine.Apply(bare, SolitaireMove.Draw), SolitaireReasonCodes.NothingToDraw);
    }

    // SOL-AC-03
    [Fact]
    public void LegalRunMovesAndFlipsTheCardBeneath()
    {
        SolitaireState state = Pos(1, tab: ["*9C 4S 3H", "5H", "", "", "", "", ""]);

        state = Moved(state, SolitairePile.Tableau(0), SolitairePile.Tableau(1), 2);

        Assert.Contains("tab=9C|5H 4S 3H|", Text(state));
        Assert.Equal(new SolitaireTableauCard(new SolitaireCard(9, SolitaireSuit.Clubs), true), Assert.Single(state.Tableau[0]));
    }

    [Fact]
    public void IllegalMovesAreRejectedWithAReasonAndChangeNothing()
    {
        SolitaireState state = Pos(1, tab: ["*9C 4S 3S", "6S", "9D", "KS", "", "", ""]);
        SolitairePile t(int i) => SolitairePile.Tableau(i);

        RejectedUnchanged(state, SolitaireMove.Move(t(2), t(3)), SolitaireReasonCodes.TableauMismatch);
        RejectedUnchanged(state, SolitaireMove.Move(t(0), t(1), 2), SolitaireReasonCodes.NotARun);
        RejectedUnchanged(state, SolitaireMove.Move(t(0), t(1), 3), SolitaireReasonCodes.FaceDown);
        RejectedUnchanged(state, SolitaireMove.Move(t(0), t(1), 9), SolitaireReasonCodes.NotEnoughCards);
        RejectedUnchanged(state, SolitaireMove.Move(t(4), t(1)), SolitaireReasonCodes.EmptySource);
        RejectedUnchanged(state, SolitaireMove.Move(t(0), t(7)), SolitaireReasonCodes.InvalidPile);

    }

    // SOL-AC-04
    [Fact]
    public void AnAceFoundsAndTheSuitContinuesInOrder()
    {
        SolitaireState state = Pos(1, waste: "2H", tab: ["AH", "3H 2S", "", "", "", "", ""]);

        state = Moved(state, SolitairePile.Tableau(0), SolitairePile.Foundation(2));
        state = Moved(state, SolitairePile.Waste, SolitairePile.Foundation(2));
        Assert.Equal(2, state.Foundations[2].Count);

        RejectedUnchanged(state, SolitaireMove.Move(SolitairePile.Tableau(1), SolitairePile.Foundation(2)), SolitaireReasonCodes.FoundationMismatch);
        RejectedUnchanged(state, SolitaireMove.Move(SolitairePile.Tableau(1), SolitairePile.Foundation(0), 2), SolitaireReasonCodes.SingleCardOnly);
        RejectedUnchanged(state, SolitaireMove.Move(SolitairePile.Tableau(1), SolitairePile.Foundation(0)), SolitaireReasonCodes.FoundationMismatch);
    }

    // SOL-AC-05
    [Fact]
    public void OnlyAKingOrKingRunGoesOnAnEmptyTableauPile()
    {
        SolitaireState state = Pos(1, waste: "KH", tab: ["", "QH", "KS JH", "*3C KD QC", "", "", ""]);
        SolitairePile t(int i) => SolitairePile.Tableau(i);

        RejectedUnchanged(state, SolitaireMove.Move(t(1), t(0)), SolitaireReasonCodes.KingOnly);

        SolitaireState king = Moved(state, SolitairePile.Waste, t(0));
        Assert.Equal(13, king.Tableau[0][0].Card.Rank);

        SolitaireState run = Moved(state, t(3), t(4), 2);
        Assert.Equal(2, run.Tableau[4].Count);
        Assert.True(run.Tableau[3][0].FaceUp);
    }

    // SOL-AC-06
    [Fact]
    public void TheLastCardOnTheFoundationsWinsTheGame()
    {
        string[] found = ["AC 2C 3C 4C 5C 6C 7C 8C 9C TC JC QC KC", "AD 2D 3D 4D 5D 6D 7D 8D 9D TD JD QD KD", "AH 2H 3H 4H 5H 6H 7H 8H 9H TH JH QH KH", "AS 2S 3S 4S 5S 6S 7S 8S 9S TS JS QS"];
        SolitaireState state = Pos(1, found: found, tab: ["KS", "", "", "", "", "", ""]);
        Assert.Equal(SolitairePhase.InPlay, state.Phase);

        state = Moved(state, SolitairePile.Tableau(0), SolitairePile.Foundation(3));

        Assert.Equal(SolitairePhase.Won, state.Phase);
        SolitaireView view = Ok(Engine.ViewOf(state));
        Assert.Equal(new SolitaireOutcome(SolitaireOutcomeKind.Win, SolitaireOutcomeReasons.AllCardsOnFoundations), view.Outcome);
        Assert.Equal(52, view.Foundations.Sum(f => f.Count));
        Assert.Equal(SolitairePhase.InPlay, Ok(Engine.Start(state, Identity)).Phase);
    }

    [Fact]
    public void NoDrawTurnOverOrUsefulMoveAfterTheThirdPassIsStuck()
    {
        SolitaireState stuck = Pos(3, waste: "QS", tab: ["KS", "", "", "", "", "", ""], restInWaste: true);

        Assert.Equal(SolitairePhase.Stuck, stuck.Phase);
        Assert.Equal(new SolitaireOutcome(SolitaireOutcomeKind.Stuck, SolitaireOutcomeReasons.NoLegalMoveAfterThirdPass), Ok(Engine.ViewOf(stuck)).Outcome);
        Assert.Equal(SolitairePhase.InPlay, Pos(2, waste: "QS", tab: ["KS", "", "", "", "", "", ""], restInWaste: true).Phase);
        Assert.Equal(SolitairePhase.InPlay, Pos(3, stock: "QS", tab: ["KS", "", "", "", "", "", ""], restInWaste: true).Phase);
        Assert.Equal(SolitairePhase.InPlay, Ok(Engine.Start(stuck, Identity)).Phase);
    }

    [Fact]
    public void DrawingTheLastCardCanEndInStuck()
    {
        SolitaireState state = Pos(3, stock: "QS", tab: ["KS", "", "", "", "", "", ""], restInWaste: true);

        state = Ok(Engine.Apply(state, SolitaireMove.Draw));

        Assert.Equal(SolitairePhase.Stuck, state.Phase);
    }

    [Fact]
    public void SnapshotRoundTripsAndInvalidPositionsAreRejected()
    {
        SolitaireState state = Ok(Engine.Apply(Ok(Engine.Start(SolitaireState.NoGame, Identity)), SolitaireMove.Draw));
        Assert.Equal(Text(state), Text(Ok(Engine.Restore(Text(state)))));

        string good = Text(Ok(Engine.Start(SolitaireState.NoGame, Identity)));
        Rejected(Engine.Restore(""), SolitaireReasonCodes.InvalidSnapshot);
        Rejected(Engine.Restore("nonsense"), SolitaireReasonCodes.InvalidSnapshot);
        Rejected(Engine.Restore(good.Replace("pass=1", "pass=4")), SolitaireReasonCodes.InvalidSnapshot);
        Rejected(Engine.Restore(good.Replace("3H 4H", "3H 3H")), SolitaireReasonCodes.InvalidSnapshot);
        Rejected(Engine.Restore(good.Replace("tab=AC|*2C 3C", "tab=*AC|2C *3C")), SolitaireReasonCodes.InvalidSnapshot);
        Rejected(Engine.Restore(good.Replace("found=|||", "found=2C|||").Replace(" 2C", "")), SolitaireReasonCodes.InvalidSnapshot);
        Rejected(Engine.Snapshot(SolitaireState.NoGame), SolitaireReasonCodes.NoActiveGame);
    }
}
