using vc.Gamer.Engine.FiveCardStudRefereeing.Contract;
using vc.Gamer.Engine.FiveCardStudRefereeing.Service.Internal;
using vc.Ifx.Component;

namespace vc.Gamer.Engine.FiveCardStudRefereeing.Service;

public sealed class FiveCardStudRefereeingEngine : IFiveCardStudRefereeingEngine
{
    public ComponentResponse<StudState> Deal(StudState current, IReadOnlyList<int> arrangement)
    {
        ArgumentNullException.ThrowIfNull(current);

        if (current.Phase == StudPhase.Dealt)
        {
            return Rejection.HandInProgress<StudState>();
        }

        if (arrangement is null || arrangement.Count != StudDeck.Size || !arrangement.Order().SequenceEqual(Enumerable.Range(0, StudDeck.Size)))
        {
            return Rejection.InvalidArrangement<StudState>();
        }

        StudCard[] one = [.. Enumerable.Range(0, StudDeck.HandSize).Select(i => Cards.AtIndex(arrangement[2 * i]))];
        StudCard[] two = [.. Enumerable.Range(0, StudDeck.HandSize).Select(i => Cards.AtIndex(arrangement[(2 * i) + 1]))];
        return Succeed(new StudState(StudPhase.Dealt, one, two));
    }

    public ComponentResponse<StudState> Showdown(StudState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        return state.Phase switch
        {
            StudPhase.Dealt => Succeed(state with { Phase = StudPhase.Showdown }),
            StudPhase.Showdown => Rejection.AlreadyShown<StudState>(),
            _ => Rejection.NoActiveGame<StudState>(),
        };
    }

    public ComponentResponse<StudHandValue> Evaluate(IReadOnlyList<StudCard> cards) =>
        HandEvaluator.Evaluate(cards) is { } value ? Succeed(value) : Rejection.InvalidHand<StudHandValue>();

    public ComponentResponse<StudShowdownResult> Compare(IReadOnlyList<StudCard> playerOne, IReadOnlyList<StudCard> playerTwo)
    {
        StudHandValue? one = HandEvaluator.Evaluate(playerOne);
        StudHandValue? two = HandEvaluator.Evaluate(playerTwo);
        if (one is null || two is null)
        {
            return Rejection.InvalidHand<StudShowdownResult>();
        }

        return Succeed(new StudShowdownResult(one, two, HandEvaluator.Decide(one, two)));
    }

    public ComponentResponse<StudView> ViewOf(StudState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        if (state.Phase == StudPhase.NoGame)
        {
            return Succeed(new StudView(state.Phase, new StudHandView([], null), new StudHandView([], null), null, "No hand dealt."));
        }

        StudShowdownResult? shown = state.Phase == StudPhase.Showdown ? Compare(state.PlayerOne, state.PlayerTwo).Value : null;
        return Succeed(new StudView(
            state.Phase,
            new StudHandView([.. state.PlayerOne.Select(Cards.ViewOf)], shown?.PlayerOne),
            new StudHandView([.. state.PlayerTwo.Select(Cards.ViewOf)], shown?.PlayerTwo),
            shown?.Outcome,
            shown is null ? "Both hands are dealt face up. Call the showdown." : StatusOf(shown)));
    }

    public ComponentResponse<string> Snapshot(StudState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        return state.Phase == StudPhase.NoGame ? Rejection.NoActiveGame<string>() : Succeed(SnapshotText.Write(state));
    }

    public ComponentResponse<StudState> Restore(string snapshot)
    {
        StudState? state = snapshot is null ? null : SnapshotText.Read(snapshot);
        return state is null ? Rejection.InvalidSnapshot<StudState>() : Succeed(state);
    }

    private static string StatusOf(StudShowdownResult shown) => shown.Outcome.Kind switch
    {
        StudOutcomeKind.PlayerOneWins => $"Player One wins the pot with {shown.PlayerOne.Description} against {shown.PlayerTwo.Description}. Start a new deal.",
        StudOutcomeKind.PlayerTwoWins => $"Player Two wins the pot with {shown.PlayerTwo.Description} against {shown.PlayerOne.Description}. Start a new deal.",
        _ => $"Tie: both players have {shown.PlayerOne.Description}. The pot is split equally. Start a new deal.",
    };

    private static ComponentResponse<T> Succeed<T>(T value) => new(true, value);
}
