using vc.Gamer.Engine.CardGames.Contract.GinRummy;
using vc.Gamer.Manager.GameSession.Service.Adapters.GinRummy.Internal;
using vc.Gamer.Manager.GameSession.Contract;
using vc.Gamer.Util.Randomness.Contract;
using vc.Ifx.Component;

namespace vc.Gamer.Manager.GameSession.Service.Adapters.GinRummy;

/// <summary>Plays Gin Rummy for the GameSession manager using the Gin Rummy rules.</summary>
internal sealed class GinRummyGameEngine(IGinRummyRefereeingEngine rules, IRandomnessUtil randomness) : CardGameEngine<GinState>(randomness)
{
    public override string GameKey => GinRummySessions.GameKey;

    protected override GinState NoGame => GinState.NoGame;

    protected override ComponentResponse<GinState> Restore(string snapshot) => rules.Restore(snapshot);

    protected override ComponentResponse<string> Snapshot(GinState state) => rules.Snapshot(state);

    protected override ComponentResponse<GinState> StartGame(GinState current) =>
        Deal(GinRules.DeckSize, arrangement => rules.Start(current, arrangement));

    protected override ComponentResponse<GinState> Play(GinState state, GameAction action) => action switch
    {
        GinRevealAction reveal => rules.Apply(state, GinMove.Reveal(ViewMapper.ToEngine(reveal.Player))),
        GinDrawAction draw => rules.Apply(state, draw.Source == GinSessionDrawSource.Stock
            ? GinMove.DrawStock(ViewMapper.ToEngine(draw.Player))
            : GinMove.DrawDiscard(ViewMapper.ToEngine(draw.Player))),
        GinDiscardAction discard => rules.Apply(state, GinMove.Discard(ViewMapper.ToEngine(discard.Player), ViewMapper.ToEngine(discard.Rank, discard.Suit))),
        GinKnockAction knock => rules.Apply(state, GinMove.Knock(ViewMapper.ToEngine(knock.Player), ViewMapper.ToEngine(knock.Rank, knock.Suit))),
        GinDeclareGinAction gin => rules.Apply(state, GinMove.Gin(ViewMapper.ToEngine(gin.Player), ViewMapper.ToEngine(gin.Rank, gin.Suit))),
        GinNextHandAction => Deal(GinRules.DeckSize, arrangement => rules.NextHand(state, arrangement)),
        _ => Unsupported<GinState>(),
    };

    protected override ComponentResponse<IReadOnlyList<GameAction>> LegalActionsOf(GinState state)
    {
        ComponentResponse<IReadOnlyList<GameAction>> moves = Actions(rules.LegalMoves(state), ViewMapper.ToSession);
        if (moves.Success || state.Phase != GinPhase.HandOver)
        {
            return moves;
        }

        return new ComponentResponse<IReadOnlyList<GameAction>>(true, [new GinNextHandAction()]);
    }

    protected override ComponentResponse<GameSessionView> Describe(string sessionId, GinState state)
    {
        ComponentResponse<GinView> view = rules.ViewOf(state);
        return view.Success
            ? new ComponentResponse<GameSessionView>(true, ViewMapper.ToSessionView(sessionId, view.Value!))
            : new ComponentResponse<GameSessionView>(false, null, view.ErrorsCollection, view.FaultsCollection);
    }
}
