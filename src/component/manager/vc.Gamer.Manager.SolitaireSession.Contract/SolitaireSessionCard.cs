namespace vc.Gamer.Manager.SolitaireSession.Contract;

/// <summary>
/// A card as the player sees it. A face-down card has no <paramref name="Suit"/> and rank 0. <paramref name="Name"/> is the
/// accessible name such as "Seven of Hearts" or "face-down card"; <paramref name="Label"/> is the short form such as "7♥".
/// </summary>
public sealed record SolitaireSessionCard(bool FaceUp, int Rank, SolitaireSessionSuit? Suit, string Label, string Name);
