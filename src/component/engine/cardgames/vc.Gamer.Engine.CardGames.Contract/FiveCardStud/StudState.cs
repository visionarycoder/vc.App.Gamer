namespace vc.Gamer.Engine.CardGames.Contract.FiveCardStud;

public enum StudPhase
{
    NoGame,

    /// <summary>Both hands are dealt face up and the showdown has not been called.</summary>
    Dealt,

    /// <summary>The hands are ranked and the result is known; a new deal is allowed.</summary>
    Showdown,
}

/// <summary>An immutable position. Obtain states only from <see cref="NoGame"/> and the Engine operations.</summary>
public sealed record StudState(StudPhase Phase, IReadOnlyList<StudCard> PlayerOne, IReadOnlyList<StudCard> PlayerTwo)
{
    /// <summary>The position before any hand has been dealt.</summary>
    public static StudState NoGame { get; } = new(StudPhase.NoGame, [], []);
}

/// <summary>A player's cards as shown; <paramref name="Value"/> is set only once the showdown has happened.</summary>
public sealed record StudHandView(IReadOnlyList<StudCardView> Cards, StudHandValue? Value);

/// <summary>What a viewer may see: both hands, the outcome after the showdown, and a status sentence.</summary>
public sealed record StudView(StudPhase Phase, StudHandView PlayerOne, StudHandView PlayerTwo, StudOutcome? Outcome, string Status);
