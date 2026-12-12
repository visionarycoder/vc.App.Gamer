using vc.Gamer.Client.Maui.ViewModels;
using vc.Gamer.Manager.CheckersSession.Contract;
using vc.Gamer.Manager.ChessSession.Contract;
using vc.Gamer.Manager.FiveCardStudSession.Contract;
using vc.Gamer.Manager.GinRummySession.Contract;
using vc.Gamer.Manager.SolitaireSession.Contract;
using vc.Gamer.Manager.TicTacToeSession.Contract;

namespace vc.Gamer.Client.Maui.Views;

/// <summary>This client's map from catalog game key to game screen (INT-S1).</summary>
public static class GameScreens
{
    public static IReadOnlyList<GameScreen> All { get; } =
    [
        new("tic-tac-toe", "Tic-Tac-Toe", "Two players share this device. X moves first.", "Start game", services =>
        {
            TicTacToeViewModel model = new(services.GetRequiredService<ITicTacToeSessionManager>());
            return (model, new TicTacToeRenderer(model));
        }),
        new("checkers", "Checkers", "Two players share this device. Red moves first. Captures are mandatory.", "Start game", services =>
        {
            CheckersViewModel model = new(services.GetRequiredService<ICheckersSessionManager>());
            return (model, new CheckersRenderer(model));
        }),
        new("solitaire", "Solitaire", "Klondike, one card at a time, three passes through the stock.", "Deal", services =>
        {
            SolitaireViewModel model = new(services.GetRequiredService<ISolitaireSessionManager>());
            return (model, new SolitaireRenderer(model));
        }),
        new("gin-rummy", "Gin Rummy", "Two players, one device. Draw and discard to build melds, then knock with 10 deadwood points or fewer, or go gin. First to 100 wins.", "Start game", services =>
        {
            GinRummyViewModel model = new(services.GetRequiredService<IGinRummySessionManager>());
            return (model, new GinRummyRenderer(model));
        }),
        new("five-card-stud", "Five-Card Stud", "Two players share this device. Each player gets five face-up cards; the best poker hand wins the pot.", "Deal", services =>
        {
            FiveCardStudViewModel model = new(services.GetRequiredService<IFiveCardStudSessionManager>());
            return (model, new FiveCardStudRenderer(model));
        }),
        new("chess", "Chess", "Two players share this device. White moves first. Select a piece, then select the square to move it to.", "Start game", services =>
        {
            ChessViewModel model = new(services.GetRequiredService<IChessSessionManager>());
            return (model, new ChessRenderer(model));
        }),
    ];
}
