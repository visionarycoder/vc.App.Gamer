namespace vc.Gamer.Manager.GinRummySession.Contract;

public enum GinSessionSuit
{
    Clubs,
    Diamonds,
    Hearts,
    Spades,
}

/// <summary>The two unnamed players of one device.</summary>
public enum GinSessionPlayer
{
    One,
    Two,
}

public enum GinSessionPhase
{
    NoGame,

    /// <summary>A hand is being played.</summary>
    InPlay,

    /// <summary>A hand is finished and the game continues with another hand.</summary>
    HandOver,

    /// <summary>A player has reached the target score.</summary>
    GameOver,
}

public enum GinSessionStage
{
    /// <summary>The active player must draw from the stock or the discard pile.</summary>
    Draw,

    /// <summary>The active player must discard, alone or with a knock or gin.</summary>
    Discard,
}

public enum GinSessionResultKind
{
    Knock,
    Gin,
    Undercut,
    Tie,
    Draw,
}

public enum GinSessionDrawSource
{
    Stock,
    Discard,
}
