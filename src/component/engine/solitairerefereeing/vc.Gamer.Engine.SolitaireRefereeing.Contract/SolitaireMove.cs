namespace vc.Gamer.Engine.SolitaireRefereeing.Contract;

public enum SolitaireMoveKind
{
    Draw,
    MoveCards,
}

/// <summary>A draw, or a request to move <paramref name="Count"/> cards from <paramref name="Source"/> to <paramref name="Destination"/>.</summary>
public sealed record SolitaireMove(SolitaireMoveKind Kind, SolitairePile? Source, SolitairePile? Destination, int Count)
{
    public static SolitaireMove Draw { get; } = new(SolitaireMoveKind.Draw, null, null, 0);

    public static SolitaireMove Move(SolitairePile source, SolitairePile destination, int count = 1) =>
        new(SolitaireMoveKind.MoveCards, source, destination, count);
}
