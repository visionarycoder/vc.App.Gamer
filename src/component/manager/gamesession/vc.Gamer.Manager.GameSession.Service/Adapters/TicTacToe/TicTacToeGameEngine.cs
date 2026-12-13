using vc.Gamer.Engine.BoardGames.Contract.TicTacToe;
using vc.Gamer.Manager.GameSession.Service.Adapters.TicTacToe.Internal;
using vc.Gamer.Manager.GameSession.Contract;
using vc.Ifx.Component;

namespace vc.Gamer.Manager.GameSession.Service.Adapters.TicTacToe;

/// <summary>Plays Tic-Tac-Toe for the GameSession manager using the Tic-Tac-Toe rules.</summary>
internal sealed class TicTacToeGameEngine(ITicTacToeRefereeingEngine rules) : BoardGameEngine<TicTacToeState>
{
    public override string GameKey => TicTacToeSessions.GameKey;

    protected override TicTacToeState NoGame => TicTacToeState.NoGame;

    protected override ComponentResponse<TicTacToeState> Restore(string snapshot) => rules.Restore(snapshot);

    protected override ComponentResponse<string> Snapshot(TicTacToeState state) => rules.Snapshot(state);

    protected override ComponentResponse<TicTacToeState> StartGame(TicTacToeState current) => rules.Start(current);

    protected override ComponentResponse<TicTacToeState> Play(TicTacToeState state, GameAction action) => action switch
    {
        TicTacToePlaceMarkAction place => rules.Apply(state, new TicTacToeMove(ViewMapper.ToEngine(place.Mark), ViewMapper.ToEngine(place.Position))),
        _ => Unsupported<TicTacToeState>(),
    };

    protected override ComponentResponse<IReadOnlyList<GameAction>> LegalActionsOf(TicTacToeState state) =>
        Actions(rules.LegalMoves(state), move => new TicTacToePlaceMarkAction(ViewMapper.ToSession(move.Mark), ViewMapper.ToSession(move.Cell)));

    protected override ComponentResponse<GameSessionView> Describe(string sessionId, TicTacToeState state)
    {
        ComponentResponse<TicTacToeView> view = rules.ViewOf(state);
        return view.Success
            ? new ComponentResponse<GameSessionView>(true, ViewMapper.ToSessionView(sessionId, view.Value!))
            : new ComponentResponse<GameSessionView>(false, null, view.ErrorsCollection, view.FaultsCollection);
    }
}
