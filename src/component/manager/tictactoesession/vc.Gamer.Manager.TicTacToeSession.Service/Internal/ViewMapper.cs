using vc.Gamer.Engine.TicTacToeRefereeing.Contract;
using vc.Gamer.Manager.TicTacToeSession.Contract;

namespace vc.Gamer.Manager.TicTacToeSession.Service.Internal;

internal static class ViewMapper
{
    public static SessionView ToSessionView(string sessionId, TicTacToeView view) => new(
        sessionId,
        [.. view.Cells.Select(cell => new SessionCell(ToPosition(cell.Cell), ToMark(cell.Mark), cell.Name))],
        ToMark(view.ActiveMark),
        view.Outcome is null ? null : ToOutcome(view.Outcome),
        view.Status);

    public static TicTacToeMark ToEngine(SessionMark mark) => mark == SessionMark.X ? TicTacToeMark.X : TicTacToeMark.O;

    public static TicTacToeCell ToEngine(SessionPosition position) => new(position.Column, position.Row);

    private static SessionOutcome ToOutcome(TicTacToeOutcome outcome) => new(
        outcome.Kind == TicTacToeOutcomeKind.Win ? SessionOutcomeKind.Win : SessionOutcomeKind.Draw,
        ToMark(outcome.Winner),
        [.. outcome.WinningLines.Select(line => (IReadOnlyList<SessionPosition>)[.. line.Select(ToPosition)])]);

    private static SessionPosition ToPosition(TicTacToeCell cell) => new(cell.Column, cell.Row);

    private static SessionMark? ToMark(TicTacToeMark? mark) => mark switch
    {
        TicTacToeMark.X => SessionMark.X,
        TicTacToeMark.O => SessionMark.O,
        _ => null,
    };
}
