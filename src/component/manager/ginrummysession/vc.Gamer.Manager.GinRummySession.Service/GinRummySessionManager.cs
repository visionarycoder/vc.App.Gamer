using vc.Gamer.Access.GameState.Contract;
using vc.Gamer.Engine.GinRummyRefereeing.Contract;
using vc.Gamer.Manager.GinRummySession.Contract;
using vc.Gamer.Manager.GinRummySession.Service.Internal;
using vc.Gamer.Util.Randomness.Contract;
using vc.Ifx.Component;
using vc.Ifx.Errors;

namespace vc.Gamer.Manager.GinRummySession.Service;

public sealed class GinRummySessionManager(IGinRummyRefereeingEngine engine, IGameStateAccess stateAccess, IRandomnessUtil randomness) : IGinRummySessionManager
{
    private const string GameKey = "gin-rummy";

    public async Task<ComponentResponse<GinSessionView>> StartSessionAsync(CancellationToken cancellationToken)
    {
        ComponentResponse<GinState> started = Deal(arrangement => engine.Start(GinState.NoGame, arrangement));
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

    public Task<ComponentResponse<GinSessionView>> RevealAsync(string sessionId, GinSessionPlayer player, CancellationToken cancellationToken) =>
        ApplyAsync(sessionId, GinMove.Reveal(ViewMapper.ToEngine(player)), cancellationToken);

    public Task<ComponentResponse<GinSessionView>> DrawAsync(string sessionId, GinSessionPlayer player, GinSessionDrawSource source, CancellationToken cancellationToken) =>
        ApplyAsync(sessionId, source == GinSessionDrawSource.Stock ? GinMove.DrawStock(ViewMapper.ToEngine(player)) : GinMove.DrawDiscard(ViewMapper.ToEngine(player)), cancellationToken);

    public Task<ComponentResponse<GinSessionView>> DiscardAsync(string sessionId, GinSessionPlayer player, int rank, GinSessionSuit suit, CancellationToken cancellationToken) =>
        ApplyAsync(sessionId, GinMove.Discard(ViewMapper.ToEngine(player), ViewMapper.ToEngine(rank, suit)), cancellationToken);

    public Task<ComponentResponse<GinSessionView>> KnockAsync(string sessionId, GinSessionPlayer player, int rank, GinSessionSuit suit, CancellationToken cancellationToken) =>
        ApplyAsync(sessionId, GinMove.Knock(ViewMapper.ToEngine(player), ViewMapper.ToEngine(rank, suit)), cancellationToken);

    public Task<ComponentResponse<GinSessionView>> GinAsync(string sessionId, GinSessionPlayer player, int rank, GinSessionSuit suit, CancellationToken cancellationToken) =>
        ApplyAsync(sessionId, GinMove.Gin(ViewMapper.ToEngine(player), ViewMapper.ToEngine(rank, suit)), cancellationToken);

    public async Task<ComponentResponse<GinSessionView>> GetViewAsync(string sessionId, CancellationToken cancellationToken)
    {
        (_, GinState? state, ComponentResponse<GinSessionView>? failure) = await LoadAsync(sessionId, cancellationToken);
        return failure ?? ViewResponse(sessionId, state!);
    }

    public async Task<ComponentResponse<GinSessionView>> NextHandAsync(string sessionId, CancellationToken cancellationToken)
    {
        (GameStateRecord? record, GinState? state, ComponentResponse<GinSessionView>? failure) = await LoadAsync(sessionId, cancellationToken);
        return failure ?? await StoreAsync(record!, state!, Deal(arrangement => engine.NextHand(state!, arrangement)), cancellationToken);
    }

    public async Task<ComponentResponse<GinSessionView>> StartAgainAsync(string sessionId, CancellationToken cancellationToken)
    {
        (GameStateRecord? record, GinState? state, ComponentResponse<GinSessionView>? failure) = await LoadAsync(sessionId, cancellationToken);
        return failure ?? await StoreAsync(record!, state!, Deal(arrangement => engine.Start(state!, arrangement)), cancellationToken);
    }

    public async Task<ComponentResponse> LeaveSessionAsync(string sessionId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sessionId);

        ComponentResponse removed = await stateAccess.RemoveAsync(new SessionKey(sessionId), cancellationToken);
        return removed.Success ? removed : new ComponentResponse(false, UnknownSession());
    }

    private async Task<ComponentResponse<GinSessionView>> ApplyAsync(string sessionId, GinMove move, CancellationToken cancellationToken)
    {
        (GameStateRecord? record, GinState? state, ComponentResponse<GinSessionView>? failure) = await LoadAsync(sessionId, cancellationToken);
        return failure ?? await StoreAsync(record!, state!, engine.Apply(state!, move), cancellationToken);
    }

    private ComponentResponse<GinState> Deal(Func<IReadOnlyList<int>, ComponentResponse<GinState>> deal)
    {
        ComponentResponse<IReadOnlyList<int>> arrangement = randomness.CreatePermutation(GinRules.DeckSize);
        return arrangement.Success
            ? deal(arrangement.Value!)
            : new ComponentResponse<GinState>(false, null, ErrorCollection.Empty, new FaultCollection([new Fault(GinSessionReasonCodes.ArrangementUnavailable, "A deal could not be arranged.")]));
    }

    private async Task<ComponentResponse<GinSessionView>> StoreAsync(GameStateRecord record, GinState current, ComponentResponse<GinState> next, CancellationToken cancellationToken)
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
            ? new ErrorCollection([new Error(nameof(GinSessionReasonCodes.SessionChanged), new(GinSessionReasonCodes.SessionChanged), "The game changed since it was shown. Check the table and try again.", IsRecoverableError.Yes)])
            : replaced.ErrorsCollection;
        return Failed(errors, replaced.FaultsCollection, ViewResponse(record.Key.Value, current).Value);
    }

    private async Task<(GameStateRecord? Record, GinState? State, ComponentResponse<GinSessionView>? Failure)> LoadAsync(string sessionId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sessionId);

        ComponentResponse<GameStateRecord> read = await stateAccess.ReadAsync(new SessionKey(sessionId), cancellationToken);
        if (!read.Success)
        {
            return (null, null, Failed(UnknownSession(), FaultCollection.Empty, null));
        }

        ComponentResponse<GinState> restored = engine.Restore(read.Value!.Board);
        return restored.Success
            ? (read.Value, restored.Value, null)
            : (null, null, Failed(ErrorCollection.Empty, new FaultCollection([new Fault(GinSessionReasonCodes.StateInvalid, "The stored game could not be restored.")]), null));
    }

    private ComponentResponse<GinSessionView> ViewResponse(string sessionId, GinState state)
    {
        ComponentResponse<GinView> view = engine.ViewOf(state);
        return view.Success
            ? new ComponentResponse<GinSessionView>(true, ViewMapper.ToSessionView(sessionId, view.Value!))
            : Failed(view.ErrorsCollection, view.FaultsCollection, null);
    }

    private static ComponentResponse<GinSessionView> Failed(ErrorCollection errors, FaultCollection faults, GinSessionView? view) =>
        new(false, view, errors, faults);

    private static ErrorCollection UnknownSession() =>
        new([new Error(nameof(GinSessionReasonCodes.UnknownSession), new(GinSessionReasonCodes.UnknownSession), "There is no such game session.", IsRecoverableError.No)]);
}
