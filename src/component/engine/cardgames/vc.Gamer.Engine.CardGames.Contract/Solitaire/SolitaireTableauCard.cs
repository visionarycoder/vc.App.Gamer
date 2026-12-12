namespace vc.Gamer.Engine.CardGames.Contract.Solitaire;

/// <summary>A card in a tableau pile and whether it is face up.</summary>
public sealed record SolitaireTableauCard(SolitaireCard Card, bool FaceUp);
