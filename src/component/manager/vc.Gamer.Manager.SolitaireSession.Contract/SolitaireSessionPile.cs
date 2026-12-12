namespace vc.Gamer.Manager.SolitaireSession.Contract;

public enum SolitaireSessionPileKind
{
    Waste,
    Tableau,
    Foundation,
}

/// <summary>A pile by kind and zero-based index: tableau 0 to 6, foundation 0 to 3, waste always 0. The rules reject anything else.</summary>
public sealed record SolitaireSessionPile(SolitaireSessionPileKind Kind, int Index)
{
    public static SolitaireSessionPile Waste { get; } = new(SolitaireSessionPileKind.Waste, 0);

    public static SolitaireSessionPile Tableau(int index) => new(SolitaireSessionPileKind.Tableau, index);

    public static SolitaireSessionPile Foundation(int index) => new(SolitaireSessionPileKind.Foundation, index);
}
