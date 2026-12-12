using Microsoft.Extensions.DependencyInjection;
using vc.Gamer.Access.Catalog.Contract;
using vc.Gamer.Access.Catalog.Service;
using vc.Gamer.Access.GameState.Contract;
using vc.Gamer.Access.GameState.Service;
using vc.Gamer.Engine.CardGames.Contract.FiveCardStud;
using vc.Gamer.Engine.CardGames.Service.FiveCardStud;
using vc.Gamer.Engine.CardGames.Contract.Solitaire;
using vc.Gamer.Engine.CardGames.Service.Solitaire;
using vc.Gamer.Engine.CardGames.Contract.GinRummy;
using vc.Gamer.Engine.CardGames.Service.GinRummy;
using vc.Gamer.Engine.BoardGames.Contract.Chess;
using vc.Gamer.Engine.BoardGames.Service.Chess;
using vc.Gamer.Engine.BoardGames.Contract.Checkers;
using vc.Gamer.Engine.BoardGames.Service.Checkers;
using vc.Gamer.Engine.BoardGames.Contract.TicTacToe;
using vc.Gamer.Engine.BoardGames.Service.TicTacToe;
using vc.Gamer.Manager.Catalog.Contract;
using vc.Gamer.Manager.Catalog.Service;
using vc.Gamer.Manager.GameSession.Contract;
using vc.Gamer.Manager.GameSession.Service;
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
        services.AddSingleton<IRandomnessUtil, RandomnessUtil>();
        services.AddScoped<IGameStateAccess, GameStateAccess>();

        services.AddSingleton<ITicTacToeRefereeingEngine, TicTacToeRefereeingEngine>();
        services.AddSingleton<ICheckersRefereeingEngine, CheckersRefereeingEngine>();
        services.AddSingleton<IChessRefereeingEngine, ChessRefereeingEngine>();
        services.AddSingleton<ISolitaireRefereeingEngine, SolitaireRefereeingEngine>();
        services.AddSingleton<IGinRummyRefereeingEngine, GinRummyRefereeingEngine>();
        services.AddSingleton<IFiveCardStudRefereeingEngine, FiveCardStudRefereeingEngine>();

        // A new game is added by registering its engine here, plus its rules and a catalog entry.
        services.AddSingleton<IGameEngine, TicTacToeGameEngine>();
        services.AddSingleton<IGameEngine, CheckersGameEngine>();
        services.AddSingleton<IGameEngine, ChessGameEngine>();
        services.AddSingleton<IGameEngine, SolitaireGameEngine>();
        services.AddSingleton<IGameEngine, GinRummyGameEngine>();
        services.AddSingleton<IGameEngine, FiveCardStudGameEngine>();

        services.AddScoped<IGameSessionManager, GameSessionManager>();        return services;
    }
}
