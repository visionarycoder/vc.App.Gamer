using vc.Gamer.Engine.CardGames.Contract.Solitaire;

namespace vc.Gamer.Engine.CardGames.Service.Solitaire.Internal;

internal static class SnapshotText
{
    public static string Write(SolitaireState state) => string.Join(
        ';',
        $"pass={state.Pass}",
        $"stock={JoinCards(state.Stock)}",
        $"waste={JoinCards(state.Waste)}",
        $"found={string.Join('|', state.Foundations.Select(JoinCards))}",
        $"tab={string.Join('|', state.Tableau.Select(pile => string.Join(' ', pile.Select(entry => (entry.FaceUp ? string.Empty : "*") + Cards.Token(entry.Card)))))}");

    public static Board? Read(string text)
    {
        string[] parts = text.Split(';');
        if (parts.Length != 5
            || !parts[0].StartsWith("pass=", StringComparison.Ordinal)
            || !int.TryParse(parts[0].AsSpan(5), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out int pass)
            || pass is < 1 or > SolitaireDeck.PassLimit
            || !TryCards(parts[1], "stock=", out List<SolitaireCard>? stock)
            || !TryCards(parts[2], "waste=", out List<SolitaireCard>? waste)
            || !TryPiles(parts[3], "found=", SolitaireDeck.Foundations, out string[]? found)
            || !TryPiles(parts[4], "tab=", SolitaireDeck.TableauPiles, out string[]? tab))
        {
            return null;
        }

        Board board = Board.Empty(pass);
        board.Stock.AddRange(stock);
        board.Waste.AddRange(waste);
        for (int i = 0; i < found.Length; i++)
        {
            if (!TryCards(found[i], string.Empty, out List<SolitaireCard>? cards))
            {
                return null;
            }

            board.Foundations[i].AddRange(cards);
        }

        for (int i = 0; i < tab.Length; i++)
        {
            foreach (string token in tab[i].Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                bool faceUp = token[0] != '*';
                if (!Cards.TryParse(faceUp ? token : token[1..], out SolitaireCard? card))
                {
                    return null;
                }

                board.Tableau[i].Add(new SolitaireTableauCard(card, faceUp));
            }
        }

        return IsPlausible(board) ? board : null;
    }

    private static bool IsPlausible(Board board)
    {
        IEnumerable<SolitaireCard> all = [.. board.Stock, .. board.Waste, .. board.Foundations.SelectMany(pile => pile), .. board.Tableau.SelectMany(pile => pile.Select(entry => entry.Card))];
        if (all.Distinct().Count() != SolitaireDeck.Size || all.Count() != SolitaireDeck.Size)
        {
            return false;
        }

        foreach (List<SolitaireCard> foundation in board.Foundations)
        {
            for (int i = 0; i < foundation.Count; i++)
            {
                if (foundation[i].Rank != i + 1 || foundation[i].Suit != foundation[0].Suit)
                {
                    return false;
                }
            }
        }

        // Face-down cards lie beneath the face-up ones, and a non-empty pile shows its top card.
        return board.Tableau.All(pile => pile.Count == 0 || (pile[^1].FaceUp && pile.SkipWhile(entry => !entry.FaceUp).All(entry => entry.FaceUp)));
    }

    private static string JoinCards(IEnumerable<SolitaireCard> cards) => string.Join(' ', cards.Select(Cards.Token));

    private static bool TryCards(string part, string key, out List<SolitaireCard> cards)
    {
        cards = [];
        if (!part.StartsWith(key, StringComparison.Ordinal))
        {
            return false;
        }

        foreach (string token in part[key.Length..].Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (!Cards.TryParse(token, out SolitaireCard? card))
            {
                return false;
            }

            cards.Add(card);
        }

        return true;
    }

    private static bool TryPiles(string part, string key, int count, out string[] piles)
    {
        piles = part.StartsWith(key, StringComparison.Ordinal) ? part[key.Length..].Split('|') : [];
        return piles.Length == count;
    }
}
