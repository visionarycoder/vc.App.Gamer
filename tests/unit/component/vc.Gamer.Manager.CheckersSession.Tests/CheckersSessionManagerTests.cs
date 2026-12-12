using vc.Gamer.Access.GameState.Contract;
using vc.Gamer.Access.GameState.Service;
using vc.Gamer.Engine.CheckersRefereeing.Service;
using vc.Gamer.Manager.CheckersSession.Contract;
using vc.Gamer.Manager.CheckersSession.Service;
using vc.Ifx.Component;

namespace vc.Gamer.Manager.CheckersSession.Tests;

public sealed class CheckersSessionManagerTests
{
    private readonly GameStateAccess access = new();
    private readonly CheckersSessionManager manager;

    public CheckersSessionManagerTests()
    {
        manager = new CheckersSessionManager(new CheckersRefereeingEngine(), access);
    }

    [Fact]
    public async Task AC01_StartGivesTheOpeningPositionWithRedToMove()
    {
        CheckersSessionView view = Ok(await manager.StartSessionAsync(default));

        Assert.Equal(32, view.Squares.Count);
        Assert.Equal(12, view.Squares.Count(s => s.Piece?.Side == CheckersSessionSide.Red));
        Assert.Equal(12, view.Squares.Count(s => s.Piece?.Side == CheckersSessionSide.Black));
        Assert.Equal(CheckersSessionSide.Red, view.ActiveSide);
        Assert.Null(view.Outcome);
        Assert.Equal("Red to move.", view.Status);
    }

    [Fact]
    public async Task MovesAreRememberedBetweenCallsAndTheTurnPasses()
    {
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        Ok(await Move(id, CheckersSessionSide.Red, "C3", "D4"));

        CheckersSessionView view = Ok(await manager.GetViewAsync(id, default));

        Assert.Equal(CheckersSessionSide.Black, view.ActiveSide);
        Assert.Equal("D4, Red man", view.Squares.Single(s => s.Position.ToString() == "D4").Name);
    }

    [Fact]
    public async Task AC02_AndAC03_RejectionsCarryTheReasonAndTheUnchangedView()
    {
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        Ok(await Move(id, CheckersSessionSide.Red, "C3", "D4"));
        Ok(await Move(id, CheckersSessionSide.Black, "F6", "E5"));
        CheckersSessionView before = Ok(await manager.GetViewAsync(id, default));

        var plain = await Move(id, CheckersSessionSide.Red, "A3", "B4");
        var wrongSide = await Move(id, CheckersSessionSide.Black, "E7", "F6");
        var notYours = await Move(id, CheckersSessionSide.Red, "E5", "D4");
        var outside = await Move(id, CheckersSessionSide.Red, "D4", "I9");
        var backward = await Move(id, CheckersSessionSide.Red, "D4", "C3");

        Assert.Equal(CheckersSessionReasonCodes.MandatoryCapture, Assert.Single(plain.ErrorsCollection).Code.Value);
        Assert.Equal(CheckersSessionReasonCodes.WrongTurn, Assert.Single(wrongSide.ErrorsCollection).Code.Value);
        Assert.Equal(CheckersSessionReasonCodes.NotYourPiece, Assert.Single(notYours.ErrorsCollection).Code.Value);
        Assert.Equal(CheckersSessionReasonCodes.OutsideBoard, Assert.Single(outside.ErrorsCollection).Code.Value);
        Assert.Equal(CheckersSessionReasonCodes.IllegalMove, Assert.Single(backward.ErrorsCollection).Code.Value);
        Assert.All(new[] { plain, wrongSide, notYours, outside, backward }, r => Assert.Equal(Describe(before), Describe(r.Value!)));

        CheckersSessionView captured = Ok(await Move(id, CheckersSessionSide.Red, "D4", "F6"));
        Assert.Equal(CheckersSessionSide.Black, captured.ActiveSide);
        Assert.Null(captured.Squares.Single(s => s.Position.ToString() == "E5").Piece);
    }

    [Fact]
    public async Task AC04_AChainSpansCallsAndThePieceIsReportedUntilItEnds()
    {
        string id = await Seed("C3:r A1:r D4:b F6:b A7:b", CheckersSessionSide.Red);

        CheckersSessionView mid = Ok(await Move(id, CheckersSessionSide.Red, "C3", "E5"));
        Assert.Equal("E5", mid.ChainFrom!.ToString());
        Assert.Equal(CheckersSessionSide.Red, mid.ActiveSide);
        Assert.All(mid.LegalMoves, option => Assert.True(option.IsCapture && option.From.ToString() == "E5"));

        CheckersSessionView done = Ok(await Move(id, CheckersSessionSide.Red, "E5", "G7"));
        Assert.Null(done.ChainFrom);
        Assert.Equal(CheckersSessionSide.Black, done.ActiveSide);
    }

    [Fact]
    public async Task AC05_ACrownedManIsReportedAsAKing()
    {
        string id = await Seed("C7:r A5:b", CheckersSessionSide.Red);

        CheckersSessionView view = Ok(await Move(id, CheckersSessionSide.Red, "C7", "D8"));

        Assert.Equal(CheckersSessionPieceKind.King, view.Squares.Single(s => s.Position.ToString() == "D8").Piece!.Kind);
    }

    [Fact]
    public async Task AC06_AWinIsReportedAndFurtherMovesAreRejectedUntilStartAgain()
    {
        string id = await Seed("C3:r D4:b", CheckersSessionSide.Red);
        var early = await manager.StartAgainAsync(id, default);
        Assert.Equal(CheckersSessionReasonCodes.GameInProgress, Assert.Single(early.ErrorsCollection).Code.Value);

        CheckersSessionView won = Ok(await Move(id, CheckersSessionSide.Red, "C3", "E5"));
        Assert.Equal(CheckersSessionOutcomeKind.Win, won.Outcome!.Kind);
        Assert.Equal(CheckersSessionSide.Red, won.Outcome.Winner);
        Assert.Empty(won.LegalMoves);
        var after = await Move(id, CheckersSessionSide.Black, "H8", "G7");
        Assert.Equal(CheckersSessionReasonCodes.NoActiveGame, Assert.Single(after.ErrorsCollection).Code.Value);

        CheckersSessionView fresh = Ok(await manager.StartAgainAsync(id, default));
        Assert.Equal(24, fresh.Squares.Count(s => s.Piece is not null));
        Assert.Null(fresh.Outcome);
    }

    [Fact]
    public async Task AC07_ADrawIsReportedWithBoardAndNoWinner()
    {
        string id = await Seed("A1:R H8:B", CheckersSessionSide.Black, quiet: 79);

        CheckersSessionView view = Ok(await Move(id, CheckersSessionSide.Black, "H8", "G7"));

        Assert.Equal(CheckersSessionOutcomeKind.Draw, view.Outcome!.Kind);
        Assert.Null(view.Outcome.Winner);
        Assert.Equal(CheckersSessionPieceKind.King, view.Squares.Single(s => s.Position.ToString() == "G7").Piece!.Kind);
    }

    [Fact]
    public async Task AC08_TheSameOpeningTranscriptGivesIdenticalViewsInSeparateSessions()
    {
        string first = Ok(await manager.StartSessionAsync(default)).SessionId;
        string second = Ok(await manager.StartSessionAsync(default)).SessionId;

        foreach ((CheckersSessionSide side, string from, string to) in new[] { (CheckersSessionSide.Red, "C3", "D4"), (CheckersSessionSide.Black, "F6", "E5"), (CheckersSessionSide.Red, "A3", "B4"), (CheckersSessionSide.Red, "D4", "F6") })
        {
            var a = await Move(first, side, from, to);
            var b = await Move(second, side, from, to);
            Assert.Equal(a.Success, b.Success);
            Assert.Equal(Describe(a.Value!), Describe(b.Value!));
            Assert.Equal(a.ErrorsCollection.Select(e => e.Description), b.ErrorsCollection.Select(e => e.Description));
        }
    }

    [Fact]
    public async Task UnknownAndLeftSessionsAreReported()
    {
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        Assert.True((await manager.LeaveSessionAsync(id, default)).Success);

        var gone = await manager.GetViewAsync(id, default);
        var leaveAgain = await manager.LeaveSessionAsync(id, default);

        Assert.Equal(CheckersSessionReasonCodes.UnknownSession, Assert.Single(gone.ErrorsCollection).Code.Value);
        Assert.Null(gone.Value);
        Assert.False(leaveAgain.Success);
    }

    [Fact]
    public async Task CorruptStoredStateIsAFaultNotAnIllegalPosition()
    {
        GameStateRecord record = (await access.CreateAsync("checkers", "garbage", default)).Value!;

        var response = await manager.GetViewAsync(record.Key.Value, default);

        Assert.False(response.Success);
        Assert.Equal(CheckersSessionReasonCodes.StateInvalid, Assert.Single(response.FaultsCollection).Code.Value);
    }

    private Task<ComponentResponse<CheckersSessionView>> Move(string id, CheckersSessionSide side, string from, string to) =>
        manager.MoveAsync(id, side, new CheckersSessionPosition(from[0], from[1] - '0'), new CheckersSessionPosition(to[0], to[1] - '0'), default);

    private async Task<string> Seed(string pieces, CheckersSessionSide active, int quiet = 0)
    {
        char[] squares = [.. new string('.', 32)];
        foreach (string entry in pieces.Split(' '))
        {
            squares[((entry[1] - '1') * 4) + ((entry[0] - 'A') / 2)] = entry[3];
        }

        string snapshot = $"{new string(squares)}|I|{(active == CheckersSessionSide.Red ? 'R' : 'B')}|-|{quiet}";
        return (await access.CreateAsync("checkers", snapshot, default)).Value!.Key.Value;
    }

    private static string Describe(CheckersSessionView view) =>
        string.Join("|", view.Squares.Select(s => s.Name))
        + $"/{view.ActiveSide}/{view.Outcome}/{view.ChainFrom}/{view.Status}/"
        + string.Join(",", view.LegalMoves.Select(m => $"{m.From}{m.To}{m.IsCapture}"));

    private static T Ok<T>(ComponentResponse<T> response)
    {
        Assert.True(response.Success, string.Join("; ", response.ErrorsCollection.Select(e => e.Description)));
        return response.Value!;
    }
}
