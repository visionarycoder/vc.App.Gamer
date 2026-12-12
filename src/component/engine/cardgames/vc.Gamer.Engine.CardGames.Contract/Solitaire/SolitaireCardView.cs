namespace vc.Gamer.Engine.CardGames.Contract.Solitaire;

/// <summary>
/// A card as a viewer sees it. A face-down card has no <paramref name="Card"/>. <paramref name="Name"/> is the accessible
/// name such as "Seven of Hearts" or "face-down card"; <paramref name="Label"/> is the short form such as "7♥".
/// </summary>
public sealed record SolitaireCardView(SolitaireCard? Card, bool FaceUp, string Label, string Name);
