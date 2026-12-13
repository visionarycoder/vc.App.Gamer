using vc.Gamer.Engine.BoardGames.Contract.TicTacToe;
using vc.Gamer.Manager.GameSession.Contract;

namespace vc.Gamer.Manager.GameSession.Service.Adapters.TicTacToe.Internal;

internal static class ViewMapper
{
    public static TicTacToeSessionView ToSessionView(string sessionId, TicTacToeView view) => new(
        sessionId,
        [.. view.Cells.Select(cell => new TicTacToeSessionCell(ToPosition(cell.Cell), ToMark(cell.Mark), cell.Name))],
        ToMark(view.ActiveMark),
        view.Outcome is null ? null : ToOutcome(view.Outcome),
        view.Status);

    public static TicTacToeMark ToEngine(TicTacToeSessionMark mark) => mark == TicTacToeSessionMark.X ? TicTacToeMark.X : TicTacToeMark.O;

    public static TicTacToeCell ToEngine(TicTacToeSessionPosition position) => new(position.Column, position.Row);

    public static TicTacToeSessionMark ToSession(TicTacToeMark mark) => mark == TicTacToeMark.X ? TicTacToeSessionMark.X : TicTacToeSessionMark.O;

    public static TicTacToeSessionPosition ToSession(TicTacToeCell cell) => new(cell.Column, cell.Row);

    private static TicTacToeSessionOutcome ToOutcome(TicTacToeOutcome outcome) => new(
        outcome.Kind == TicTacToeOutcomeKind.Win ? TicTacToeSessionOutcomeKind.Win : TicTacToeSessionOutcomeKind.Draw,
        ToMark(outcome.Winner),
        [.. outcome.WinningLines.Select(line => (IReadOnlyList<TicTacToeSessionPosition>)[.. line.Select(ToPosition)])]);

    private static TicTacToeSessionPosition ToPosition(TicTacToeCell cell) => new(cell.Column, cell.Row);

    private static TicTacToeSessionMark? ToMark(TicTacToeMark? mark) => mark switch
    {
        TicTacToeMark.X => TicTacToeSessionMark.X,
        TicTacToeMark.O => TicTacToeSessionMark.O,
        _ => null,
    };
}
