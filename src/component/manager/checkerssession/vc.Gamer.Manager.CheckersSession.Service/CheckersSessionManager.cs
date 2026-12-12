using vc.Gamer.Access.GameState.Contract;
using vc.Gamer.Engine.CheckersRefereeing.Contract;
using vc.Gamer.Manager.CheckersSession.Contract;
using vc.Gamer.Manager.CheckersSession.Service.Internal;
using vc.Ifx.Component;
using vc.Ifx.Errors;

namespace vc.Gamer.Manager.CheckersSession.Service;

public sealed class CheckersSessionManager(ICheckersRefereeingEngine engine, IGameStateAccess stateAccess) : ICheckersSessionManager
{
    private const string GameKey = "checkers";

    public async Task<ComponentResponse<CheckersSessionView>> StartSessionAsync(CancellationToken cancellationToken)
    {
        ComponentResponse<CheckersState> started = engine.Start(CheckersState.NoGame);
        ComponentResponse<string> snapshot = engine.Snapshot(started.Value!);
        ComponentResponse<GameStateRecord> created = await stateAccess.CreateAsync(GameKey, snapshot.Value!, cancellationToken);
        return created.Success
            ? ViewResponse(created.Value!.Key.Value, started.Value!)
            : Failed(created.ErrorsCollection, created.FaultsCollection, null);
    }

    public async Task<ComponentResponse<CheckersSessionView>> MoveAsync(string sessionId, CheckersSessionSide side, CheckersSessionPosition from, CheckersSessionPosition to, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);

        (GameStateRecord? record, CheckersState? state, ComponentResponse<CheckersSessionView>? failure) = await LoadAsync(sessionId, cancellationToken);
        if (failure is not null)
        {
            return failure;
        }

        ComponentResponse<CheckersState> applied = engine.Apply(state!, new CheckersMove(ViewMapper.ToEngine(side), ViewMapper.ToEngine(from), ViewMapper.ToEngine(to)));
        return await StoreAsync(record!, state!, applied, cancellationToken);
    }

    public async Task<ComponentResponse<CheckersSessionView>> GetViewAsync(string sessionId, CancellationToken cancellationToken)
    {
        (_, CheckersState? state, ComponentResponse<CheckersSessionView>? failure) = await LoadAsync(sessionId, cancellationToken);
        return failure ?? ViewResponse(sessionId, state!);
    }

    public async Task<ComponentResponse<CheckersSessionView>> StartAgainAsync(string sessionId, CancellationToken cancellationToken)
    {
        (GameStateRecord? record, CheckersState? state, ComponentResponse<CheckersSessionView>? failure) = await LoadAsync(sessionId, cancellationToken);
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

    private async Task<ComponentResponse<CheckersSessionView>> StoreAsync(GameStateRecord record, CheckersState current, ComponentResponse<CheckersState> next, CancellationToken cancellationToken)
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
            ? new ErrorCollection([new Error(nameof(CheckersSessionReasonCodes.SessionChanged), new(CheckersSessionReasonCodes.SessionChanged), "The game changed since it was shown. Check the board and try again.", IsRecoverableError.Yes)])
            : replaced.ErrorsCollection;
        return Failed(errors, replaced.FaultsCollection, ViewResponse(record.Key.Value, current).Value);
    }

    private async Task<(GameStateRecord? Record, CheckersState? State, ComponentResponse<CheckersSessionView>? Failure)> LoadAsync(string sessionId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sessionId);

        ComponentResponse<GameStateRecord> read = await stateAccess.ReadAsync(new SessionKey(sessionId), cancellationToken);
        if (!read.Success)
        {
            return (null, null, Failed(UnknownSession(), FaultCollection.Empty, null));
        }

        ComponentResponse<CheckersState> restored = engine.Restore(read.Value!.Board);
        return restored.Success
            ? (read.Value, restored.Value, null)
            : (null, null, Failed(ErrorCollection.Empty, new FaultCollection([new Fault(CheckersSessionReasonCodes.StateInvalid, "The stored game could not be restored.")]), null));
    }

    private ComponentResponse<CheckersSessionView> ViewResponse(string sessionId, CheckersState state)
    {
        ComponentResponse<CheckersView> view = engine.ViewOf(state);
        return view.Success
            ? new ComponentResponse<CheckersSessionView>(true, ViewMapper.ToSessionView(sessionId, view.Value!))
            : Failed(view.ErrorsCollection, view.FaultsCollection, null);
    }

    private static ComponentResponse<CheckersSessionView> Failed(ErrorCollection errors, FaultCollection faults, CheckersSessionView? view) =>
        new(false, view, errors, faults);

    private static ErrorCollection UnknownSession() =>
        new([new Error(nameof(CheckersSessionReasonCodes.UnknownSession), new(CheckersSessionReasonCodes.UnknownSession), "There is no such game session.", IsRecoverableError.No)]);
}
