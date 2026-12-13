using vc.Gamer.Engine.CardGames.Contract.FiveCardStud;
using vc.Gamer.Manager.GameSession.Service.Adapters.FiveCardStud.Internal;
using vc.Gamer.Manager.GameSession.Contract;
using vc.Gamer.Util.Randomness.Contract;
using vc.Ifx.Component;

namespace vc.Gamer.Manager.GameSession.Service.Adapters.FiveCardStud;

/// <summary>Plays Five-Card Stud for the GameSession manager using the Five-Card Stud rules.</summary>
internal sealed class FiveCardStudGameEngine(IFiveCardStudRefereeingEngine rules, IRandomnessUtil randomness) : CardGameEngine<StudState>(randomness)
{
    public override string GameKey => FiveCardStudSessions.GameKey;

    protected override StudState NoGame => StudState.NoGame;

    protected override ComponentResponse<StudState> Restore(string snapshot) => rules.Restore(snapshot);

    protected override ComponentResponse<string> Snapshot(StudState state) => rules.Snapshot(state);

    protected override ComponentResponse<StudState> StartGame(StudState current) =>
        Deal(StudDeck.Size, arrangement => rules.Deal(current, arrangement));

    protected override ComponentResponse<StudState> Play(StudState state, GameAction action) => action switch
    {
        StudShowdownAction => rules.Showdown(state),
        _ => Unsupported<StudState>(),
    };

    protected override ComponentResponse<GameSessionView> Describe(string sessionId, StudState state)
    {
        ComponentResponse<StudView> view = rules.ViewOf(state);
        return view.Success
            ? new ComponentResponse<GameSessionView>(true, ViewMapper.ToSessionView(sessionId, view.Value!))
            : new ComponentResponse<GameSessionView>(false, null, view.ErrorsCollection, view.FaultsCollection);
    }
}
