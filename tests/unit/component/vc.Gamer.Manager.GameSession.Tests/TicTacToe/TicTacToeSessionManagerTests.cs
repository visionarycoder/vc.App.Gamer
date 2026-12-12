using vc.Gamer.Access.GameState.Service;
using vc.Gamer.Manager.GameSession.Contract;
using vc.Ifx.Component;

namespace vc.Gamer.Manager.GameSession.Tests;

public sealed class TicTacToeSessionManagerTests
{
    private readonly TicTacToeSessions manager = TestManagers.Create(new GameStateAccess()).TicTacToe();

    [Fact]
    public async Task StartGivesAnEmptyBoardWithXToMove()
    {
        TicTacToeSessionView view = Ok(await manager.StartSessionAsync(default));

        Assert.Equal(9, view.Cells.Count);
        Assert.All(view.Cells, cell => Assert.Null(cell.Mark));
        Assert.Equal(TicTacToeSessionMark.X, view.ActiveMark);
        Assert.Null(view.Outcome);
    }

    [Fact]
    public async Task MovesAreRememberedBetweenCalls()
    {
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        await manager.PlaceMarkAsync(id, TicTacToeSessionMark.X, new TicTacToeSessionPosition('A', 1), default);

        TicTacToeSessionView view = Ok(await manager.GetViewAsync(id, default));

        Assert.Equal(TicTacToeSessionMark.X, view.Cells[0].Mark);
        Assert.Equal(TicTacToeSessionMark.O, view.ActiveMark);
    }

    [Fact]
    public async Task RejectedMoveReturnsTheUnchangedViewWithTheReason()
    {
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        await manager.PlaceMarkAsync(id, TicTacToeSessionMark.X, new TicTacToeSessionPosition('A', 1), default);

        var occupied = await manager.PlaceMarkAsync(id, TicTacToeSessionMark.O, new TicTacToeSessionPosition('A', 1), default);
        var wrong = await manager.PlaceMarkAsync(id, TicTacToeSessionMark.X, new TicTacToeSessionPosition('B', 1), default);
        var outside = await manager.PlaceMarkAsync(id, TicTacToeSessionMark.O, new TicTacToeSessionPosition('D', 1), default);

        Assert.Equal(TicTacToeSessionReasonCodes.CellOccupied, Assert.Single(occupied.ErrorsCollection).Code.Value);
        Assert.Equal(TicTacToeSessionReasonCodes.WrongTurn, Assert.Single(wrong.ErrorsCollection).Code.Value);
        Assert.Equal(TicTacToeSessionReasonCodes.OutsideBoard, Assert.Single(outside.ErrorsCollection).Code.Value);
        Assert.All(new[] { occupied, wrong, outside }, r => Assert.Equal(TicTacToeSessionMark.O, r.Value!.ActiveMark));
    }

    [Fact]
    public async Task StartAgainIsRejectedMidGameAndAllowedAfterAWin()
    {
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        var early = await manager.StartAgainAsync(id, default);
        Assert.Equal(TicTacToeSessionReasonCodes.GameInProgress, Assert.Single(early.ErrorsCollection).Code.Value);

        foreach (string cell in new[] { "A1", "A2", "B1", "B2", "C1" })
        {
            TicTacToeSessionView current = Ok(await manager.GetViewAsync(id, default));
            Ok(await manager.PlaceMarkAsync(id, current.ActiveMark!.Value, new TicTacToeSessionPosition(cell[0], cell[1] - '0'), default));
        }

        TicTacToeSessionView won = Ok(await manager.GetViewAsync(id, default));
        Assert.Equal(TicTacToeSessionMark.X, won.Outcome!.Winner);
        var afterWin = await manager.PlaceMarkAsync(id, TicTacToeSessionMark.O, new TicTacToeSessionPosition('C', 3), default);
        Assert.Equal(TicTacToeSessionReasonCodes.NoActiveGame, Assert.Single(afterWin.ErrorsCollection).Code.Value);

        TicTacToeSessionView fresh = Ok(await manager.StartAgainAsync(id, default));
        Assert.All(fresh.Cells, cell => Assert.Null(cell.Mark));
        Assert.Null(fresh.Outcome);
    }

    [Fact]
    public async Task UnknownAndLeftSessionsAreReportedWithoutAView()
    {
        var unknown = await manager.GetViewAsync("nope", default);
        Assert.Equal(TicTacToeSessionReasonCodes.UnknownSession, Assert.Single(unknown.ErrorsCollection).Code.Value);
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
