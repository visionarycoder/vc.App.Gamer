using vc.Gamer.Access.Catalog.Contract;
using vc.Gamer.Access.GameState.Contract;
using vc.Gamer.Engine.BoardGames.Contract.Checkers;
using vc.Gamer.Engine.BoardGames.Contract.Chess;
using vc.Gamer.Engine.BoardGames.Contract.TicTacToe;
using vc.Gamer.Engine.CardGames.Contract.FiveCardStud;
using vc.Gamer.Engine.CardGames.Contract.GinRummy;
using vc.Gamer.Engine.CardGames.Contract.Solitaire;
using vc.Gamer.Manager.GameSession.Contract;
using vc.Gamer.Manager.GameSession.Service.Adapters.Checkers;
using vc.Gamer.Manager.GameSession.Service.Adapters.Chess;
using vc.Gamer.Manager.GameSession.Service.Adapters.FiveCardStud;
using vc.Gamer.Manager.GameSession.Service.Adapters.GinRummy;
using vc.Gamer.Manager.GameSession.Service.Adapters.Solitaire;
using vc.Gamer.Manager.GameSession.Service.Adapters.TicTacToe;
using vc.Gamer.Util.Randomness.Contract;
using vc.Ifx.Component;
using vc.Ifx.Errors;

namespace vc.Gamer.Manager.GameSession.Service;

/// <summary>
/// Runs sessions for every catalog game. The game is found in the catalog by key and its rule engine is chosen
/// from the catalog's engine family; this class holds no knowledge of any one game's rules.
/// </summary>
public sealed class GameSessionManager : IGameSessionManager
{
    private readonly ICatalogAccess catalog;
    private readonly IGameStateAccess stateAccess;
    private readonly IReadOnlyList<IGameEngine> engines;

    /// <summary>Creates the manager over the Engine family contracts; the adapters that normalize each engine are private to this component.</summary>
    public GameSessionManager(
        ICatalogAccess catalog,
        IGameStateAccess stateAccess,
        IRandomnessUtil randomness,
        ITicTacToeRefereeingEngine ticTacToe,
        ICheckersRefereeingEngine checkers,
        IChessRefereeingEngine chess,
        ISolitaireRefereeingEngine solitaire,
        IGinRummyRefereeingEngine ginRummy,
        IFiveCardStudRefereeingEngine fiveCardStud)
        : this(
            catalog,
            [
                new TicTacToeGameEngine(ticTacToe),
                new CheckersGameEngine(checkers),
                new ChessGameEngine(chess),
                new SolitaireGameEngine(solitaire, randomness),
                new GinRummyGameEngine(ginRummy, randomness),
                new FiveCardStudGameEngine(fiveCardStud, randomness),
            ],
            stateAccess)
    {
    }

    internal GameSessionManager(ICatalogAccess catalog, IEnumerable<IGameEngine> engines, IGameStateAccess stateAccess)
    {
        this.catalog = catalog;
        this.stateAccess = stateAccess;
        this.engines = [.. engines];
    }

    public async Task<ComponentResponse<GameSessionView>> StartSessionAsync(string gameKey, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(gameKey);

        ComponentResponse<IReadOnlyList<CatalogGame>> listed = await catalog.ListGamesAsync(cancellationToken);
        if (!listed.Success)
        {
            return Failed(listed.ErrorsCollection, listed.FaultsCollection, null);
        }

        CatalogGame? game = listed.Value!.FirstOrDefault(candidate => candidate.Key == gameKey);
        if (game is null)
        {
            return Failed(Rejection(GameSessionReasonCodes.UnknownGame, "There is no such game.", IsRecoverableError.No), FaultCollection.Empty, null);
        }

        if (!game.Shipped)
        {
            return Failed(Rejection(GameSessionReasonCodes.GameNotAvailable, "That game is not available yet.", IsRecoverableError.No), FaultCollection.Empty, null);
        }

        IGameEngine? engine = engines.FirstOrDefault(candidate => candidate.GameKey == game.Key && candidate.Family == game.Engine);
        if (engine is null)
        {
            return Failed(ErrorCollection.Empty, new FaultCollection([new Fault(GameSessionReasonCodes.EngineUnavailable, $"No rule engine is registered for '{game.Key}'.")]), null);
        }

        ComponentResponse<string> started = engine.Start(null);
        if (!started.Success)
        {
            return Failed(started.ErrorsCollection, started.FaultsCollection, null);
        }

        ComponentResponse<GameStateRecord> created = await stateAccess.CreateAsync(game.Key, started.Value!, cancellationToken);
        return created.Success
            ? engine.ViewOf(created.Value!.Key.Value, started.Value!)
            : Failed(created.ErrorsCollection, created.FaultsCollection, null);
    }

    public async Task<ComponentResponse<GameSessionView>> PerformAsync(string sessionId, GameAction action, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(action);
        (GameStateRecord? record, IGameEngine? engine, ComponentResponse<GameSessionView>? failure) = await LoadAsync(sessionId, cancellationToken);
        return failure ?? await StoreAsync(record!, engine!, engine!.Apply(record!.Board, action), cancellationToken);
    }

    public async Task<ComponentResponse<GameSessionView>> GetViewAsync(string sessionId, CancellationToken cancellationToken)
    {
        (GameStateRecord? record, IGameEngine? engine, ComponentResponse<GameSessionView>? failure) = await LoadAsync(sessionId, cancellationToken);
        return failure ?? engine!.ViewOf(sessionId, record!.Board);
    }

    public async Task<ComponentResponse<IReadOnlyList<GameAction>>> GetLegalActionsAsync(string sessionId, CancellationToken cancellationToken)
    {
        (GameStateRecord? record, IGameEngine? engine, ComponentResponse<GameSessionView>? failure) = await LoadAsync(sessionId, cancellationToken);
        return failure is not null
            ? new ComponentResponse<IReadOnlyList<GameAction>>(false, null, failure.ErrorsCollection, failure.FaultsCollection)
            : engine!.LegalActions(record!.Board);
    }

    public async Task<ComponentResponse> ValidateActionAsync(string sessionId, GameAction action, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(action);
        (GameStateRecord? record, IGameEngine? engine, ComponentResponse<GameSessionView>? failure) = await LoadAsync(sessionId, cancellationToken);
        return failure is not null
            ? new ComponentResponse(false, failure.ErrorsCollection, failure.FaultsCollection)
            : engine!.Check(record!.Board, action);
    }

    public async Task<ComponentResponse<GameSessionView>> StartAgainAsync(string sessionId, CancellationToken cancellationToken)
    {
        (GameStateRecord? record, IGameEngine? engine, ComponentResponse<GameSessionView>? failure) = await LoadAsync(sessionId, cancellationToken);
        return failure ?? await StoreAsync(record!, engine!, engine!.Start(record!.Board), cancellationToken);
    }

    public async Task<ComponentResponse> LeaveSessionAsync(string sessionId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sessionId);
        ComponentResponse removed = await stateAccess.RemoveAsync(new SessionKey(sessionId), cancellationToken);
        return removed.Success ? removed : new ComponentResponse(false, UnknownSession());
    }

    private async Task<ComponentResponse<GameSessionView>> StoreAsync(GameStateRecord record, IGameEngine engine, ComponentResponse<string> next, CancellationToken cancellationToken)
    {
        if (!next.Success)
        {
            return Failed(next.ErrorsCollection, next.FaultsCollection, engine.ViewOf(record.Key.Value, record.Board).Value);
        }

        ComponentResponse<GameStateRecord> replaced = await stateAccess.ReplaceAsync(record.Key, next.Value!, record.Revision, cancellationToken);
        if (replaced.Success)
        {
            return engine.ViewOf(record.Key.Value, next.Value!);
        }

        ErrorCollection errors = replaced.ErrorsCollection.Any(error => error.Code.Value == GameStateReasonCodes.StaleRevision)
            ? Rejection(GameSessionReasonCodes.SessionChanged, "The game changed since it was shown. Check the game and try again.", IsRecoverableError.Yes)
            : replaced.ErrorsCollection;
        return Failed(errors, replaced.FaultsCollection, engine.ViewOf(record.Key.Value, record.Board).Value);
    }

    private async Task<(GameStateRecord? Record, IGameEngine? Engine, ComponentResponse<GameSessionView>? Failure)> LoadAsync(string sessionId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sessionId);

        ComponentResponse<GameStateRecord> read = await stateAccess.ReadAsync(new SessionKey(sessionId), cancellationToken);
        if (!read.Success)
        {
            return (null, null, Failed(UnknownSession(), FaultCollection.Empty, null));
        }

        IGameEngine? engine = engines.FirstOrDefault(candidate => candidate.GameKey == read.Value!.GameKey);
        return engine is null
            ? (null, null, Failed(ErrorCollection.Empty, new FaultCollection([new Fault(GameSessionReasonCodes.EngineUnavailable, $"No rule engine is registered for '{read.Value!.GameKey}'.")]), null))
            : (read.Value, engine, null);
    }

    private static ComponentResponse<GameSessionView> Failed(ErrorCollection errors, FaultCollection faults, GameSessionView? view) =>
        new(false, view, errors, faults);

    private static ErrorCollection UnknownSession() =>
        Rejection(GameSessionReasonCodes.UnknownSession, "There is no such game session.", IsRecoverableError.No);

    private static ErrorCollection Rejection(string code, string message, IsRecoverableError recoverable) =>
        new([new Error(code, new(code), message, recoverable)]);
}
