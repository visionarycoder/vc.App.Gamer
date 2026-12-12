using vc.Gamer.Access.GameState.Service;
using vc.Gamer.Manager.GameSession.Contract;
using vc.Ifx.Component;

namespace vc.Gamer.Manager.GameSession.Tests;

public sealed class ChessSessionManagerTests
{
    private readonly ChessSessions manager = TestManagers.Create(new GameStateAccess()).Chess();

    [Fact]
    public async Task StartGivesTheStandardPositionWithWhiteToMove()
    {
        ChessSessionView view = Ok(await manager.StartSessionAsync(default));

        Assert.Equal(64, view.Cells.Count);
        Assert.Equal(32, view.Cells.Count(cell => cell.Piece is not null));
        Assert.Equal("A8, black rook", view.Cells[0].Name);
        Assert.Equal(ChessSessionSide.White, view.ActiveSide);
        Assert.Null(view.Outcome);
        Assert.False(view.InCheck);
        Assert.Equal("White to move.", view.Status);
    }

    [Fact]
    public async Task MovesAreRememberedBetweenCalls()
    {
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        await Move(id, ChessSessionSide.White, "E2", "E4");

        ChessSessionView view = Ok(await manager.GetViewAsync(id, default));

        Assert.Equal(new ChessSessionPiece(ChessSessionSide.White, ChessSessionPieceKind.Pawn), Cell(view, "E4").Piece);
        Assert.Null(Cell(view, "E2").Piece);
        Assert.Equal(ChessSessionSide.Black, view.ActiveSide);
    }

    [Fact]
    public async Task RejectedMoveReturnsTheUnchangedViewWithTheReason()
    {
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        await Move(id, ChessSessionSide.White, "E2", "E4");

        var wrongSide = await Move(id, ChessSessionSide.White, "D2", "D4");
        var notYours = await Move(id, ChessSessionSide.Black, "D2", "D4");
        var illegal = await Move(id, ChessSessionSide.Black, "D7", "D4");
        var outside = await Move(id, ChessSessionSide.Black, "D7", "D9");

        Assert.Equal(ChessSessionReasonCodes.WrongSide, Assert.Single(wrongSide.ErrorsCollection).Code.Value);
        Assert.Equal(ChessSessionReasonCodes.NotYourPiece, Assert.Single(notYours.ErrorsCollection).Code.Value);
        Assert.Equal(ChessSessionReasonCodes.IllegalMove, Assert.Single(illegal.ErrorsCollection).Code.Value);
        Assert.Equal(ChessSessionReasonCodes.OutsideBoard, Assert.Single(outside.ErrorsCollection).Code.Value);
        Assert.All(new[] { wrongSide, notYours, illegal, outside }, r =>
        {
            Assert.Equal(ChessSessionSide.Black, r.Value!.ActiveSide);
            Assert.NotNull(Cell(r.Value, "E4").Piece);
        });
    }

    [Fact]
    public async Task FoolsMateEndsTheGameAndStartAgainGivesAFreshBoard()
    {
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        Assert.Equal(ChessSessionReasonCodes.GameInProgress, Assert.Single((await manager.StartAgainAsync(id, default)).ErrorsCollection).Code.Value);

        ChessSessionView last = null!;
        foreach ((ChessSessionSide side, string from, string to) in new[] { (ChessSessionSide.White, "F2", "F3"), (ChessSessionSide.Black, "E7", "E5"), (ChessSessionSide.White, "G2", "G4"), (ChessSessionSide.Black, "D8", "H4") })
        {
            last = Ok(await Move(id, side, from, to));
        }

        Assert.Equal(new ChessSessionOutcome(ChessSessionOutcomeKind.Checkmate, ChessSessionSide.Black), last.Outcome);
        Assert.True(last.InCheck);
        Assert.Equal("E1", last.CheckedKing!.ToString());
        Assert.Equal(ChessSessionReasonCodes.NoActiveGame, Assert.Single((await Move(id, ChessSessionSide.White, "A2", "A3")).ErrorsCollection).Code.Value);

        ChessSessionView fresh = Ok(await manager.StartAgainAsync(id, default));
        Assert.Equal(ChessSessionSide.White, fresh.ActiveSide);
        Assert.Null(fresh.Outcome);
    }

    [Fact]
    public async Task RepetitionHistoryIsKeptBetweenMovesSoTheThirdOccurrenceDraws()
    {
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        (ChessSessionSide, string, string)[] cycle = [(ChessSessionSide.White, "G1", "F3"), (ChessSessionSide.Black, "G8", "F6"), (ChessSessionSide.White, "F3", "G1"), (ChessSessionSide.Black, "F6", "G8")];

        ChessSessionView last = null!;
        for (int round = 0; round < 2; round++)
        {
            foreach ((ChessSessionSide side, string from, string to) in cycle)
            {
                last = Ok(await Move(id, side, from, to));
            }
        }

        Assert.Equal(ChessSessionOutcomeKind.ThreefoldRepetition, last.Outcome!.Kind);
        Assert.Null(last.Outcome.Winner);
        Assert.Null(last.ActiveSide);
    }

    [Fact]
    public async Task UnknownAndLeftSessionsAreReportedAndNothingIsKept()
    {
        var unknown = await manager.GetViewAsync("nope", default);
        Assert.Equal(ChessSessionReasonCodes.UnknownSession, Assert.Single(unknown.ErrorsCollection).Code.Value);
        Assert.Null(unknown.Value);

        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        Assert.True((await manager.LeaveSessionAsync(id, default)).Success);
        Assert.False((await manager.GetViewAsync(id, default)).Success);
        Assert.False((await manager.LeaveSessionAsync(id, default)).Success);
    }

    private Task<ComponentResponse<ChessSessionView>> Move(string id, ChessSessionSide side, string from, string to) =>
        manager.MovePieceAsync(id, side, new ChessSessionSquare(from[0], from[1] - '0'), new ChessSessionSquare(to[0], to[1] - '0'), default);

    private static ChessSessionCell Cell(ChessSessionView view, string square) => view.Cells.Single(cell => cell.Square.ToString() == square);

    private static ChessSessionView Ok(ComponentResponse<ChessSessionView> response)
    {
        Assert.True(response.Success, string.Join("; ", response.ErrorsCollection.Select(error => error.Code.Value)));
        return response.Value!;
    }
}
