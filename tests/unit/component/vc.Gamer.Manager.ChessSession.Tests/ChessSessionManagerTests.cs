using vc.Gamer.Access.GameState.Service;
using vc.Gamer.Engine.ChessRefereeing.Service;
using vc.Gamer.Manager.ChessSession.Contract;
using vc.Gamer.Manager.ChessSession.Service;
using vc.Ifx.Component;

namespace vc.Gamer.Manager.ChessSession.Tests;

public sealed class ChessSessionManagerTests
{
    private readonly ChessSessionManager manager = new(new ChessRefereeingEngine(), new GameStateAccess());

    [Fact]
    public async Task StartGivesTheStandardPositionWithWhiteToMove()
    {
        SessionView view = Ok(await manager.StartSessionAsync(default));

        Assert.Equal(64, view.Cells.Count);
        Assert.Equal(32, view.Cells.Count(cell => cell.Piece is not null));
        Assert.Equal("A8, black rook", view.Cells[0].Name);
        Assert.Equal(SessionSide.White, view.ActiveSide);
        Assert.Null(view.Outcome);
        Assert.False(view.InCheck);
        Assert.Equal("White to move.", view.Status);
    }

    [Fact]
    public async Task MovesAreRememberedBetweenCalls()
    {
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        await Move(id, SessionSide.White, "E2", "E4");

        SessionView view = Ok(await manager.GetViewAsync(id, default));

        Assert.Equal(new SessionPiece(SessionSide.White, SessionPieceKind.Pawn), Cell(view, "E4").Piece);
        Assert.Null(Cell(view, "E2").Piece);
        Assert.Equal(SessionSide.Black, view.ActiveSide);
    }

    [Fact]
    public async Task RejectedMoveReturnsTheUnchangedViewWithTheReason()
    {
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        await Move(id, SessionSide.White, "E2", "E4");

        var wrongSide = await Move(id, SessionSide.White, "D2", "D4");
        var notYours = await Move(id, SessionSide.Black, "D2", "D4");
        var illegal = await Move(id, SessionSide.Black, "D7", "D4");
        var outside = await Move(id, SessionSide.Black, "D7", "D9");

        Assert.Equal(SessionReasonCodes.WrongSide, Assert.Single(wrongSide.ErrorsCollection).Code.Value);
        Assert.Equal(SessionReasonCodes.NotYourPiece, Assert.Single(notYours.ErrorsCollection).Code.Value);
        Assert.Equal(SessionReasonCodes.IllegalMove, Assert.Single(illegal.ErrorsCollection).Code.Value);
        Assert.Equal(SessionReasonCodes.OutsideBoard, Assert.Single(outside.ErrorsCollection).Code.Value);
        Assert.All(new[] { wrongSide, notYours, illegal, outside }, r =>
        {
            Assert.Equal(SessionSide.Black, r.Value!.ActiveSide);
            Assert.NotNull(Cell(r.Value, "E4").Piece);
        });
    }

    [Fact]
    public async Task FoolsMateEndsTheGameAndStartAgainGivesAFreshBoard()
    {
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        Assert.Equal(SessionReasonCodes.GameInProgress, Assert.Single((await manager.StartAgainAsync(id, default)).ErrorsCollection).Code.Value);

        SessionView last = null!;
        foreach ((SessionSide side, string from, string to) in new[] { (SessionSide.White, "F2", "F3"), (SessionSide.Black, "E7", "E5"), (SessionSide.White, "G2", "G4"), (SessionSide.Black, "D8", "H4") })
        {
            last = Ok(await Move(id, side, from, to));
        }

        Assert.Equal(new SessionOutcome(SessionOutcomeKind.Checkmate, SessionSide.Black), last.Outcome);
        Assert.True(last.InCheck);
        Assert.Equal("E1", last.CheckedKing!.ToString());
        Assert.Equal(SessionReasonCodes.NoActiveGame, Assert.Single((await Move(id, SessionSide.White, "A2", "A3")).ErrorsCollection).Code.Value);

        SessionView fresh = Ok(await manager.StartAgainAsync(id, default));
        Assert.Equal(SessionSide.White, fresh.ActiveSide);
        Assert.Null(fresh.Outcome);
    }

    [Fact]
    public async Task RepetitionHistoryIsKeptBetweenMovesSoTheThirdOccurrenceDraws()
    {
        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        (SessionSide, string, string)[] cycle = [(SessionSide.White, "G1", "F3"), (SessionSide.Black, "G8", "F6"), (SessionSide.White, "F3", "G1"), (SessionSide.Black, "F6", "G8")];

        SessionView last = null!;
        for (int round = 0; round < 2; round++)
        {
            foreach ((SessionSide side, string from, string to) in cycle)
            {
                last = Ok(await Move(id, side, from, to));
            }
        }

        Assert.Equal(SessionOutcomeKind.ThreefoldRepetition, last.Outcome!.Kind);
        Assert.Null(last.Outcome.Winner);
        Assert.Null(last.ActiveSide);
    }

    [Fact]
    public async Task UnknownAndLeftSessionsAreReportedAndNothingIsKept()
    {
        var unknown = await manager.GetViewAsync("nope", default);
        Assert.Equal(SessionReasonCodes.UnknownSession, Assert.Single(unknown.ErrorsCollection).Code.Value);
        Assert.Null(unknown.Value);

        string id = Ok(await manager.StartSessionAsync(default)).SessionId;
        Assert.True((await manager.LeaveSessionAsync(id, default)).Success);
        Assert.False((await manager.GetViewAsync(id, default)).Success);
        Assert.False((await manager.LeaveSessionAsync(id, default)).Success);
    }

    private Task<ComponentResponse<SessionView>> Move(string id, SessionSide side, string from, string to) =>
        manager.MovePieceAsync(id, side, new SessionSquare(from[0], from[1] - '0'), new SessionSquare(to[0], to[1] - '0'), default);

    private static SessionCell Cell(SessionView view, string square) => view.Cells.Single(cell => cell.Square.ToString() == square);

    private static SessionView Ok(ComponentResponse<SessionView> response)
    {
        Assert.True(response.Success, string.Join("; ", response.ErrorsCollection.Select(error => error.Code.Value)));
        return response.Value!;
    }
}
