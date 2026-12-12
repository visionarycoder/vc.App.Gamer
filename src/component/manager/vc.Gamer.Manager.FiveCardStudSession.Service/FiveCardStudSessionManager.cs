using vc.Gamer.Access.GameState.Contract;
using vc.Gamer.Engine.FiveCardStudRefereeing.Contract;
using vc.Gamer.Manager.FiveCardStudSession.Contract;
using vc.Gamer.Manager.FiveCardStudSession.Service.Internal;
using vc.Gamer.Util.Randomness.Contract;
using vc.Ifx.Component;
using vc.Ifx.Errors;

namespace vc.Gamer.Manager.FiveCardStudSession.Service;

public sealed class FiveCardStudSessionManager(IFiveCardStudRefereeingEngine engine, IGameStateAccess stateAccess, IRandomnessUtil randomness) : IFiveCardStudSessionManager
{
    private const string GameKey = "five-card-stud";

    public async Task<ComponentResponse<StudSessionView>> StartSessionAsync(CancellationToken cancellationToken)
    {
        ComponentResponse<StudState> dealt = Deal(StudState.NoGame);
        if (!dealt.Success)
        {
            return Failed(dealt.ErrorsCollection, dealt.FaultsCollection, null);
        }

        ComponentResponse<string> snapshot = engine.Snapshot(dealt.Value!);
        ComponentResponse<GameStateRecord> created = await stateAccess.CreateAsync(GameKey, snapshot.Value!, cancellationToken);
        return created.Success
            ? ViewResponse(created.Value!.Key.Value, dealt.Value!)
            : Failed(created.ErrorsCollection, created.FaultsCollection, null);
    }

    public async Task<ComponentResponse<StudSessionView>> ShowdownAsync(string sessionId, CancellationToken cancellationToken)
    {
        (GameStateRecord? record, StudState? state, ComponentResponse<StudSessionView>? failure) = await LoadAsync(sessionId, cancellationToken);
        return failure ?? await StoreAsync(record!, state!, engine.Showdown(state!), cancellationToken);
    }

    public async Task<ComponentResponse<StudSessionView>> GetViewAsync(string sessionId, CancellationToken cancellationToken)
    {
        (_, StudState? state, ComponentResponse<StudSessionView>? failure) = await LoadAsync(sessionId, cancellationToken);
        return failure ?? ViewResponse(sessionId, state!);
    }

    public async Task<ComponentResponse<StudSessionView>> StartAgainAsync(string sessionId, CancellationToken cancellationToken)
    {
        (GameStateRecord? record, StudState? state, ComponentResponse<StudSessionView>? failure) = await LoadAsync(sessionId, cancellationToken);
        return failure ?? await StoreAsync(record!, state!, Deal(state!), cancellationToken);
    }

    public async Task<ComponentResponse> LeaveSessionAsync(string sessionId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sessionId);

        ComponentResponse removed = await stateAccess.RemoveAsync(new SessionKey(sessionId), cancellationToken);
        return removed.Success ? removed : new ComponentResponse(false, UnknownSession());
    }

    private ComponentResponse<StudState> Deal(StudState current)
    {
        ComponentResponse<IReadOnlyList<int>> arrangement = randomness.CreatePermutation(StudDeck.Size);
        return arrangement.Success
            ? engine.Deal(current, arrangement.Value!)
            : new ComponentResponse<StudState>(false, null, ErrorCollection.Empty, new FaultCollection([new Fault(StudSessionReasonCodes.ArrangementUnavailable, "A deal could not be arranged.")]));
    }

    private async Task<ComponentResponse<StudSessionView>> StoreAsync(GameStateRecord record, StudState current, ComponentResponse<StudState> next, CancellationToken cancellationToken)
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
            ? new ErrorCollection([new Error(nameof(StudSessionReasonCodes.SessionChanged), new(StudSessionReasonCodes.SessionChanged), "The hand changed since it was shown. Check the hands and try again.", IsRecoverableError.Yes)])
            : replaced.ErrorsCollection;
        return Failed(errors, replaced.FaultsCollection, ViewResponse(record.Key.Value, current).Value);
    }

    private async Task<(GameStateRecord? Record, StudState? State, ComponentResponse<StudSessionView>? Failure)> LoadAsync(string sessionId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sessionId);

        ComponentResponse<GameStateRecord> read = await stateAccess.ReadAsync(new SessionKey(sessionId), cancellationToken);
        if (!read.Success)
        {
            return (null, null, Failed(UnknownSession(), FaultCollection.Empty, null));
        }

        ComponentResponse<StudState> restored = engine.Restore(read.Value!.Board);
        return restored.Success
            ? (read.Value, restored.Value, null)
            : (null, null, Failed(ErrorCollection.Empty, new FaultCollection([new Fault(StudSessionReasonCodes.StateInvalid, "The stored hand could not be restored.")]), null));
    }

    private ComponentResponse<StudSessionView> ViewResponse(string sessionId, StudState state)
    {
        ComponentResponse<StudView> view = engine.ViewOf(state);
        return view.Success
            ? new ComponentResponse<StudSessionView>(true, ViewMapper.ToSessionView(sessionId, view.Value!))
            : Failed(view.ErrorsCollection, view.FaultsCollection, null);
    }

    private static ComponentResponse<StudSessionView> Failed(ErrorCollection errors, FaultCollection faults, StudSessionView? view) =>
        new(false, view, errors, faults);

    private static ErrorCollection UnknownSession() =>
        new([new Error(nameof(StudSessionReasonCodes.UnknownSession), new(StudSessionReasonCodes.UnknownSession), "There is no such game session.", IsRecoverableError.No)]);
}
