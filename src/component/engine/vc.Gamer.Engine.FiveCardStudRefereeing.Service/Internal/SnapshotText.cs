using vc.Gamer.Engine.FiveCardStudRefereeing.Contract;

namespace vc.Gamer.Engine.FiveCardStudRefereeing.Service.Internal;

internal static class SnapshotText
{
    public static string Write(StudState state) =>
        $"phase={(state.Phase == StudPhase.Showdown ? "showdown" : "dealt")};one={Join(state.PlayerOne)};two={Join(state.PlayerTwo)}";

    public static StudState? Read(string text)
    {
        string[] parts = text.Split(';');
        if (parts.Length != 3
            || (parts[0] != "phase=dealt" && parts[0] != "phase=showdown")
            || !TryHand(parts[1], "one=", out List<StudCard>? one)
            || !TryHand(parts[2], "two=", out List<StudCard>? two)
            || one.Concat(two).Distinct().Count() != 2 * StudDeck.HandSize)
        {
            return null;
        }

        return new StudState(parts[0] == "phase=showdown" ? StudPhase.Showdown : StudPhase.Dealt, one, two);
    }

    private static string Join(IReadOnlyList<StudCard> cards) => string.Join(' ', cards.Select(Cards.Token));

    private static bool TryHand(string part, string prefix, out List<StudCard> cards)
    {
        cards = [];
        if (!part.StartsWith(prefix, StringComparison.Ordinal))
        {
            return false;
        }

        foreach (string token in part[prefix.Length..].Split(' '))
        {
            if (!Cards.TryParse(token, out StudCard? card))
            {
                return false;
            }

            cards.Add(card);
        }

        return cards.Count == StudDeck.HandSize;
    }
}
