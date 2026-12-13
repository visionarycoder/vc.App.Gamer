using vc.Gamer.Engine.CardGames.Contract.Solitaire;
using vc.Gamer.Engine.CardGames.Service.Solitaire.Internal;
using vc.Ifx.Component;

namespace vc.Gamer.Engine.CardGames.Service.Solitaire;

public sealed class SolitaireRefereeingEngine : ISolitaireRefereeingEngine
{
    public ComponentResponse<SolitaireState> Start(SolitaireState current, IReadOnlyList<int> arrangement)
    {
        ArgumentNullException.ThrowIfNull(current);

        if (current.Phase == SolitairePhase.InPlay)
        {
            return Rejection.GameInProgress<SolitaireState>();
        }

        if (arrangement is null || arrangement.Count != SolitaireDeck.Size || !arrangement.Order().SequenceEqual(Enumerable.Range(0, SolitaireDeck.Size)))
        {
            return Rejection.InvalidArrangement<SolitaireState>();
        }

        Board board = Board.Empty(1);
        int next = 0;
        for (int pile = 0; pile < SolitaireDeck.TableauPiles; pile++)
        {
            for (int position = 0; position <= pile; position++)
            {
                board.Tableau[pile].Add(new SolitaireTableauCard(Cards.AtIndex(arrangement[next++]), position == pile));
            }
        }

        board.Stock.AddRange(arrangement.Skip(next).Select(Cards.AtIndex));
        return Succeed(board.ToState(Rules.PhaseOf(board)));
    }

    public ComponentResponse<SolitaireState> Apply(SolitaireState state, SolitaireMove move)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(move);

        if (state.Phase != SolitairePhase.InPlay)
        {
            return Rejection.NoActiveGame<SolitaireState>();
        }

        Board board = Board.From(state);
        ComponentResponse<SolitaireState>? rejected = move.Kind == SolitaireMoveKind.Draw ? Draw(board) : MoveCards(board, move);
        return rejected ?? Succeed(board.ToState(Rules.PhaseOf(board)));
    }

    public ComponentResponse<IReadOnlyList<SolitaireMove>> LegalMoves(SolitaireState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        if (state.Phase != SolitairePhase.InPlay)
        {
            return Rejection.NoActiveGame<IReadOnlyList<SolitaireMove>>();
        }

        // Candidates are tried against Apply, so the rules of play stay in one place.
        List<(SolitairePile Source, int MaxCount)> sources = [];
        if (state.Waste.Count > 0)
        {
            sources.Add((SolitairePile.Waste, 1));
        }

        for (int pile = 0; pile < state.Tableau.Count; pile++)
        {
            int faceUp = state.Tableau[pile].Count(entry => entry.FaceUp);
            if (faceUp > 0)
            {
                sources.Add((SolitairePile.Tableau(pile), faceUp));
            }
        }

        for (int pile = 0; pile < state.Foundations.Count; pile++)
        {
            if (state.Foundations[pile].Count > 0)
            {
                sources.Add((SolitairePile.Foundation(pile), 1));
            }
        }

        List<SolitairePile> destinations =
        [
            .. Enumerable.Range(0, SolitaireDeck.TableauPiles).Select(SolitairePile.Tableau),
            .. Enumerable.Range(0, SolitaireDeck.Foundations).Select(SolitairePile.Foundation),
        ];

        List<SolitaireMove> candidates = [SolitaireMove.Draw];
        foreach ((SolitairePile source, int maxCount) in sources)
        {
            foreach (SolitairePile destination in destinations)
            {
                for (int count = 1; count <= maxCount; count++)
                {
                    candidates.Add(SolitaireMove.Move(source, destination, count));
                }
            }
        }

        return Succeed<IReadOnlyList<SolitaireMove>>([.. candidates.Where(move => Apply(state, move).Success)]);
    }

    public ComponentResponse<SolitaireView> ViewOf(SolitaireState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        SolitaireOutcome? outcome = OutcomeOf(state);
        return Succeed(new SolitaireView(
            state.Pass,
            SolitaireDeck.PassLimit,
            state.Stock.Count,
            [.. state.Waste.Select(Cards.ViewOf)],
            [.. state.Tableau.Select(pile => (IReadOnlyList<SolitaireCardView>)[.. pile.Select(entry => entry.FaceUp ? Cards.ViewOf(entry.Card) : Cards.FaceDownView)])],
            [.. state.Foundations.Select(pile => (IReadOnlyList<SolitaireCardView>)[.. pile.Select(Cards.ViewOf)])],
            outcome,
            StatusOf(state, outcome)));
    }

    public ComponentResponse<string> Snapshot(SolitaireState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        return state.Phase == SolitairePhase.NoGame ? Rejection.NoActiveGame<string>() : Succeed(SnapshotText.Write(state));
    }

    public ComponentResponse<SolitaireState> Restore(string snapshot)
    {
        Board? board = snapshot is null ? null : SnapshotText.Read(snapshot);
        return board is null ? Rejection.InvalidSnapshot<SolitaireState>() : Succeed(board.ToState(Rules.PhaseOf(board)));
    }

    private static ComponentResponse<SolitaireState>? Draw(Board board)
    {
        if (board.Stock.Count > 0)
        {
            board.Waste.Add(board.Stock[0]);
            board.Stock.RemoveAt(0);
            return null;
        }

        if (board.Waste.Count == 0)
        {
            return Rejection.NothingToDraw<SolitaireState>();
        }

        if (board.Pass >= SolitaireDeck.PassLimit)
        {
            return Rejection.NoRecycleLeft<SolitaireState>();
        }

        // Turning the waste over keeps the draw order: the first card drawn in the pass is drawn first again.
        board.Stock.AddRange(board.Waste);
        board.Waste.Clear();
        board.Pass++;
        return null;
    }

    private static ComponentResponse<SolitaireState>? MoveCards(Board board, SolitaireMove move)
    {
        if (move.Source is not { } source || move.Destination is not { } destination || move.Count < 1)
        {
            return Rejection.InvalidPile<SolitaireState>("Choose a source pile, a destination pile and at least one card.");
        }

        if (!IsPile(source, allowWaste: true) || !IsPile(destination, allowWaste: false))
        {
            return Rejection.InvalidPile<SolitaireState>("That pile does not exist, or cards cannot be put there.");
        }

        if (source.Kind == destination.Kind && source.Index == destination.Index)
        {
            return Rejection.InvalidPile<SolitaireState>("The source and destination are the same pile.");
        }

        if (source.Kind == SolitairePileKind.Foundation && destination.Kind == SolitairePileKind.Foundation)
        {
            return Rejection.InvalidPile<SolitaireState>("A card cannot move from one foundation to another.");
        }

        IReadOnlyList<SolitaireCard> cards;
        List<SolitaireTableauCard>? sourceTableau = source.Kind == SolitairePileKind.Tableau ? board.Tableau[source.Index] : null;
        if (sourceTableau is null)
        {
            List<SolitaireCard> single = source.Kind == SolitairePileKind.Waste ? board.Waste : board.Foundations[source.Index];
            if (single.Count == 0)
            {
                return Rejection.EmptySource<SolitaireState>();
            }

            if (move.Count != 1)
            {
                return Rejection.SingleCardOnly<SolitaireState>();
            }

            cards = [single[^1]];
        }
        else
        {
            if (sourceTableau.Count == 0)
            {
                return Rejection.EmptySource<SolitaireState>();
            }

            if (move.Count > sourceTableau.Count)
            {
                return Rejection.NotEnoughCards<SolitaireState>(move.Count);
            }

            int start = sourceTableau.Count - move.Count;
            if (!sourceTableau[start].FaceUp)
            {
                return Rejection.FaceDown<SolitaireState>();
            }

            if (start < Rules.RunStart(sourceTableau))
            {
                return Rejection.NotARun<SolitaireState>();
            }

            cards = [.. sourceTableau.Skip(start).Select(entry => entry.Card)];
        }

        ComponentResponse<SolitaireState>? rejected = destination.Kind == SolitairePileKind.Foundation
            ? CheckFoundation(board.Foundations[destination.Index], cards)
            : CheckTableau(board.Tableau[destination.Index], cards[0]);
        if (rejected is not null)
        {
            return rejected;
        }

        Remove(board, source, cards.Count);
        if (destination.Kind == SolitairePileKind.Foundation)
        {
            board.Foundations[destination.Index].Add(cards[0]);
        }
        else
        {
            board.Tableau[destination.Index].AddRange(cards.Select(card => new SolitaireTableauCard(card, true)));
        }

        return null;
    }

    private static ComponentResponse<SolitaireState>? CheckFoundation(List<SolitaireCard> foundation, IReadOnlyList<SolitaireCard> cards)
    {
        if (cards.Count != 1)
        {
            return Rejection.SingleCardOnly<SolitaireState>();
        }

        return Rules.CanFound(foundation, cards[0]) ? null : Rejection.FoundationMismatch<SolitaireState>(cards[0]);
    }

    private static ComponentResponse<SolitaireState>? CheckTableau(List<SolitaireTableauCard> pile, SolitaireCard first)
    {
        if (Rules.CanBuildOnTableau(pile, first))
        {
            return null;
        }

        return pile.Count == 0 ? Rejection.KingOnly<SolitaireState>(first) : Rejection.TableauMismatch<SolitaireState>(first, pile[^1].Card);
    }

    private static void Remove(Board board, SolitairePile source, int count)
    {
        switch (source.Kind)
        {
            case SolitairePileKind.Waste:
                board.Waste.RemoveAt(board.Waste.Count - 1);
                break;
            case SolitairePileKind.Foundation:
                board.Foundations[source.Index].RemoveAt(board.Foundations[source.Index].Count - 1);
                break;
            default:
                List<SolitaireTableauCard> pile = board.Tableau[source.Index];
                pile.RemoveRange(pile.Count - count, count);
                if (pile.Count > 0 && !pile[^1].FaceUp)
                {
                    pile[^1] = pile[^1] with { FaceUp = true };
                }

                break;
        }
    }

    private static bool IsPile(SolitairePile pile, bool allowWaste) => pile.Kind switch
    {
        SolitairePileKind.Waste => allowWaste && pile.Index == 0,
        SolitairePileKind.Tableau => pile.Index is >= 0 and < SolitaireDeck.TableauPiles,
        SolitairePileKind.Foundation => pile.Index is >= 0 and < SolitaireDeck.Foundations,
        _ => false,
    };

    private static SolitaireOutcome? OutcomeOf(SolitaireState state) => state.Phase switch
    {
        SolitairePhase.Won => new SolitaireOutcome(SolitaireOutcomeKind.Win, SolitaireOutcomeReasons.AllCardsOnFoundations),
        SolitairePhase.Stuck => new SolitaireOutcome(
            SolitaireOutcomeKind.Stuck,
            state.Pass >= SolitaireDeck.PassLimit ? SolitaireOutcomeReasons.NoLegalMoveAfterThirdPass : SolitaireOutcomeReasons.NoLegalMove),
        _ => null,
    };

    private static string StatusOf(SolitaireState state, SolitaireOutcome? outcome) => state.Phase switch
    {
        SolitairePhase.InPlay => $"Pass {state.Pass} of {SolitaireDeck.PassLimit}. Stock {state.Stock.Count}, waste {state.Waste.Count}.",
        SolitairePhase.Won => $"You won: all {SolitaireDeck.Size} cards are on the foundations. Start a new deal to play again.",
        SolitairePhase.Stuck => outcome!.Reason == SolitaireOutcomeReasons.NoLegalMoveAfterThirdPass
            ? "Stuck: no legal move remains after the third pass. Start a new deal."
            : "Stuck: no legal move remains. Start a new deal.",
        _ => "No game in progress.",
    };

    private static ComponentResponse<T> Succeed<T>(T value) => new(true, value);
}
