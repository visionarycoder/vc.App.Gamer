using vc.Gamer.Access.Catalog.Service;
using vc.Gamer.Access.GameState.Contract;
using vc.Gamer.Access.GameState.Service;
using vc.Gamer.Engine.BoardGames.Service.Checkers;
using vc.Gamer.Engine.BoardGames.Service.Chess;
using vc.Gamer.Engine.BoardGames.Service.TicTacToe;
using vc.Gamer.Engine.CardGames.Service.FiveCardStud;
using vc.Gamer.Engine.CardGames.Service.GinRummy;
using vc.Gamer.Engine.CardGames.Service.Solitaire;
using vc.Gamer.Manager.GameSession.Contract;
using vc.Gamer.Manager.GameSession.Service;
using vc.Gamer.Util.Randomness.Contract;
using vc.Gamer.Util.Randomness.Service;

namespace vc.Gamer.Manager.GameSession.Tests;

internal static class TestManagers
{
    public static IGameSessionManager Create(IGameStateAccess? access = null, IRandomnessUtil? randomness = null)
    {
        randomness ??= new SeededRandomnessUtil(1);
        return new GameSessionManager(
            new CatalogAccess(),
            [
                new TicTacToeGameEngine(new TicTacToeRefereeingEngine()),
                new CheckersGameEngine(new CheckersRefereeingEngine()),
                new ChessGameEngine(new ChessRefereeingEngine()),
                new SolitaireGameEngine(new SolitaireRefereeingEngine(), randomness),
                new GinRummyGameEngine(new GinRummyRefereeingEngine(), randomness),
                new FiveCardStudGameEngine(new FiveCardStudRefereeingEngine(), randomness),
            ],
            access ?? new GameStateAccess());
    }
}
