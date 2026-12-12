namespace vc.Gamer.Engine.FiveCardStudRefereeing.Contract;

public enum StudOutcomeKind
{
    PlayerOneWins,
    PlayerTwoWins,

    /// <summary>Equal ranks: the pot is split between both players (FCS-BR-003).</summary>
    Tie,
}

/// <summary>The result of a showdown. <paramref name="Reason"/> is one of <see cref="StudOutcomeReasons"/>.</summary>
public sealed record StudOutcome(StudOutcomeKind Kind, string Reason);

public static class StudOutcomeReasons
{
    public const string HigherCategory = "HigherCategory";
    public const string HigherKickers = "HigherKickers";

    /// <summary>Both hands have the same category and ranks; suits do not break the tie.</summary>
    public const string EqualHands = "EqualHands";
}

/// <summary>Both hand values and the outcome that follows from them.</summary>
public sealed record StudShowdownResult(StudHandValue PlayerOne, StudHandValue PlayerTwo, StudOutcome Outcome);
