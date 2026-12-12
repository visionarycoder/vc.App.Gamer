namespace vc.Gamer.Engine.CardGames.Contract.Solitaire;

/// <summary>A pile by kind and zero-based index: tableau 0 to 6, foundation 0 to 3, waste always 0. Any value may be submitted; the Engine rejects the rest.</summary>
public sealed record SolitairePile(SolitairePileKind Kind, int Index)
{
    public static SolitairePile Waste { get; } = new(SolitairePileKind.Waste, 0);

    public static SolitairePile Tableau(int index) => new(SolitairePileKind.Tableau, index);

    public static SolitairePile Foundation(int index) => new(SolitairePileKind.Foundation, index);
}
