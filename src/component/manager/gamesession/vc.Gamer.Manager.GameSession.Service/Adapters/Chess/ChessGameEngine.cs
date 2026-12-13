using vc.Gamer.Engine.BoardGames.Contract.Chess;
using vc.Gamer.Manager.GameSession.Service.Adapters.Chess.Internal;
using vc.Gamer.Manager.GameSession.Contract;
using vc.Ifx.Component;

namespace vc.Gamer.Manager.GameSession.Service.Adapters.Chess;

/// <summary>Plays Chess for the GameSession manager using the Chess rules.</summary>
internal sealed class ChessGameEngine(IChessRefereeingEngine rules) : BoardGameEngine<ChessState>
{
    public override string GameKey => ChessSessions.GameKey;

    protected override ChessState NoGame => ChessState.NoGame;

    protected override ComponentResponse<ChessState> Restore(string snapshot) => rules.Restore(snapshot);

    protected override ComponentResponse<string> Snapshot(ChessState state) => rules.Snapshot(state);

    protected override ComponentResponse<ChessState> StartGame(ChessState current) => rules.Start(current);

    protected override ComponentResponse<ChessState> Play(ChessState state, GameAction action) => action switch
    {
        ChessMovePieceAction move => rules.Apply(state, new ChessMove(ViewMapper.ToEngine(move.Side), ViewMapper.ToEngine(move.From), ViewMapper.ToEngine(move.To))),
        _ => Unsupported<ChessState>(),
    };

    protected override ComponentResponse<IReadOnlyList<GameAction>> LegalActionsOf(ChessState state) =>
        Actions(rules.LegalMoves(state), move => new ChessMovePieceAction(ViewMapper.ToSession(move.Side), ViewMapper.ToSession(move.From), ViewMapper.ToSession(move.To)));

    protected override ComponentResponse<GameSessionView> Describe(string sessionId, ChessState state)
    {
        ComponentResponse<ChessView> view = rules.ViewOf(state);
        return view.Success
            ? new ComponentResponse<GameSessionView>(true, ViewMapper.ToSessionView(sessionId, view.Value!))
            : new ComponentResponse<GameSessionView>(false, null, view.ErrorsCollection, view.FaultsCollection);
    }
}
