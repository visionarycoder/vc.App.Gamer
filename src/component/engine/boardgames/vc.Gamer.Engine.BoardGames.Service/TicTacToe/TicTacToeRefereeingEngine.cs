using vc.Gamer.Engine.BoardGames.Contract.TicTacToe;
using vc.Gamer.Engine.BoardGames.Service.TicTacToe.Internal;
using vc.Ifx.Component;

namespace vc.Gamer.Engine.BoardGames.Service.TicTacToe;

public sealed class TicTacToeRefereeingEngine : ITicTacToeRefereeingEngine
{
    public ComponentResponse<TicTacToeState> Start(TicTacToeState current)
    {
        ArgumentNullException.ThrowIfNull(current);
        return current.Phase == TicTacToePhase.InPlay
            ? Rejection.GameInProgress<TicTacToeState>()
            : Succeed(new TicTacToeState(TicTacToePhase.InPlay, new TicTacToeMark?[BoardLines.CellCount], TicTacToeMark.X));
    }

    public ComponentResponse<TicTacToeState> Apply(TicTacToeState state, TicTacToeMove move)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(move);

        if (state.Phase != TicTacToePhase.InPlay)
        {
            return Rejection.NoActiveGame<TicTacToeState>();
        }

        if (move.Mark != state.ActiveMark)
        {
            return Rejection.WrongTurn<TicTacToeState>(move.Mark, state.ActiveMark!.Value);
        }

        if (!BoardLines.TryIndexOf(move.Cell, out int index))
        {
            return Rejection.OutsideBoard<TicTacToeState>(move.Cell);
        }

        if (state.Cells[index] is not null)
        {
            return Rejection.CellOccupied<TicTacToeState>(move.Cell);
        }

        TicTacToeMark?[] cells = [.. state.Cells];
        cells[index] = move.Mark;

        if (BoardLines.CompletedBy(cells, move.Mark).Count > 0)
        {
            return Succeed(new TicTacToeState(TicTacToePhase.Won, cells, null));
        }

        return cells.All(cell => cell is not null)
            ? Succeed(new TicTacToeState(TicTacToePhase.Drawn, cells, null))
            : Succeed(new TicTacToeState(TicTacToePhase.InPlay, cells, Other(move.Mark)));
    }

    public ComponentResponse<IReadOnlyList<TicTacToeMove>> LegalMoves(TicTacToeState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        if (state.Phase != TicTacToePhase.InPlay)
        {
            return Rejection.NoActiveGame<IReadOnlyList<TicTacToeMove>>();
        }

        TicTacToeMark mark = state.ActiveMark!.Value;
        return Succeed<IReadOnlyList<TicTacToeMove>>([.. Enumerable.Range(0, BoardLines.CellCount)
            .Where(index => state.Cells[index] is null)
            .Select(index => new TicTacToeMove(mark, BoardLines.CellAt(index)))]);
    }

    public ComponentResponse<TicTacToeView> ViewOf(TicTacToeState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        TicTacToeCellView[] cells =
        [
            .. state.Cells.Select((mark, index) =>
            {
                TicTacToeCell cell = BoardLines.CellAt(index);
                return new TicTacToeCellView(cell, mark, $"{cell}, {(mark is null ? "empty" : mark.ToString())}");
            }),
        ];

        TicTacToeOutcome? outcome = OutcomeOf(state);
        return Succeed(new TicTacToeView(cells, state.ActiveMark, outcome, StatusOf(state, outcome)));
    }

    public ComponentResponse<string> Snapshot(TicTacToeState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        return state.Phase == TicTacToePhase.NoGame
            ? Rejection.NoActiveGame<string>()
            : Succeed(new string([.. state.Cells.Select(mark => mark is null ? '.' : mark.ToString()![0])]));
    }

    public ComponentResponse<TicTacToeState> Restore(string snapshot)
    {
        if (snapshot is not { Length: BoardLines.CellCount } || snapshot.Any(c => c is not ('X' or 'O' or '.')))
        {
            return Rejection.InvalidSnapshot<TicTacToeState>();
        }

        TicTacToeMark?[] cells = [.. snapshot.Select(c => c == '.' ? (TicTacToeMark?)null : c == 'X' ? TicTacToeMark.X : TicTacToeMark.O)];
        int xCount = cells.Count(mark => mark == TicTacToeMark.X);
        int oCount = cells.Count(mark => mark == TicTacToeMark.O);
        if (xCount != oCount && xCount != oCount + 1)
        {
            return Rejection.InvalidSnapshot<TicTacToeState>();
        }

        List<int[]> xLines = BoardLines.CompletedBy(cells, TicTacToeMark.X);
        List<int[]> oLines = BoardLines.CompletedBy(cells, TicTacToeMark.O);
        if (xLines.Count > 0 && oLines.Count > 0)
        {
            return Rejection.InvalidSnapshot<TicTacToeState>();
        }

        if (xLines.Count > 0 || oLines.Count > 0)
        {
            bool xWon = xLines.Count > 0;
            List<int[]> lines = xWon ? xLines : oLines;
            bool moverMatches = xWon ? xCount == oCount + 1 : xCount == oCount;
            bool sharedLastCell = lines[0].Any(index => lines.All(line => line.Contains(index)));
            return moverMatches && sharedLastCell
                ? Succeed(new TicTacToeState(TicTacToePhase.Won, cells, null))
                : Rejection.InvalidSnapshot<TicTacToeState>();
        }

        if (xCount + oCount == BoardLines.CellCount)
        {
            return Succeed(new TicTacToeState(TicTacToePhase.Drawn, cells, null));
        }

        return Succeed(new TicTacToeState(TicTacToePhase.InPlay, cells, xCount == oCount ? TicTacToeMark.X : TicTacToeMark.O));
    }

    private static TicTacToeOutcome? OutcomeOf(TicTacToeState state)
    {
        if (state.Phase == TicTacToePhase.Drawn)
        {
            return new TicTacToeOutcome(TicTacToeOutcomeKind.Draw, null, []);
        }

        if (state.Phase != TicTacToePhase.Won)
        {
            return null;
        }

        TicTacToeMark winner = BoardLines.CompletedBy(state.Cells, TicTacToeMark.X).Count > 0 ? TicTacToeMark.X : TicTacToeMark.O;
        IReadOnlyList<TicTacToeCell>[] lines = [.. BoardLines.CompletedBy(state.Cells, winner).Select(line => (IReadOnlyList<TicTacToeCell>)[.. line.Select(BoardLines.CellAt)])];
        return new TicTacToeOutcome(TicTacToeOutcomeKind.Win, winner, lines);
    }

    private static string StatusOf(TicTacToeState state, TicTacToeOutcome? outcome) => state.Phase switch
    {
        TicTacToePhase.InPlay => $"{state.ActiveMark} to move.",
        TicTacToePhase.Won => $"{outcome!.Winner} wins along {string.Join(" and ", outcome.WinningLines.Select(line => string.Join(", ", line)))}.",
        TicTacToePhase.Drawn => "Draw: the board is full and no line is complete.",
        _ => "No game in progress.",
    };

    private static TicTacToeMark Other(TicTacToeMark mark) => mark == TicTacToeMark.X ? TicTacToeMark.O : TicTacToeMark.X;

    private static ComponentResponse<T> Succeed<T>(T value) => new(true, value);
}
