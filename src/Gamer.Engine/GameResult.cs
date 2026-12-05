namespace Gamer.Engine;

/// <summary>The single result of a finished game. A finished game has exactly one result.</summary>
public enum GameResult
{
    /// <summary>X completed a winning line.</summary>
    XWon,

    /// <summary>O completed a winning line.</summary>
    OWon,

    /// <summary>All nine cells are occupied and neither mark completed a line.</summary>
    Draw,
}
