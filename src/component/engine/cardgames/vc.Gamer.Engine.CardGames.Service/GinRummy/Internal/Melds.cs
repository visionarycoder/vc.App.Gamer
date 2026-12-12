using vc.Gamer.Engine.CardGames.Contract.GinRummy;

namespace vc.Gamer.Engine.CardGames.Service.GinRummy.Internal;

internal static class Melds
{
    /// <summary>Searches every set of disjoint melds and keeps the first arrangement with the fewest deadwood points.</summary>
    public static GinAnalysis Best(IReadOnlyList<GinCard> hand)
    {
        GinCard[] cards = [.. Cards.Sorted(hand)];
        List<int> candidates = Candidates(cards);
        int bestUsed = 0;
        int bestPoints = Points(cards, 0);
        List<int> bestMelds = [];
        List<int> chosen = [];

        void Search(int start, int used)
        {
            int points = Points(cards, used);
            if (points < bestPoints)
            {
                bestPoints = points;
                bestUsed = used;
                bestMelds = [.. chosen];
            }

            for (int i = start; i < candidates.Count; i++)
            {
                if ((candidates[i] & used) != 0)
                {
                    continue;
                }

                chosen.Add(candidates[i]);
                Search(i + 1, used | candidates[i]);
                chosen.RemoveAt(chosen.Count - 1);
            }
        }

        Search(0, 0);
        return new GinAnalysis(
            [.. bestMelds.Select(mask => (IReadOnlyList<GinCard>)[.. Select(cards, mask)])],
            [.. cards.Where((_, index) => (bestUsed & (1 << index)) == 0)],
            bestPoints);
    }

    private static IEnumerable<GinCard> Select(GinCard[] cards, int mask) => cards.Where((_, index) => (mask & (1 << index)) != 0);

    private static int Points(GinCard[] cards, int used)
    {
        int points = 0;
        for (int i = 0; i < cards.Length; i++)
        {
            if ((used & (1 << i)) == 0)
            {
                points += Cards.Points(cards[i]);
            }
        }

        return points;
    }

    private static List<int> Candidates(GinCard[] cards)
    {
        List<int> melds = [];
        foreach (IGrouping<int, int> rank in Enumerable.Range(0, cards.Length).GroupBy(index => cards[index].Rank).Where(group => group.Count() >= 3))
        {
            int[] indexes = [.. rank];
            for (int subset = 1; subset < 1 << indexes.Length; subset++)
            {
                int mask = 0;
                for (int bit = 0; bit < indexes.Length; bit++)
                {
                    if ((subset & (1 << bit)) != 0)
                    {
                        mask |= 1 << indexes[bit];
                    }
                }

                if (int.PopCount(mask) >= 3)
                {
                    melds.Add(mask);
                }
            }
        }

        // Cards are sorted by suit then rank, so a run is a stretch of neighbours with consecutive ranks.
        for (int start = 0; start < cards.Length; start++)
        {
            int mask = 1 << start;
            for (int end = start + 1; end < cards.Length && cards[end].Suit == cards[start].Suit && cards[end].Rank == cards[end - 1].Rank + 1; end++)
            {
                mask |= 1 << end;
                if (end - start >= 2)
                {
                    melds.Add(mask);
                }
            }
        }

        return melds;
    }
}
