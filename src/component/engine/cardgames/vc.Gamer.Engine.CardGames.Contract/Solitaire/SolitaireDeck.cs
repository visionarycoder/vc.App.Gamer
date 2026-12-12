namespace vc.Gamer.Engine.CardGames.Contract.Solitaire;

/// <summary>Fixed facts of the game.</summary>
public static class SolitaireDeck
{
    public const int Size = 52;
    public const int TableauPiles = 7;
    public const int Foundations = 4;

    /// <summary>Passes through the stock: the first run is pass 1 and the waste turns over after passes 1 and 2 (ADR-021).</summary>
    public const int PassLimit = 3;
}
