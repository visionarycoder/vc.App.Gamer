using vc.Gamer.Engine.BoardGames.Contract.Checkers;
using vc.Gamer.Manager.GameSession.Service.Adapters.Checkers.Internal;
using vc.Gamer.Manager.GameSession.Contract;
using vc.Ifx.Component;

namespace vc.Gamer.Manager.GameSession.Service.Adapters.Checkers;

/// <summary>Plays Checkers for the GameSession manager using the Checkers rules.</summary>
internal sealed class CheckersGameEngine(ICheckersRefereeingEngine rules) : BoardGameEngine<CheckersState>
{
    public override string GameKey => CheckersSessions.GameKey;

    protected override CheckersState NoGame => CheckersState.NoGame;

    protected override ComponentResponse<CheckersState> Restore(string snapshot) => rules.Restore(snapshot);

    protected override ComponentResponse<string> Snapshot(CheckersState state) => rules.Snapshot(state);

    protected override ComponentResponse<CheckersState> StartGame(CheckersState current) => rules.Start(current);

    protected override ComponentResponse<CheckersState> Play(CheckersState state, GameAction action) => action switch
    {
        CheckersMoveAction move => rules.Apply(state, new CheckersMove(ViewMapper.ToEngine(move.Side), ViewMapper.ToEngine(move.From), ViewMapper.ToEngine(move.To))),
        _ => Unsupported<CheckersState>(),
    };

    protected override ComponentResponse<IReadOnlyList<GameAction>> LegalActionsOf(CheckersState state) =>
        Actions(rules.LegalMoves(state), move => new CheckersMoveAction(ViewMapper.ToSession(move.Side), ViewMapper.ToSession(move.From), ViewMapper.ToSession(move.To)));

    protected override ComponentResponse<GameSessionView> Describe(string sessionId, CheckersState state)
    {
        ComponentResponse<CheckersView> view = rules.ViewOf(state);
        return view.Success
            ? new ComponentResponse<GameSessionView>(true, ViewMapper.ToSessionView(sessionId, view.Value!))
            : new ComponentResponse<GameSessionView>(false, null, view.ErrorsCollection, view.FaultsCollection);
    }
}
