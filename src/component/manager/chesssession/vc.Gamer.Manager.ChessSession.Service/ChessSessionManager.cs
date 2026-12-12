using vc.Gamer.Access.GameState.Contract;
using vc.Gamer.Engine.ChessRefereeing.Contract;
using vc.Gamer.Manager.ChessSession.Contract;
using vc.Gamer.Manager.ChessSession.Service.Internal;
using vc.Ifx.Component;
using vc.Ifx.Errors;

namespace vc.Gamer.Manager.ChessSession.Service;

public sealed class ChessSessionManager(IChessRefereeingEngine engine, IGameStateAccess stateAccess) : IChessSessionManager
{
    private const string GameKey = "chess";

    public async Task<ComponentResponse<SessionView>> StartSessionAsync(CancellationToken cancellationToken)
    {
        ComponentResponse<ChessState> started = engine.Start(ChessState.NoGame);
        ComponentResponse<string> snapshot = engine.Snapshot(started.Value!);
        ComponentResponse<GameStateRecord> created = await stateAccess.CreateAsync(GameKey, snapshot.Value!, cancellationToken);
        return created.Success
            ? ViewResponse(created.Value!.Key.Value, started.Value!)
            : Failed(created.ErrorsCollection, created.FaultsCollection, null);
    }

    public async Task<ComponentResponse<SessionView>> MovePieceAsync(string sessionId, SessionSide side, SessionSquare from, SessionSquare to, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);

        (GameStateRecord? record, ChessState? state, ComponentResponse<SessionView>? failure) = await LoadAsync(sessionId, cancellationToken);
        if (failure is not null)
        {
            return failure;
        }

        ComponentResponse<ChessState> applied = engine.Apply(state!, new ChessMove(ViewMapper.ToEngine(side), ViewMapper.ToEngine(from), ViewMapper.ToEngine(to)));
        return await StoreAsync(record!, state!, applied, cancellationToken);
    }

    public async Task<ComponentResponse<SessionView>> GetViewAsync(string sessionId, CancellationToken cancellationToken)
    {
        (_, ChessState? state, ComponentResponse<SessionView>? failure) = await LoadAsync(sessionId, cancellationToken);
        return failure ?? ViewResponse(sessionId, state!);
    }

    public async Task<ComponentResponse<SessionView>> StartAgainAsync(string sessionId, CancellationToken cancellationToken)
    {
        (GameStateRecord? record, ChessState? state, ComponentResponse<SessionView>? failure) = await LoadAsync(sessionId, cancellationToken);
        if (failure is not null)
        {
            return failure;
        }

        return await StoreAsync(record!, state!, engine.Start(state!), cancellationToken);
    }

    public async Task<ComponentResponse> LeaveSessionAsync(string sessionId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sessionId);

        ComponentResponse removed = await stateAccess.RemoveAsync(new SessionKey(sessionId), cancellationToken);
        return removed.Success ? removed : new ComponentResponse(false, UnknownSession());
    }

    private async Task<ComponentResponse<SessionView>> StoreAsync(GameStateRecord record, ChessState current, ComponentResponse<ChessState> next, CancellationToken cancellationToken)
    {
        if (!next.Success)
        {
            return Failed(next.ErrorsCollection, next.FaultsCollection, ViewResponse(record.Key.Value, current).Value);
        }

        ComponentResponse<string> snapshot = engine.Snapshot(next.Value!);
        ComponentResponse<GameStateRecord> replaced = await stateAccess.ReplaceAsync(record.Key, snapshot.Value!, record.Revision, cancellationToken);
        if (replaced.Success)
        {
            return ViewResponse(record.Key.Value, next.Value!);
        }

        ErrorCollection errors = replaced.ErrorsCollection.Any(error => error.Code.Value == GameStateReasonCodes.StaleRevision)
            ? new ErrorCollection([new Error(nameof(SessionReasonCodes.SessionChanged), new(SessionReasonCodes.SessionChanged), "The game changed since it was shown. Check the board and try again.", IsRecoverableError.Yes)])
            : replaced.ErrorsCollection;
        return Failed(errors, replaced.FaultsCollection, ViewResponse(record.Key.Value, current).Value);
    }

    private async Task<(GameStateRecord? Record, ChessState? State, ComponentResponse<SessionView>? Failure)> LoadAsync(string sessionId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sessionId);

        ComponentResponse<GameStateRecord> read = await stateAccess.ReadAsync(new SessionKey(sessionId), cancellationToken);
        if (!read.Success)
        {
            return (null, null, Failed(UnknownSession(), FaultCollection.Empty, null));
        }

        ComponentResponse<ChessState> restored = engine.Restore(read.Value!.Board);
        return restored.Success
            ? (read.Value, restored.Value, null)
            : (null, null, Failed(ErrorCollection.Empty, new FaultCollection([new Fault(SessionReasonCodes.StateInvalid, "The stored game could not be restored.")]), null));
    }

    private ComponentResponse<SessionView> ViewResponse(string sessionId, ChessState state)
    {
        ComponentResponse<ChessView> view = engine.ViewOf(state);
        return view.Success
            ? new ComponentResponse<SessionView>(true, ViewMapper.ToSessionView(sessionId, view.Value!))
            : Failed(view.ErrorsCollection, view.FaultsCollection, null);
    }

    private static ComponentResponse<SessionView> Failed(ErrorCollection errors, FaultCollection faults, SessionView? view) =>
        new(false, view, errors, faults);

    private static ErrorCollection UnknownSession() =>
        new([new Error(nameof(SessionReasonCodes.UnknownSession), new(SessionReasonCodes.UnknownSession), "There is no such game session.", IsRecoverableError.No)]);
}
