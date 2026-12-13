using vc.Gamer.Engine.CardGames.Contract.Solitaire;
using vc.Gamer.Manager.GameSession.Service.Adapters.Solitaire.Internal;
using vc.Gamer.Manager.GameSession.Contract;
using vc.Gamer.Util.Randomness.Contract;
using vc.Ifx.Component;

namespace vc.Gamer.Manager.GameSession.Service.Adapters.Solitaire;

/// <summary>Plays Solitaire for the GameSession manager using the Solitaire rules.</summary>
internal sealed class SolitaireGameEngine(ISolitaireRefereeingEngine rules, IRandomnessUtil randomness) : CardGameEngine<SolitaireState>(randomness)
{
    public override string GameKey => SolitaireSessions.GameKey;

    protected override SolitaireState NoGame => SolitaireState.NoGame;

    protected override ComponentResponse<SolitaireState> Restore(string snapshot) => rules.Restore(snapshot);

    protected override ComponentResponse<string> Snapshot(SolitaireState state) => rules.Snapshot(state);

    protected override ComponentResponse<SolitaireState> StartGame(SolitaireState current) =>
        Deal(SolitaireDeck.Size, arrangement => rules.Start(current, arrangement));

    protected override ComponentResponse<SolitaireState> Play(SolitaireState state, GameAction action) => action switch
    {
        SolitaireDrawAction => rules.Apply(state, SolitaireMove.Draw),
        SolitaireMoveCardsAction move => rules.Apply(state, SolitaireMove.Move(ViewMapper.ToEngine(move.Source), ViewMapper.ToEngine(move.Destination), move.Count)),
        _ => Unsupported<SolitaireState>(),
    };

    protected override ComponentResponse<IReadOnlyList<GameAction>> LegalActionsOf(SolitaireState state) =>
        Actions(rules.LegalMoves(state), move => move.Kind == SolitaireMoveKind.Draw
            ? new SolitaireDrawAction()
            : new SolitaireMoveCardsAction(ViewMapper.ToSession(move.Source!), ViewMapper.ToSession(move.Destination!), move.Count));

    protected override ComponentResponse<GameSessionView> Describe(string sessionId, SolitaireState state)
    {
        ComponentResponse<SolitaireView> view = rules.ViewOf(state);
        return view.Success
            ? new ComponentResponse<GameSessionView>(true, ViewMapper.ToSessionView(sessionId, view.Value!))
            : new ComponentResponse<GameSessionView>(false, null, view.ErrorsCollection, view.FaultsCollection);
    }
}
