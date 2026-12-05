namespace Gamer.Engine;

/// <summary>
/// Why a move attempt or start request was rejected. Move reasons are reported
/// in the fixed decision order required by the state transition table: wrong
/// mark, invalid coordinate, occupied cell, then game finished.
/// </summary>
public enum RejectionReason
{
    /// <summary>The attempt arrived while no game exists yet.</summary>
    NoGame,

    /// <summary>The attempt was explicitly attributed to the inactive mark.</summary>
    WrongMark,

    /// <summary>The coordinate does not name a cell of the board.</summary>
    InvalidCoordinate,

    /// <summary>The named cell already holds a mark.</summary>
    OccupiedCell,

    /// <summary>The game already has a result; no further moves are accepted.</summary>
    GameFinished,

    /// <summary>A start request arrived while a game is still in progress; the in-progress game is preserved.</summary>
    GameInProgress,
}
