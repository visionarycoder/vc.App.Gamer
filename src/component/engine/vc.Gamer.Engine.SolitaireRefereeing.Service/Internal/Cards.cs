using vc.Gamer.Engine.SolitaireRefereeing.Contract;

namespace vc.Gamer.Engine.SolitaireRefereeing.Service.Internal;

internal static class Cards
{
    public const int King = 13;

    private const string RankSymbols = "A23456789TJQK";
    private const string SuitSymbols = "CDHS";
    private static readonly string[] RankNames = ["Ace", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Jack", "Queen", "King"];
    private static readonly string[] SuitGlyphs = ["\u2663", "\u2666", "\u2665", "\u2660"];

    public static SolitaireCard AtIndex(int index) => new((index % King) + 1, (SolitaireSuit)(index / King));

    public static bool IsRed(SolitaireSuit suit) => suit is SolitaireSuit.Diamonds or SolitaireSuit.Hearts;

    public static string Token(SolitaireCard card) => $"{RankSymbols[card.Rank - 1]}{SuitSymbols[(int)card.Suit]}";

    public static bool TryParse(string token, out SolitaireCard card)
    {
        card = null!;
        if (token.Length != 2)
        {
            return false;
        }

        int rank = RankSymbols.IndexOf(token[0], StringComparison.Ordinal);
        int suit = SuitSymbols.IndexOf(token[1], StringComparison.Ordinal);
        if (rank < 0 || suit < 0)
        {
            return false;
        }

        card = new SolitaireCard(rank + 1, (SolitaireSuit)suit);
        return true;
    }

    public static string Name(SolitaireCard card) => $"{RankNames[card.Rank - 1]} of {card.Suit}";

    public static SolitaireCardView ViewOf(SolitaireCard card) =>
        new(card, true, (card.Rank is 1 or > 10 ? RankSymbols[card.Rank - 1].ToString() : card.Rank.ToString(System.Globalization.CultureInfo.InvariantCulture)) + SuitGlyphs[(int)card.Suit], Name(card));

    public static SolitaireCardView FaceDownView { get; } = new(null, false, "?", "face-down card");
}
