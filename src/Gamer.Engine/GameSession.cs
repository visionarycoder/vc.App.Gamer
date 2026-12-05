namespace Gamer.Engine;

/// <summary>
/// The lifecycle state of a client session: no game yet, a game in progress, or
/// a finished game waiting for a fresh start.
/// </summary>
public enum SessionState
{
    /// <summary>No game exists yet; move attempts are rejected.</summary>
    NoGame,

    /// <summary>A game is in progress and accepting moves.</summary>
    InProgress,

    /// <summary>The game has a result; only a fresh start is accepted.</summary>
    Finished,
}

/// <summary>
/// One client's view of Tic-Tac-Toe: holds the current game (or none), starts
/// new games, and forwards move attempts. A start request before the first game
/// is accepted; a start request while a game is in progress is rejected and the
/// in-progress game is preserved; a start after a finished result replaces the
/// finished game with a fresh, empty board and X to move.
/// </summary>
public sealed class GameSession
{
    private TicTacToeGame? _game;

    /// <summary>The current game, or null before the first start.</summary>
    public TicTacToeGame? Game => _game;

    /// <summary>Whether a game exists, is in progress, or is finished.</summary>
    public SessionState State => _game switch
    {
        null => SessionState.NoGame,
        { IsFinished: true } => SessionState.Finished,
        _ => SessionState.InProgress,
    };

    /// <summary>
    /// Starts a new game. Rejected with <see cref="RejectionReason.GameInProgress"/>
    /// while a game is still in progress, preserving that game.
    /// </summary>
    public MoveAttempt StartNewGame()
    {
        if (State == SessionState.InProgress)
        {
            return MoveAttempt.Rejected(RejectionReason.GameInProgress);
        }

        _game = TicTacToeGame.Start();
        return MoveAttempt.Accepted;
    }

    /// <summary>
    /// Attempts a move. Rejected with <see cref="RejectionReason.NoGame"/> before
    /// the first game has been started.
    /// </summary>
    public MoveAttempt TryMove(string? moveText, Mark? attributed = null)
        => _game?.TryMove(moveText, attributed)
            ?? MoveAttempt.Rejected(RejectionReason.NoGame);

    /// <summary>The current game, rejected with <see cref="RejectionReason.NoGame"/> when none exists.</summary>
    public TicTacToeGame RequireGame()
        => _game ?? throw new InvalidOperationException(RejectionReason.NoGame.ToString());
}
