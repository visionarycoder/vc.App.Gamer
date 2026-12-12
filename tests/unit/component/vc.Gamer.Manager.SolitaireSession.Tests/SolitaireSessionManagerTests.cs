using vc.Gamer.Access.GameState.Contract;
using vc.Gamer.Access.GameState.Service;
using vc.Gamer.Engine.SolitaireRefereeing.Service;
using vc.Gamer.Manager.SolitaireSession.Contract;
using vc.Gamer.Manager.SolitaireSession.Service;
using vc.Gamer.Util.Randomness.Service;
using vc.Ifx.Component;

namespace vc.Gamer.Manager.SolitaireSession.Tests;

public sealed class SolitaireSessionManagerTests
{
    private const string NearlyWon = "pass=1;stock=;waste=;found=AC 2C 3C 4C 5C 6C 7C 8C 9C TC JC QC KC|AD 2D 3D 4D 5D 6D 7D 8D 9D TD JD QD KD|AH 2H 3H 4H 5H 6H 7H 8H 9H TH JH QH KH|AS 2S 3S 4S 5S 6S 7S 8S 9S TS JS QS;tab=KS||||||";

    private readonly GameStateAccess access = new();

    private SolitaireSessionManager ManagerWith(ulong seed) => new(new SolitaireRefereeingEngine(), access, new SeededRandomnessUtil(seed));

    private static T Ok<T>(ComponentResponse<T> response)
    {
        Assert.True(response.Success, string.Join(',', response.ErrorsCollection.Select(e => e.Code.Value)));
        return response.Value!;
    }

    private static string Describe(SolitaireSessionView view) =>
        string.Join('/', view.Tableau.Select(p => string.Join(' ', p.Select(c => c.FaceUp ? c.Name : "?")))) + $"|{view.StockCount}|{view.Pass}";

    // SOL-AC-01
    [Fact]
    public async Task StartDealsTheCompleteLayout()
    {
        SolitaireSessionView view = Ok(await ManagerWith(1).StartSessionAsync(default));

        Assert.Equal(24, view.StockCount);
        Assert.Equal(1, view.Pass);
        Assert.Equal(3, view.PassLimit);
        Assert.Empty(view.Waste);
        Assert.Equal(Enumerable.Range(1, 7), view.Tableau.Select(p => p.Count));
        Assert.All(view.Tableau, p => Assert.True(p[^1].FaceUp));
        Assert.All(view.Foundations, f => Assert.Empty(f));
        Assert.Null(view.Outcome);
    }

    [Fact]
    public async Task DealComesFromTheRandomnessUtilityNotTheEngine()
    {
        var manager = new SolitaireSessionManager(new SolitaireRefereeingEngine(), access, new FixtureRandomnessUtil([.. Enumerable.Range(0, 52)]));

        SolitaireSessionView view = Ok(await manager.StartSessionAsync(default));

        Assert.Equal(1, view.Tableau[0][0].Rank);
    }

    // SOL-AC-02
    [Fact]
    public async Task DrawsAreRememberedAndTheWasteTurnsOver()
    {
        SolitaireSessionManager manager = ManagerWith(2);
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;

        SolitaireSessionView view = Ok(await manager.DrawAsync(id, default));
        Assert.Equal(23, view.StockCount);
        Assert.Single(view.Waste);
        Assert.Equal(23, Ok(await manager.GetViewAsync(id, default)).StockCount);

        for (int i = 0; i < 23; i++)
        {
            await manager.DrawAsync(id, default);
        }

        view = Ok(await manager.DrawAsync(id, default));
        Assert.Equal(2, view.Pass);
        Assert.Equal(24, view.StockCount);
        Assert.Empty(view.Waste);
    }

    // SOL-AC-03
    [Fact]
    public async Task RejectedMoveGivesTheReasonAndTheUnchangedView()
    {
        SolitaireSessionManager manager = ManagerWith(3);
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        SolitaireSessionView before = Ok(await manager.GetViewAsync(id, default));

        var response = await manager.MoveCardsAsync(id, SolitaireSessionPile.Waste, SolitaireSessionPile.Tableau(0), 1, default);

        Assert.False(response.Success);
        Assert.Equal(SolitaireSessionReasonCodes.EmptySource, Assert.Single(response.ErrorsCollection).Code.Value);
        Assert.Equal(Describe(before), Describe(response.Value!));
        Assert.Equal(Describe(before), Describe(Ok(await manager.GetViewAsync(id, default))));
    }

    [Fact]
    public async Task LegalMoveIsAppliedForAnInjectedPosition()
    {
        SolitaireSessionManager manager = ManagerWith(3);
        string rest = string.Join(' ', from s in "CDHS" from r in "A23456789TJQK" let c = $"{r}{s}" where c is not ("9C" or "4S" or "3H" or "5H") select c);
        string id = Ok(await access.CreateAsync("solitaire", $"pass=1;stock={rest};waste=;found=|||;tab=*9C 4S 3H|5H|||||", default)).Key.Value;

        SolitaireSessionView view = Ok(await manager.MoveCardsAsync(id, SolitaireSessionPile.Tableau(0), SolitaireSessionPile.Tableau(1), 2, default));

        Assert.Equal(3, view.Tableau[1].Count);
        Assert.Equal(9, Assert.Single(view.Tableau[0]).Rank);
        Assert.True(view.Tableau[0][0].FaceUp);
    }

    // SOL-AC-06
    [Fact]
    public async Task WinningMoveReportsTheWinAndStartAgainOffersANewDeal()
    {
        SolitaireSessionManager manager = ManagerWith(4);
        string id = Ok(await access.CreateAsync("solitaire", NearlyWon, default)).Key.Value;

        SolitaireSessionView won = Ok(await manager.MoveCardsAsync(id, SolitaireSessionPile.Tableau(0), SolitaireSessionPile.Foundation(3), 1, default));

        Assert.Equal(SolitaireSessionOutcomeKind.Win, won.Outcome!.Kind);
        Assert.Equal(52, won.Foundations.Sum(f => f.Count));

        SolitaireSessionView again = Ok(await manager.StartAgainAsync(id, default));
        Assert.Null(again.Outcome);
        Assert.Equal(24, again.StockCount);
    }

    [Fact]
    public async Task StuckPositionReportsNoLegalMovesAndStartAgainIsRefusedDuringPlay()
    {
        SolitaireSessionManager manager = ManagerWith(5);
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;

        var refused = await manager.StartAgainAsync(id, default);
        Assert.False(refused.Success);
        Assert.Equal(SolitaireSessionReasonCodes.GameInProgress, Assert.Single(refused.ErrorsCollection).Code.Value);

        string stuck = "pass=3;stock=;waste=" + string.Join(' ', from s in "CDHS" from r in "A23456789TJQK" let c = $"{r}{s}" where c != "KS" && c != "QS" select c) + " QS;found=|||;tab=KS||||||";
        string stuckId = Ok(await access.CreateAsync("solitaire", stuck, default)).Key.Value;

        SolitaireSessionView view = Ok(await manager.GetViewAsync(stuckId, default));
        Assert.Equal(SolitaireSessionOutcomeKind.Stuck, view.Outcome!.Kind);
        Assert.Null(Ok(await manager.StartAgainAsync(stuckId, default)).Outcome);
    }

    [Fact]
    public async Task UnknownAndLeftSessionsAreReported()
    {
        SolitaireSessionManager manager = ManagerWith(6);
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;

        Assert.Equal(SolitaireSessionReasonCodes.UnknownSession, Assert.Single((await manager.DrawAsync("nope", default)).ErrorsCollection).Code.Value);
        Assert.True((await manager.LeaveSessionAsync(id, default)).Success);
        Assert.False((await manager.GetViewAsync(id, default)).Success);
        Assert.False((await manager.LeaveSessionAsync(id, default)).Success);
    }

    // SOL-AC-07 (deterministic part: the same arrangement and actions give the same layout and reasons)
    [Fact]
    public async Task SameSeedAndActionsGiveIdenticalViewsAndRejections()
    {
        async Task<string> Play()
        {
            var manager = new SolitaireSessionManager(new SolitaireRefereeingEngine(), new GameStateAccess(), new SeededRandomnessUtil(77));
            string id = Ok(await manager.StartSessionAsync(default)).SessionId;
            await manager.DrawAsync(id, default);
            var rejected = await manager.MoveCardsAsync(id, SolitaireSessionPile.Tableau(0), SolitaireSessionPile.Tableau(1), 1, default);
            return Describe(Ok(await manager.GetViewAsync(id, default))) + string.Join(',', rejected.ErrorsCollection.Select(e => e.Code.Value));
        }

        Assert.Equal(await Play(), await Play());
    }
}
