namespace Gamer.Games.TicTacToe;

/// <summary>
/// Why an attempt was rejected. A rejection preserves board, turn and result (TTT-BR-006).
/// The order of the first three reasons is fixed by the requirements state table:
/// wrong mark, invalid coordinate, occupied cell.
/// </summary>
public enum RejectionReason
{
    /// <summary>The attempt named the wrong mark for the active turn.</summary>
    WrongMark = 0,

    /// <summary>The coordinate is not a board position.</summary>
    InvalidCoordinate = 1,

    /// <summary>The cell already bears a mark.</summary>
    OccupiedCell = 2,

    /// <summary>No game is active: the session has not been started, or it has ended. Further moves cannot alter it.</summary>
    NoActiveGame = 3,
}
