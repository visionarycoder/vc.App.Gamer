using vc.Gamer.Engine.CardGames.Contract.GinRummy;

namespace vc.Gamer.Engine.CardGames.Service.GinRummy.Internal;

internal static class Cards
{
    private const string RankSymbols = "A23456789TJQK";
    private const string SuitSymbols = "CDHS";
    private static readonly string[] RankNames = ["Ace", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Jack", "Queen", "King"];
    private static readonly string[] SuitGlyphs = ["\u2663", "\u2666", "\u2665", "\u2660"];

    public static GinCard AtIndex(int index) => new((index % 13) + 1, (GinSuit)(index / 13));

    public static bool IsValid(GinCard? card) => card is { Rank: >= 1 and <= 13, Suit: >= GinSuit.Clubs and <= GinSuit.Spades };

    public static int Points(GinCard card) => Math.Min(card.Rank, 10);

    public static List<GinCard> Sorted(IEnumerable<GinCard> cards) => [.. cards.OrderBy(card => card.Suit).ThenBy(card => card.Rank)];

    public static GinPlayer Opponent(GinPlayer player) => player == GinPlayer.One ? GinPlayer.Two : GinPlayer.One;

    public static string Token(GinCard card) => $"{RankSymbols[card.Rank - 1]}{SuitSymbols[(int)card.Suit]}";

    public static bool TryParse(string token, out GinCard card)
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

        card = new GinCard(rank + 1, (GinSuit)suit);
        return true;
    }

    public static string Name(GinCard card) => $"{RankNames[card.Rank - 1]} of {card.Suit}";

    public static string PlayerName(GinPlayer player) => player == GinPlayer.One ? "Player One" : "Player Two";

    public static GinCardView ViewOf(GinCard card) =>
        new(card, (card.Rank is 1 or > 10 ? RankSymbols[card.Rank - 1].ToString() : card.Rank.ToString(System.Globalization.CultureInfo.InvariantCulture)) + SuitGlyphs[(int)card.Suit], Name(card));
}
