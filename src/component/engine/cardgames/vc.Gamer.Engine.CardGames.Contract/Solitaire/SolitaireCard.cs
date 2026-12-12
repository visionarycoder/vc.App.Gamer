namespace vc.Gamer.Engine.CardGames.Contract.Solitaire;

/// <summary>A playing card; <paramref name="Rank"/> is 1 (Ace) to 13 (King).</summary>
public sealed record SolitaireCard(int Rank, SolitaireSuit Suit);
