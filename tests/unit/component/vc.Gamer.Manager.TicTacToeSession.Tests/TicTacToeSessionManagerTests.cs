using vc.Gamer.Access.GameState.Service;
using vc.Gamer.Engine.TicTacToeRefereeing.Service;
using vc.Gamer.Manager.TicTacToeSession.Contract;
using vc.Gamer.Manager.TicTacToeSession.Service;
using vc.Ifx.Component;

namespace vc.Gamer.Manager.TicTacToeSession.Tests;

public sealed class TicTacToeSessionManagerTests
{
    private readonly TicTacToeSessionManager manager = new(new TicTacToeRefereeingEngine(), new GameStateAccess());

    [Fact]
    public async Task StartGivesAnEmptyBoardWithXToMove()
    {
        SessionView view = Ok(await manager.StartSessionAsync(default));

        Assert.Equal(9, view.Cells.Count);
        Assert.All(view.Cells, cell => Assert.Null(cell.Mark));
        Assert.Equal(SessionMark.X, view.ActiveMark);
        Assert.Null(view.Outcome);
    }

    [Fact]
    public async Task MovesAreRememberedBetweenCalls()
    {
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        await manager.PlaceMarkAsync(id, SessionMark.X, new SessionPosition('A', 1), default);

        SessionView view = Ok(await manager.GetViewAsync(id, default));

        Assert.Equal(SessionMark.X, view.Cells[0].Mark);
        Assert.Equal(SessionMark.O, view.ActiveMark);
    }

    [Fact]
    public async Task RejectedMoveReturnsTheUnchangedViewWithTheReason()
    {
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        await manager.PlaceMarkAsync(id, SessionMark.X, new SessionPosition('A', 1), default);

        var occupied = await manager.PlaceMarkAsync(id, SessionMark.O, new SessionPosition('A', 1), default);
        var wrong = await manager.PlaceMarkAsync(id, SessionMark.X, new SessionPosition('B', 1), default);
        var outside = await manager.PlaceMarkAsync(id, SessionMark.O, new SessionPosition('D', 1), default);

        Assert.Equal(SessionReasonCodes.CellOccupied, Assert.Single(occupied.ErrorsCollection).Code.Value);
        Assert.Equal(SessionReasonCodes.WrongTurn, Assert.Single(wrong.ErrorsCollection).Code.Value);
        Assert.Equal(SessionReasonCodes.OutsideBoard, Assert.Single(outside.ErrorsCollection).Code.Value);
        Assert.All(new[] { occupied, wrong, outside }, r => Assert.Equal(SessionMark.O, r.Value!.ActiveMark));
    }

    [Fact]
    public async Task StartAgainIsRejectedMidGameAndAllowedAfterAWin()
    {
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        var early = await manager.StartAgainAsync(id, default);
        Assert.Equal(SessionReasonCodes.GameInProgress, Assert.Single(early.ErrorsCollection).Code.Value);

        foreach (string cell in new[] { "A1", "A2", "B1", "B2", "C1" })
        {
            SessionView current = Ok(await manager.GetViewAsync(id, default));
            Ok(await manager.PlaceMarkAsync(id, current.ActiveMark!.Value, new SessionPosition(cell[0], cell[1] - '0'), default));
        }

        SessionView won = Ok(await manager.GetViewAsync(id, default));
        Assert.Equal(SessionMark.X, won.Outcome!.Winner);
        var afterWin = await manager.PlaceMarkAsync(id, SessionMark.O, new SessionPosition('C', 3), default);
        Assert.Equal(SessionReasonCodes.NoActiveGame, Assert.Single(afterWin.ErrorsCollection).Code.Value);

        SessionView fresh = Ok(await manager.StartAgainAsync(id, default));
        Assert.All(fresh.Cells, cell => Assert.Null(cell.Mark));
        Assert.Null(fresh.Outcome);
    }

    [Fact]
    public async Task UnknownAndLeftSessionsAreReportedWithoutAView()
    {
        var unknown = await manager.GetViewAsync("nope", default);
        Assert.Equal(SessionReasonCodes.UnknownSession, Assert.Single(unknown.ErrorsCollection).Code.Value);
        Assert.Null(unknown.Value);

        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        Assert.True((await manager.LeaveSessionAsync(id, default)).Success);
        Assert.False((await manager.GetViewAsync(id, default)).Success);
    }

    private static T Ok<T>(ComponentResponse<T> response)
    {
        Assert.True(response.Success, string.Join("; ", response.ErrorsCollection.Select(e => e.Description)));
        return response.Value!;
    }
}
