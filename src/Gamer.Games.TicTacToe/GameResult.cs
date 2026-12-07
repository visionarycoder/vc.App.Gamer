namespace Gamer.Games.TicTacToe;

/// <summary>One winning line: three cells in one complete row, column or main diagonal bearing the same mark.</summary>
/// <param name="Mark">The mark that completed the line.</param>
/// <param name="Cells">The three cells, in reading order left to right or top to bottom.</param>
public readonly record struct WinningLine(Mark Mark, IReadOnlyList<CellCoordinate> Cells);

/// <summary>
/// The result state reported by the Tic-Tac-Toe rules: in progress, a win for one role, or a draw.
/// A finished game has exactly one result and no active player.
/// </summary>
public sealed record GameResult
{
    /// <summary>The kind of result.</summary>
    public required ResultKind Kind { get; init; }

    /// <summary>The winning role, or null for a draw or an in-progress game.</summary>
    public Mark? Winner { get; init; }

    /// <summary>Every winning line completed by the winning mark; empty unless the kind is Win.</summary>
    public IReadOnlyList<WinningLine> Lines { get; init; } = [];

    /// <summary>An in-progress result: no winner, no lines.</summary>
    public static GameResult InProgress { get; } = new() { Kind = ResultKind.InProgress };

    /// <summary>Builds a win result for one role with its completed lines.</summary>
    /// <param name="winner">The winning role.</param>
    /// <param name="lines">The completed winning lines.</param>
    /// <returns>The win result.</returns>
    public static GameResult Win(Mark winner, IReadOnlyList<WinningLine> lines) =>
        new() { Kind = ResultKind.Win, Winner = winner, Lines = lines };

    /// <summary>Builds a draw result: the board is full and neither player has won.</summary>
    /// <returns>The draw result.</returns>
    public static GameResult Draw() => new() { Kind = ResultKind.Draw };
}

/// <summary>The terminal kinds a Tic-Tac-Toe game can report.</summary>
public enum ResultKind
{
    /// <summary>Play is active; X and O have equal counts or X has one additional mark.</summary>
    InProgress = 0,

    /// <summary>One role completed at least one winning line. Victory is evaluated first (TTT-BR-004).</summary>
    Win = 1,

    /// <summary>All nine cells are occupied and neither player has won.</summary>
    Draw = 2,
}
