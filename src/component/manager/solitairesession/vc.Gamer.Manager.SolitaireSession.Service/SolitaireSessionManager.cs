using vc.Gamer.Access.GameState.Contract;
using vc.Gamer.Engine.SolitaireRefereeing.Contract;
using vc.Gamer.Manager.SolitaireSession.Contract;
using vc.Gamer.Manager.SolitaireSession.Service.Internal;
using vc.Gamer.Util.Randomness.Contract;
using vc.Ifx.Component;
using vc.Ifx.Errors;

namespace vc.Gamer.Manager.SolitaireSession.Service;

public sealed class SolitaireSessionManager(ISolitaireRefereeingEngine engine, IGameStateAccess stateAccess, IRandomnessUtil randomness) : ISolitaireSessionManager
{
    private const string GameKey = "solitaire";

    public async Task<ComponentResponse<SolitaireSessionView>> StartSessionAsync(CancellationToken cancellationToken)
    {
        ComponentResponse<SolitaireState> started = Deal(SolitaireState.NoGame);
        if (!started.Success)
        {
            return Failed(started.ErrorsCollection, started.FaultsCollection, null);
        }

        ComponentResponse<string> snapshot = engine.Snapshot(started.Value!);
        ComponentResponse<GameStateRecord> created = await stateAccess.CreateAsync(GameKey, snapshot.Value!, cancellationToken);
        return created.Success
            ? ViewResponse(created.Value!.Key.Value, started.Value!)
            : Failed(created.ErrorsCollection, created.FaultsCollection, null);
    }

    public async Task<ComponentResponse<SolitaireSessionView>> DrawAsync(string sessionId, CancellationToken cancellationToken) =>
        await ApplyAsync(sessionId, SolitaireMove.Draw, cancellationToken);

    public async Task<ComponentResponse<SolitaireSessionView>> MoveCardsAsync(string sessionId, SolitaireSessionPile source, SolitaireSessionPile destination, int count, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);

        return await ApplyAsync(sessionId, SolitaireMove.Move(ViewMapper.ToEngine(source), ViewMapper.ToEngine(destination), count), cancellationToken);
    }

    public async Task<ComponentResponse<SolitaireSessionView>> GetViewAsync(string sessionId, CancellationToken cancellationToken)
    {
        (_, SolitaireState? state, ComponentResponse<SolitaireSessionView>? failure) = await LoadAsync(sessionId, cancellationToken);
        return failure ?? ViewResponse(sessionId, state!);
    }

    public async Task<ComponentResponse<SolitaireSessionView>> StartAgainAsync(string sessionId, CancellationToken cancellationToken)
    {
        (GameStateRecord? record, SolitaireState? state, ComponentResponse<SolitaireSessionView>? failure) = await LoadAsync(sessionId, cancellationToken);
        return failure ?? await StoreAsync(record!, state!, Deal(state!), cancellationToken);
    }

    public async Task<ComponentResponse> LeaveSessionAsync(string sessionId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sessionId);

        ComponentResponse removed = await stateAccess.RemoveAsync(new SessionKey(sessionId), cancellationToken);
        return removed.Success ? removed : new ComponentResponse(false, UnknownSession());
    }

    private async Task<ComponentResponse<SolitaireSessionView>> ApplyAsync(string sessionId, SolitaireMove move, CancellationToken cancellationToken)
    {
        (GameStateRecord? record, SolitaireState? state, ComponentResponse<SolitaireSessionView>? failure) = await LoadAsync(sessionId, cancellationToken);
        return failure ?? await StoreAsync(record!, state!, engine.Apply(state!, move), cancellationToken);
    }

    private ComponentResponse<SolitaireState> Deal(SolitaireState current)
    {
        ComponentResponse<IReadOnlyList<int>> arrangement = randomness.CreatePermutation(SolitaireDeck.Size);
        return arrangement.Success
            ? engine.Start(current, arrangement.Value!)
            : new ComponentResponse<SolitaireState>(false, null, ErrorCollection.Empty, new FaultCollection([new Fault(SolitaireSessionReasonCodes.ArrangementUnavailable, "A deal could not be arranged.")]));
    }

    private async Task<ComponentResponse<SolitaireSessionView>> StoreAsync(GameStateRecord record, SolitaireState current, ComponentResponse<SolitaireState> next, CancellationToken cancellationToken)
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
            ? new ErrorCollection([new Error(nameof(SolitaireSessionReasonCodes.SessionChanged), new(SolitaireSessionReasonCodes.SessionChanged), "The game changed since it was shown. Check the piles and try again.", IsRecoverableError.Yes)])
            : replaced.ErrorsCollection;
        return Failed(errors, replaced.FaultsCollection, ViewResponse(record.Key.Value, current).Value);
    }

    private async Task<(GameStateRecord? Record, SolitaireState? State, ComponentResponse<SolitaireSessionView>? Failure)> LoadAsync(string sessionId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sessionId);

        ComponentResponse<GameStateRecord> read = await stateAccess.ReadAsync(new SessionKey(sessionId), cancellationToken);
        if (!read.Success)
        {
            return (null, null, Failed(UnknownSession(), FaultCollection.Empty, null));
        }

        ComponentResponse<SolitaireState> restored = engine.Restore(read.Value!.Board);
        return restored.Success
            ? (read.Value, restored.Value, null)
            : (null, null, Failed(ErrorCollection.Empty, new FaultCollection([new Fault(SolitaireSessionReasonCodes.StateInvalid, "The stored game could not be restored.")]), null));
    }

    private ComponentResponse<SolitaireSessionView> ViewResponse(string sessionId, SolitaireState state)
    {
        ComponentResponse<SolitaireView> view = engine.ViewOf(state);
        return view.Success
            ? new ComponentResponse<SolitaireSessionView>(true, ViewMapper.ToSessionView(sessionId, view.Value!))
            : Failed(view.ErrorsCollection, view.FaultsCollection, null);
    }

    private static ComponentResponse<SolitaireSessionView> Failed(ErrorCollection errors, FaultCollection faults, SolitaireSessionView? view) =>
        new(false, view, errors, faults);

    private static ErrorCollection UnknownSession() =>
        new([new Error(nameof(SolitaireSessionReasonCodes.UnknownSession), new(SolitaireSessionReasonCodes.UnknownSession), "There is no such game session.", IsRecoverableError.No)]);
}
