namespace vc.Gamer.Engine.GinRummyRefereeing.Contract;

public enum GinPhase
{
    NoGame,

    /// <summary>A hand is being played.</summary>
    InPlay,

    /// <summary>A hand is finished and the game continues with another hand.</summary>
    HandOver,

    /// <summary>A player has reached the target score.</summary>
    GameOver,
}

/// <summary>The two unnamed players of one device.</summary>
public enum GinPlayer
{
    One,
    Two,
}

public enum GinStage
{
    /// <summary>The active player must draw from the stock or the discard pile.</summary>
    Draw,

    /// <summary>The active player holds 11 cards and must discard one, alone or with a knock or gin.</summary>
    Discard,
}

public enum GinResultKind
{
    Knock,
    Gin,
    Undercut,

    /// <summary>A knock where both players hold equal deadwood: nobody scores.</summary>
    Tie,

    /// <summary>The stock ran out: nobody scores.</summary>
    Draw,
}

/// <summary>A discard and who discarded it; <paramref name="By"/> is null for the card turned up at the deal.</summary>
public sealed record GinDiscard(GinCard Card, GinPlayer? By);

/// <summary>The result of a finished hand: who knocked or ginned, who scored and how many points.</summary>
public sealed record GinHandResult(GinResultKind Kind, GinPlayer? Knocker, GinPlayer? Scorer, int Points);

/// <summary>
/// An immutable game position. Hands are kept sorted by suit then rank. Stock: index 0 is drawn next. Discards: the last entry
/// is the top. <paramref name="Revealed"/> is true once the active player has confirmed the hand-over and until their discard.
/// Obtain states only from <see cref="NoGame"/> and the Engine operations.
/// </summary>
public sealed record GinState(
    GinPhase Phase,
    GinPlayer Dealer,
    GinPlayer Active,
    GinStage Stage,
    bool Revealed,
    IReadOnlyList<GinCard> HandOne,
    IReadOnlyList<GinCard> HandTwo,
    IReadOnlyList<GinCard> Stock,
    IReadOnlyList<GinDiscard> Discards,
    int ScoreOne,
    int ScoreTwo,
    GinHandResult? Result)
{
    /// <summary>The position before any game has started.</summary>
    public static GinState NoGame { get; } = new(GinPhase.NoGame, GinPlayer.Two, GinPlayer.One, GinStage.Draw, false, [], [], [], [], 0, 0, null);
}
