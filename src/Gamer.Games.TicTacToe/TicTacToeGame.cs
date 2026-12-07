using Gamer.Ifx;

namespace Gamer.Games.TicTacToe;

/// <summary>
/// The Tic-Tac-Toe rules engine and session. Two players take turns marking a shared board;
/// the first player to complete a line wins; a full board without a line is a draw.
/// The engine is pure: no UI, no clock, no storage. X moves first in every game.
/// </summary>
public sealed class TicTacToeGame : IGameSession, IBoardReader
{
    private readonly Mark[,] _board = new Mark[CellCoordinate.Size, CellCoordinate.Size];
    private Mark _activeMark;
    private GameResult _result;
    private bool _started;

    /// <summary>Creates a session that has not been started; call <see cref="NewGame"/> to play.</summary>
    public TicTacToeGame()
    {
        _activeMark = Mark.None;
        _result = GameResult.InProgress;
    }

    /// <summary>The catalog identity of this game.</summary>
    public GameDescriptor Descriptor { get; } = TicTacToeFactory.Descriptor;

    /// <summary>True once the rules engine has reached a terminal state for this session.</summary>
    public bool IsFinished => _started && _result.Kind != ResultKind.InProgress;

    /// <summary>True when a game is active and accepts placements.</summary>
    public bool CanNewGame => !_started || IsFinished;

    /// <summary>The role to move; None when no game is active.</summary>
    public Mark ActiveMark => _started && _result.Kind == ResultKind.InProgress ? _activeMark : Mark.None;

    /// <summary>The result the rules engine reports; null while no game is active or play is ongoing.</summary>
    public string? ResultText => _result.Kind switch
    {
        ResultKind.Win => $"{_result.Winner} wins",
        ResultKind.Draw => "Draw",
        _ => null,
    };

    /// <summary>The mark at one cell; None when the cell is empty.</summary>
    /// <param name="coordinate">The cell to read.</param>
    /// <returns>The mark bearing the cell.</returns>
    public Mark At(CellCoordinate coordinate) => _board[coordinate.Column, coordinate.Row];

    /// <summary>Starts a fresh game: nine empty cells, no result and X active (TTT-BR-005).</summary>
    /// <exception cref="InvalidOperationException">A game is active; an active game cannot be overwritten.</exception>
    public void NewGame()
    {
        if (_started && !IsFinished)
        {
            throw new InvalidOperationException("An active game cannot be overwritten; finish it first (TTT-BR-005).");
        }

        Array.Clear(_board);
        _activeMark = Mark.X;
        _result = GameResult.InProgress;
        _started = true;
    }

    /// <summary>Plays an attributed move. Rejection order is fixed: wrong mark, invalid coordinate, occupied cell.</summary>
    /// <param name="actor">The mark the attempt is attributed to.</param>
    /// <param name="coordinate">The targeted cell.</param>
    /// <returns>The attempt outcome; a rejection preserves board, turn and result.</returns>
    public MoveAttempt Play(Mark actor, CellCoordinate coordinate)
    {
        if (!_started || IsFinished)
        {
            return Reject(RejectionReason.NoActiveGame);
        }

        if (actor != _activeMark || actor == Mark.None)
        {
            return Reject(RejectionReason.WrongMark);
        }

        if (_board[coordinate.Column, coordinate.Row] != Mark.None)
        {
            return Reject(RejectionReason.OccupiedCell);
        }

        _board[coordinate.Column, coordinate.Row] = actor;
        var lines = WinningLines.LinesCompletedBy(actor, this);
        if (lines.Count > 0)
        {
            _result = GameResult.Win(actor, lines);
            _activeMark = Mark.None;
            return new MoveAttempt(true, null, _result, Mark.None);
        }

        if (BoardIsFull())
        {
            _result = GameResult.Draw();
            _activeMark = Mark.None;
            return new MoveAttempt(true, null, _result, Mark.None);
        }

        _activeMark = actor.OpponentOf();
        return new MoveAttempt(true, null, _result, _activeMark);
    }

    /// <summary>Plays an attributed move given as coordinate text (for example A1).</summary>
    /// <param name="actor">The mark the attempt is attributed to.</param>
    /// <param name="coordinateText">The coordinate text; wrong-mark attribution is checked first.</param>
    /// <returns>The attempt outcome.</returns>
    public MoveAttempt Play(Mark actor, string? coordinateText)
    {
        if (!_started || IsFinished)
        {
            return Reject(RejectionReason.NoActiveGame);
        }

        if (actor != _activeMark || actor == Mark.None)
        {
            return Reject(RejectionReason.WrongMark);
        }

        if (!CellCoordinate.TryParse(coordinateText, out var coordinate))
        {
            return Reject(RejectionReason.InvalidCoordinate);
        }

        return Play(actor, coordinate);
    }

    private MoveAttempt Reject(RejectionReason reason) => new(false, reason, _result, ActiveMark);

    private bool BoardIsFull()
    {
        for (var column = 0; column < CellCoordinate.Size; column++)
        {
            for (var row = 0; row < CellCoordinate.Size; row++)
            {
                if (_board[column, row] == Mark.None)
                {
                    return false;
                }
            }
        }

        return true;
    }
}
