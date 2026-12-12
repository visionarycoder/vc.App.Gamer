using System.Globalization;
using vc.Gamer.Engine.FiveCardStudRefereeing.Contract;

namespace vc.Gamer.Engine.FiveCardStudRefereeing.Service.Internal;

internal static class Cards
{
    private const string RankSymbols = "A23456789TJQK";
    private const string SuitSymbols = "CDHS";
    private static readonly string[] RankNames = ["Ace", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Jack", "Queen", "King"];
    private static readonly string[] SuitGlyphs = ["\u2663", "\u2666", "\u2665", "\u2660"];

    public static StudCard AtIndex(int index) => new((index % 13) + 1, (StudSuit)(index / 13));

    public static bool IsValid(StudCard? card) => card is { Rank: >= 1 and <= 13 } && Enum.IsDefined(card.Suit);

    public static string Token(StudCard card) => $"{RankSymbols[card.Rank - 1]}{SuitSymbols[(int)card.Suit]}";

    public static bool TryParse(string token, out StudCard card)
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

        card = new StudCard(rank + 1, (StudSuit)suit);
        return true;
    }

    /// <summary>The singular name of a comparison rank (Ace high as 14 or low as 1).</summary>
    public static string RankName(int rank) => RankNames[rank is 14 ? 0 : rank - 1];

    public static string Plural(int rank) => rank == 6 ? "Sixes" : RankName(rank) + "s";

    public static StudCardView ViewOf(StudCard card) => new(
        card,
        (card.Rank is 1 or > 10 ? RankSymbols[card.Rank - 1].ToString() : card.Rank.ToString(CultureInfo.InvariantCulture)) + SuitGlyphs[(int)card.Suit],
        $"{RankNames[card.Rank - 1]} of {card.Suit}");
}
