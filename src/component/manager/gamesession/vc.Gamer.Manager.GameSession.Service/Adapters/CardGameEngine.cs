using vc.Gamer.Manager.GameSession.Contract;
using vc.Gamer.Util.Randomness.Contract;
using vc.Ifx.Component;
using vc.Ifx.Errors;

namespace vc.Gamer.Manager.GameSession.Service.Adapters;

/// <summary>
/// Shared plumbing for card-game engines: restores the snapshot, shuffles with the randomness utility when a deal is needed,
/// runs the game's own rules, and snapshots the result. Each game keeps its rules in its own namespace.
/// </summary>
internal abstract class CardGameEngine<TState>(IRandomnessUtil randomness) : IGameEngine
{
    public const string FamilyKey = "card-games";

    public abstract string GameKey { get; }

    public string Family => FamilyKey;

    protected abstract TState NoGame { get; }

    protected abstract ComponentResponse<TState> Restore(string snapshot);

    protected abstract ComponentResponse<string> Snapshot(TState state);

    protected abstract ComponentResponse<TState> StartGame(TState current);

    protected abstract ComponentResponse<TState> Play(TState state, GameAction action);

    protected abstract ComponentResponse<IReadOnlyList<GameAction>> LegalActionsOf(TState state);

    protected abstract ComponentResponse<GameSessionView> Describe(string sessionId, TState state);

    public ComponentResponse<string> Start(string? snapshot)
    {
        TState current = NoGame;
        if (snapshot is not null)
        {
            ComponentResponse<TState> restored = Restore(snapshot);
            if (!restored.Success)
            {
                return StateInvalid<string>();
            }

            current = restored.Value!;
        }

        return Persist(StartGame(current));
    }

    public ComponentResponse<string> Apply(string snapshot, GameAction action)
    {
        ArgumentNullException.ThrowIfNull(action);
        ComponentResponse<TState> restored = Restore(snapshot);
        return restored.Success ? Persist(Play(restored.Value!, action)) : StateInvalid<string>();
    }

    public ComponentResponse<IReadOnlyList<GameAction>> LegalActions(string snapshot)
    {
        ComponentResponse<TState> restored = Restore(snapshot);
        return restored.Success ? LegalActionsOf(restored.Value!) : StateInvalid<IReadOnlyList<GameAction>>();
    }

    public ComponentResponse Check(string snapshot, GameAction action)
    {
        ArgumentNullException.ThrowIfNull(action);
        ComponentResponse<TState> restored = Restore(snapshot);
        if (!restored.Success)
        {
            return StateInvalid<string>();
        }

        ComponentResponse<TState> played = Play(restored.Value!, action);
        return new ComponentResponse(played.Success, played.ErrorsCollection, played.FaultsCollection);
    }

    protected static ComponentResponse<IReadOnlyList<GameAction>> Actions<TAction>(ComponentResponse<IReadOnlyList<TAction>> moves, Func<TAction, GameAction> toAction)
    {
        return moves.Success
            ? new ComponentResponse<IReadOnlyList<GameAction>>(true, [.. moves.Value!.Select(toAction)])
            : new ComponentResponse<IReadOnlyList<GameAction>>(false, null, moves.ErrorsCollection, moves.FaultsCollection);
    }

    public ComponentResponse<GameSessionView> ViewOf(string sessionId, string snapshot)
    {
        ComponentResponse<TState> restored = Restore(snapshot);
        return restored.Success ? Describe(sessionId, restored.Value!) : StateInvalid<GameSessionView>();
    }

    protected ComponentResponse<TState> Deal(int deckSize, Func<IReadOnlyList<int>, ComponentResponse<TState>> deal)
    {
        ComponentResponse<IReadOnlyList<int>> arrangement = randomness.CreatePermutation(deckSize);
        return arrangement.Success
            ? deal(arrangement.Value!)
            : new ComponentResponse<TState>(false, default, ErrorCollection.Empty, new FaultCollection([new Fault(GameSessionReasonCodes.ArrangementUnavailable, "A deal could not be arranged.")]));
    }

    protected static ComponentResponse<TResult> Unsupported<TResult>() =>
        new(false, default, new ErrorCollection([new Error(nameof(GameSessionReasonCodes.ActionNotSupported), new(GameSessionReasonCodes.ActionNotSupported), "This game does not support that action.", IsRecoverableError.No)]), FaultCollection.Empty);

    private ComponentResponse<string> Persist(ComponentResponse<TState> next) =>
        next.Success ? Snapshot(next.Value!) : new ComponentResponse<string>(false, null, next.ErrorsCollection, next.FaultsCollection);

    private static ComponentResponse<TResult> StateInvalid<TResult>() =>
        new(false, default, ErrorCollection.Empty, new FaultCollection([new Fault(GameSessionReasonCodes.StateInvalid, "The stored game could not be restored.")]));
}
