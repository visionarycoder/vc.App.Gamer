using vc.Gamer.Engine.CardGames.Contract.GinRummy;
using vc.Gamer.Manager.GameSession.Contract;

namespace vc.Gamer.Manager.GameSession.Service.Adapters.GinRummy.Internal;

internal static class ViewMapper
{
    public static GinSessionView ToSessionView(string sessionId, GinView view) => new(
        sessionId,
        (GinSessionPhase)(int)view.Phase,
        ToPlayer(view.Active),
        view.Stage is { } stage ? (GinSessionStage)(int)stage : null,
        view.HandHidden,
        view.ScoreOne,
        view.ScoreTwo,
        view.TargetScore,
        view.StockCount,
        view.DiscardTop is null ? null : ToCard(view.DiscardTop),
        view.DiscardCount,
        view.HandSizeOne,
        view.HandSizeTwo,
        view.ActiveHand is null ? null : ToHand(view.ActiveHand),
        view.Result is null ? null : new GinSessionResult(
            (GinSessionResultKind)(int)view.Result.Kind,
            ToPlayer(view.Result.Knocker),
            ToPlayer(view.Result.Scorer),
            view.Result.Points,
            ToHand(view.Result.HandOne),
            ToHand(view.Result.HandTwo)),
        ToPlayer(view.Winner),
        view.Status);

    public static GinPlayer ToEngine(GinSessionPlayer player) => (GinPlayer)(int)player;

    public static GinCard ToEngine(int rank, GinSessionSuit suit) => new(rank, (GinSuit)(int)suit);

    public static GameAction ToSession(GinMove move)
    {
        GinSessionPlayer player = (GinSessionPlayer)(int)move.Player;
        (int rank, GinSessionSuit suit) = move.Card is { } card ? (card.Rank, (GinSessionSuit)(int)card.Suit) : (0, GinSessionSuit.Clubs);
        return move.Kind switch
        {
            GinMoveKind.Reveal => new GinRevealAction(player),
            GinMoveKind.DrawStock => new GinDrawAction(player, GinSessionDrawSource.Stock),
            GinMoveKind.DrawDiscard => new GinDrawAction(player, GinSessionDrawSource.Discard),
            GinMoveKind.Discard => new GinDiscardAction(player, rank, suit),
            GinMoveKind.Knock => new GinKnockAction(player, rank, suit),
            _ => new GinDeclareGinAction(player, rank, suit),
        };
    }

    private static GinSessionPlayer? ToPlayer(GinPlayer? player) => player is { } p ? (GinSessionPlayer)(int)p : null;

    private static GinSessionHand ToHand(GinHandView hand) => new(
        [.. hand.Cards.Select(card => new GinSessionHandCard(ToCard(card.Card), card.InMeld, card.CanKnock, card.CanGin))],
        [.. hand.Melds.Select(meld => (IReadOnlyList<GinSessionCard>)[.. meld.Select(ToCard)])],
        hand.Deadwood);

    private static GinSessionCard ToCard(GinCardView card) => new(card.Card.Rank, (GinSessionSuit)(int)card.Card.Suit, card.Label, card.Name);
}
