using vc.Gamer.Engine.CardGames.Contract.FiveCardStud;

namespace vc.Gamer.Engine.CardGames.Service.FiveCardStud.Internal;

internal static class HandEvaluator
{
    private const int AceHigh = 14;
    private const int FiveHigh = 5;

    /// <summary>Returns null unless <paramref name="cards"/> is exactly five valid, distinct cards.</summary>
    public static StudHandValue? Evaluate(IReadOnlyList<StudCard>? cards)
    {
        if (cards is null || cards.Count != StudDeck.HandSize || cards.Any(card => !Cards.IsValid(card)) || cards.Distinct().Count() != StudDeck.HandSize)
        {
            return null;
        }

        int[] ranks = [.. cards.Select(card => card.Rank == 1 ? AceHigh : card.Rank).Order().Reverse()];
        bool flush = cards.All(card => card.Suit == cards[0].Suit);
        bool wheel = ranks.SequenceEqual([AceHigh, 5, 4, 3, 2]);
        bool straight = wheel || (ranks.Distinct().Count() == StudDeck.HandSize && ranks[0] - ranks[4] == 4);
        int straightHigh = wheel ? FiveHigh : ranks[0];

        (int Rank, int Count)[] groups = [.. ranks.GroupBy(rank => rank).Select(group => (Rank: group.Key, Count: group.Count())).OrderByDescending(group => group.Count).ThenByDescending(group => group.Rank)];
        int[] ordered = [.. groups.Select(group => group.Rank)];

        if (straight)
        {
            return flush
                ? new StudHandValue(StudHandCategory.StraightFlush, [straightHigh], $"Straight flush, {Cards.RankName(straightHigh)} high")
                : new StudHandValue(StudHandCategory.Straight, [straightHigh], $"Straight, {Cards.RankName(straightHigh)} high");
        }

        return (groups[0].Count, groups.Length) switch
        {
            (4, _) => new StudHandValue(StudHandCategory.FourOfAKind, ordered, $"Four of a kind, {Cards.Plural(ordered[0])}"),
            (3, 2) => new StudHandValue(StudHandCategory.FullHouse, ordered, $"Full house, {Cards.Plural(ordered[0])} over {Cards.Plural(ordered[1])}"),
            _ when flush => new StudHandValue(StudHandCategory.Flush, ordered, $"Flush, {Cards.RankName(ordered[0])} high"),
            (3, _) => new StudHandValue(StudHandCategory.ThreeOfAKind, ordered, $"Three of a kind, {Cards.Plural(ordered[0])}"),
            (2, 3) => new StudHandValue(StudHandCategory.TwoPair, ordered, $"Two pair, {Cards.Plural(ordered[0])} and {Cards.Plural(ordered[1])}"),
            (2, _) => new StudHandValue(StudHandCategory.OnePair, ordered, $"One pair, {Cards.Plural(ordered[0])}"),
            _ => new StudHandValue(StudHandCategory.HighCard, ordered, $"High card, {Cards.RankName(ordered[0])}"),
        };
    }

    public static StudOutcome Decide(StudHandValue one, StudHandValue two)
    {
        if (one.Category != two.Category)
        {
            return new StudOutcome(one.Category > two.Category ? StudOutcomeKind.PlayerOneWins : StudOutcomeKind.PlayerTwoWins, StudOutcomeReasons.HigherCategory);
        }

        for (int i = 0; i < one.Ranks.Count; i++)
        {
            if (one.Ranks[i] != two.Ranks[i])
            {
                return new StudOutcome(one.Ranks[i] > two.Ranks[i] ? StudOutcomeKind.PlayerOneWins : StudOutcomeKind.PlayerTwoWins, StudOutcomeReasons.HigherKickers);
            }
        }

        return new StudOutcome(StudOutcomeKind.Tie, StudOutcomeReasons.EqualHands);
    }
}
