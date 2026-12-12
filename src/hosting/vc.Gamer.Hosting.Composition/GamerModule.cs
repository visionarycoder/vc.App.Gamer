using Microsoft.Extensions.DependencyInjection;
using vc.Gamer.Access.Catalog.Contract;
using vc.Gamer.Access.Catalog.Service;
using vc.Gamer.Access.GameState.Contract;
using vc.Gamer.Access.GameState.Service;
using vc.Gamer.Engine.FiveCardStudRefereeing.Contract;
using vc.Gamer.Engine.FiveCardStudRefereeing.Service;
using vc.Gamer.Engine.SolitaireRefereeing.Contract;
using vc.Gamer.Engine.SolitaireRefereeing.Service;
using vc.Gamer.Engine.GinRummyRefereeing.Contract;
using vc.Gamer.Engine.GinRummyRefereeing.Service;
using vc.Gamer.Engine.ChessRefereeing.Contract;
using vc.Gamer.Engine.ChessRefereeing.Service;
using vc.Gamer.Engine.CheckersRefereeing.Contract;
using vc.Gamer.Engine.CheckersRefereeing.Service;
using vc.Gamer.Engine.TicTacToeRefereeing.Contract;
using vc.Gamer.Engine.TicTacToeRefereeing.Service;
using vc.Gamer.Manager.Catalog.Contract;
using vc.Gamer.Manager.Catalog.Service;
using vc.Gamer.Manager.FiveCardStudSession.Contract;
using vc.Gamer.Manager.FiveCardStudSession.Service;
using vc.Gamer.Manager.SolitaireSession.Contract;
using vc.Gamer.Manager.SolitaireSession.Service;
using vc.Gamer.Manager.GinRummySession.Contract;
using vc.Gamer.Manager.GinRummySession.Service;
using vc.Gamer.Manager.ChessSession.Contract;
using vc.Gamer.Manager.ChessSession.Service;
using vc.Gamer.Manager.CheckersSession.Contract;
using vc.Gamer.Manager.CheckersSession.Service;
using vc.Gamer.Manager.TicTacToeSession.Contract;
using vc.Gamer.Manager.TicTacToeSession.Service;
using vc.Gamer.Util.Randomness.Contract;
using vc.Gamer.Util.Randomness.Service;

namespace vc.Gamer.Hosting.Composition;

/// <summary>The composition root: registers every shipped component behind its contract.</summary>
public static class GamerModule
{
    /// <summary>
    /// Stateful components are scoped so each Blazor circuit holds its own games and discards them on close;
    /// stateless components are singletons.
    /// </summary>
    public static IServiceCollection AddGamer(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddSingleton<ICatalogAccess, CatalogAccess>();
        services.AddSingleton<ICatalogManager, CatalogManager>();
        services.AddSingleton<ITicTacToeRefereeingEngine, TicTacToeRefereeingEngine>();
        services.AddSingleton<ISolitaireRefereeingEngine, SolitaireRefereeingEngine>();
        services.AddSingleton<IRandomnessUtil, RandomnessUtil>();
        services.AddScoped<IGameStateAccess, GameStateAccess>();
        services.AddScoped<ITicTacToeSessionManager, TicTacToeSessionManager>();
        services.AddScoped<ISolitaireSessionManager, SolitaireSessionManager>();
        services.AddSingleton<ICheckersRefereeingEngine, CheckersRefereeingEngine>();
        services.AddSingleton<IChessRefereeingEngine, ChessRefereeingEngine>();
        services.AddScoped<IChessSessionManager, ChessSessionManager>();
        services.AddScoped<ICheckersSessionManager, CheckersSessionManager>();
        services.AddSingleton<IGinRummyRefereeingEngine, GinRummyRefereeingEngine>();
        services.AddScoped<IGinRummySessionManager, GinRummySessionManager>();
        services.AddSingleton<IFiveCardStudRefereeingEngine, FiveCardStudRefereeingEngine>();
        services.AddScoped<IFiveCardStudSessionManager, FiveCardStudSessionManager>();
        return services;
    }
}
