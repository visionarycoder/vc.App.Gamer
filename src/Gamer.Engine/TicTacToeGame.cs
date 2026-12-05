namespace Gamer.Engine;

/// <summary>
/// One game of Tic-Tac-Toe on a 3x3 board named A1 through C3. X always moves
/// first and the turns alternate until a mark completes a line or the board is
/// full. A rejected move consumes neither a cell nor a turn and changes nothing.
/// Instances are not shared between games: starting a new game always creates a
/// new instance, and an in-progress game can never be overwritten.
/// </summary>
public sealed class TicTacToeGame
{
    private readonly Mark[] _marks = new Mark[9];
    private readonly bool[] _occupied = new bool[9];
    private int _emptyCells = 9;

    private TicTacToeGame()
    {
    }

    /// <summary>
    /// Starts a new game: all nine cells empty, X to move first, no result.
    /// </summary>
    public static TicTacToeGame Start() => new();

    /// <summary>The mark whose turn it is while the game is still in progress.</summary>
    public Mark ActiveMark { get; private set; } = Mark.X;

    /// <summary>True once the game has a result. Rejected after finishing.</summary>
    public bool IsFinished { get; private set; }

    /// <summary>
    /// The single result of a finished game, or null while the game is in
    /// progress. A finished game always has exactly one result.
    /// </summary>
    public GameResult? Result { get; private set; }

    /// <summary>
    /// Every line held by the winning mark. A move that completes several lines
    /// still counts as one win, and all of those lines are reported.
    /// </summary>
    public IReadOnlyList<CellCoordinate[]> WinningLines { get; private set; } =
        System.Array.Empty<CellCoordinate[]>();

    /// <summary>How many cells are still empty.</summary>
    public int EmptyCellCount => _emptyCells;

    /// <summary>The mark occupying a cell, or null when the cell is empty.</summary>
    public Mark? Cell(CellCoordinate coordinate)
    {
        int index = IndexOf(coordinate);
        return _occupied[index] ? _marks[index] : null;
    }

    /// <summary>True when the cell is empty.</summary>
    public bool IsEmpty(CellCoordinate coordinate) => Cell(coordinate) is null;

    /// <summary>
    /// Attempts a move written as text, for example <c>"a1"</c>. An attempt with
    /// an unparseable coordinate is rejected as <see cref="RejectionReason.InvalidCoordinate"/>.
    /// </summary>
    /// <param name="moveText">The coordinate in <c>"A1"</c> style.</param>
    /// <param name="attributed">
    /// Optional explicit attribution of the attempt to a player. When supplied
    /// and different from the active mark, the attempt is rejected before the
    /// coordinate is examined.
    /// </param>
    public MoveAttempt TryMove(string? moveText, Mark? attributed = null)
    {
        if (IsFinished)
        {
            return MoveAttempt.Rejected(RejectionReason.GameFinished);
        }

        if (attributed is not null && attributed != ActiveMark)
        {
            return MoveAttempt.Rejected(RejectionReason.WrongMark);
        }

        if (!CellCoordinate.TryParse(moveText, out CellCoordinate? coordinate))
        {
            return MoveAttempt.Rejected(RejectionReason.InvalidCoordinate);
        }

        return TryMove(coordinate, attributed);
    }

    /// <summary>
    /// Attempts a move on the given cell. Decision order: finished game, wrong
    /// mark, invalid coordinate, occupied cell, then place the active mark,
    /// evaluate lines and pass the turn.
    /// </summary>
    public MoveAttempt TryMove(CellCoordinate coordinate, Mark? attributed = null)
    {
        if (IsFinished)
        {
            return MoveAttempt.Rejected(RejectionReason.GameFinished);
        }

        if (attributed is not null && attributed != ActiveMark)
        {
            return MoveAttempt.Rejected(RejectionReason.WrongMark);
        }

        int index = IndexOf(coordinate);
        if (_occupied[index])
        {
            return MoveAttempt.Rejected(RejectionReason.OccupiedCell);
        }

        _marks[index] = ActiveMark;
        _occupied[index] = true;
        _emptyCells--;

        var lines = Gamer.Engine.WinningLines.All
            .Where(line => line.All(cell => Cell(cell) == ActiveMark))
            .ToList();

        if (lines.Count > 0)
        {
            Finish(ActiveMark == Mark.X ? GameResult.XWon : GameResult.OWon, lines);
            return MoveAttempt.Accepted;
        }

        if (_emptyCells == 0)
        {
            Finish(GameResult.Draw, System.Array.Empty<CellCoordinate[]>());
            return MoveAttempt.Accepted;
        }

        ActiveMark = ActiveMark == Mark.X ? Mark.O : Mark.X;
        return MoveAttempt.Accepted;
    }

    /// <summary>
    /// A one-line, screen-reader friendly description of the current position,
    /// for example <c>"A1 X, B1 O, B2 X, ..." </c>.
    /// </summary>
    public string BoardText()
    {
        var parts = CellCoordinate.AllCells
            .Where(cell => Cell(cell) is not null)
            .Select(cell => $"{cell} {Cell(cell)}")
            .ToList();
        return parts.Count == 0 ? "empty board" : string.Join(", ", parts);
    }

    private void Finish(GameResult result, IReadOnlyList<CellCoordinate[]> lines)
    {
        IsFinished = true;
        Result = result;
        WinningLines = lines;
    }

    internal static int IndexOf(CellCoordinate coordinate)
        => (coordinate.Row - 1) * 3 + coordinate.Column - 'A';
}
