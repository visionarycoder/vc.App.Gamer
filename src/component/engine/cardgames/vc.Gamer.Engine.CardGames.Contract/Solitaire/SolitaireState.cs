namespace vc.Gamer.Engine.CardGames.Contract.Solitaire;

/// <summary>
/// An immutable game position. Stock: index 0 is drawn next. Waste, foundation and tableau piles: the last entry is the top.
/// Obtain states only from <see cref="NoGame"/> and the Engine operations.
/// </summary>
public sealed record SolitaireState(
    SolitairePhase Phase,
    int Pass,
    IReadOnlyList<SolitaireCard> Stock,
    IReadOnlyList<SolitaireCard> Waste,
    IReadOnlyList<IReadOnlyList<SolitaireTableauCard>> Tableau,
    IReadOnlyList<IReadOnlyList<SolitaireCard>> Foundations)
{
    /// <summary>The position before any game has started.</summary>
    public static SolitaireState NoGame { get; } = new(SolitairePhase.NoGame, 0, [], [], [], []);
}
