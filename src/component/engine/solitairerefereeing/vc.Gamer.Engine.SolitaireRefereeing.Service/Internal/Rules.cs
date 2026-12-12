using vc.Gamer.Engine.SolitaireRefereeing.Contract;

namespace vc.Gamer.Engine.SolitaireRefereeing.Service.Internal;

/// <summary>The placement rules and the position tests shared by move checking and stuck detection.</summary>
internal static class Rules
{
    public static bool CanStack(SolitaireCard lower, SolitaireCard upper) =>
        lower.Rank == upper.Rank + 1 && Cards.IsRed(lower.Suit) != Cards.IsRed(upper.Suit);

    public static bool CanBuildOnTableau(IReadOnlyList<SolitaireTableauCard> pile, SolitaireCard first) =>
        pile.Count == 0
            ? first.Rank == Cards.King
            : pile[^1] is { FaceUp: true } top && CanStack(top.Card, first);

    public static bool CanFound(IReadOnlyList<SolitaireCard> foundation, SolitaireCard card) =>
        foundation.Count == 0
            ? card.Rank == 1
            : foundation[^1].Suit == card.Suit && foundation[^1].Rank + 1 == card.Rank;

    /// <summary>The lowest index from which the pile's cards form one face-up descending alternating run to the top.</summary>
    public static int RunStart(IReadOnlyList<SolitaireTableauCard> pile)
    {
        if (pile.Count == 0 || !pile[^1].FaceUp)
        {
            return pile.Count;
        }

        int start = pile.Count - 1;
        while (start > 0 && pile[start - 1].FaceUp && CanStack(pile[start - 1].Card, pile[start].Card))
        {
            start--;
        }

        return start;
    }

    public static bool CanDraw(Board board) =>
        board.Stock.Count > 0 || (board.Waste.Count > 0 && board.Pass < SolitaireDeck.PassLimit);

    public static bool IsWon(Board board) => board.Foundations.Sum(pile => pile.Count) == SolitaireDeck.Size;

    public static SolitairePhase PhaseOf(Board board) =>
        IsWon(board) ? SolitairePhase.Won : CanDraw(board) || HasProductiveMove(board) ? SolitairePhase.InPlay : SolitairePhase.Stuck;

    /// <summary>
    /// Whether some legal move does more than shuffle cards: a move to a foundation, from the waste to the tableau, or between
    /// tableau piles that turns a face-down card up or empties a pile onto another pile. Moving a King-led run into an empty
    /// pile when nothing lies beneath it, rearranging face-up cards alone, and taking a card back from a foundation never count,
    /// otherwise a position with such a move could never be stuck.
    /// </summary>
    public static bool HasProductiveMove(Board board)
    {
        if (board.Waste.Count > 0)
        {
            SolitaireCard top = board.Waste[^1];
            if (board.Foundations.Any(foundation => CanFound(foundation, top)) || board.Tableau.Any(pile => CanBuildOnTableau(pile, top)))
            {
                return true;
            }
        }

        for (int source = 0; source < board.Tableau.Count; source++)
        {
            List<SolitaireTableauCard> pile = board.Tableau[source];
            int runStart = RunStart(pile);
            if (runStart == pile.Count)
            {
                continue;
            }

            if (board.Foundations.Any(foundation => CanFound(foundation, pile[^1].Card)))
            {
                return true;
            }

            for (int start = runStart; start < pile.Count; start++)
            {
                bool exposes = start > 0 && !pile[start - 1].FaceUp;
                bool empties = start == 0;
                for (int destination = 0; destination < board.Tableau.Count; destination++)
                {
                    List<SolitaireTableauCard> target = board.Tableau[destination];
                    if (destination != source && CanBuildOnTableau(target, pile[start].Card) && (exposes || (empties && target.Count > 0)))
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }
}
