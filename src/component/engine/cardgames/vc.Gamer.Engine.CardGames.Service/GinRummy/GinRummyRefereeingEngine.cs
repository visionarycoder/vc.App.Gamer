using vc.Gamer.Engine.CardGames.Contract.GinRummy;
using vc.Gamer.Engine.CardGames.Service.GinRummy.Internal;
using vc.Ifx.Component;

namespace vc.Gamer.Engine.CardGames.Service.GinRummy;

public sealed class GinRummyRefereeingEngine : IGinRummyRefereeingEngine
{
    public ComponentResponse<GinState> Start(GinState current, IReadOnlyList<int> arrangement)
    {
        ArgumentNullException.ThrowIfNull(current);

        if (current.Phase is GinPhase.InPlay or GinPhase.HandOver)
        {
            return Rejection.GameInProgress<GinState>();
        }

        return IsArrangement(arrangement) ? Succeed(Deal(arrangement, GinPlayer.Two, 0, 0)) : Rejection.InvalidArrangement<GinState>();
    }

    public ComponentResponse<GinState> NextHand(GinState current, IReadOnlyList<int> arrangement)
    {
        ArgumentNullException.ThrowIfNull(current);

        if (current.Phase != GinPhase.HandOver)
        {
            return Rejection.NoFinishedHand<GinState>();
        }

        return IsArrangement(arrangement)
            ? Succeed(Deal(arrangement, Cards.Opponent(current.Dealer), current.ScoreOne, current.ScoreTwo))
            : Rejection.InvalidArrangement<GinState>();
    }

    public ComponentResponse<GinState> Apply(GinState state, GinMove move)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(move);

        if (state.Phase != GinPhase.InPlay)
        {
            return Rejection.NoActiveGame<GinState>();
        }

        if (move.Player != state.Active)
        {
            return Rejection.NotYourTurn<GinState>(state.Active);
        }

        if (move.Kind == GinMoveKind.Reveal)
        {
            return state.Revealed ? Rejection.AlreadyRevealed<GinState>() : Succeed(state with { Revealed = true });
        }

        if (!state.Revealed)
        {
            return Rejection.HandHidden<GinState>();
        }

        return move.Kind switch
        {
            GinMoveKind.DrawStock or GinMoveKind.DrawDiscard => Draw(state, move.Kind == GinMoveKind.DrawStock),
            GinMoveKind.Discard or GinMoveKind.Knock or GinMoveKind.Gin => EndTurn(state, move),
            _ => Rejection.WrongStage<GinState>(state.Stage),
        };
    }

    public ComponentResponse<IReadOnlyList<GinMove>> LegalMoves(GinState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        if (state.Phase != GinPhase.InPlay)
        {
            return Rejection.NoActiveGame<IReadOnlyList<GinMove>>();
        }

        GinPlayer player = state.Active;
        List<GinMove> candidates = [GinMove.Reveal(player), GinMove.DrawStock(player), GinMove.DrawDiscard(player)];
        foreach (GinCard card in HandOf(state, player))
        {
            candidates.Add(GinMove.Discard(player, card));
            candidates.Add(GinMove.Knock(player, card));
            candidates.Add(GinMove.Gin(player, card));
        }

        return Succeed<IReadOnlyList<GinMove>>([.. candidates.Where(move => Apply(state, move).Success)]);
    }

    public ComponentResponse<GinAnalysis> Analyze(IReadOnlyList<GinCard> hand)
    {
        if (hand is null || hand.Count > GinRules.HandSize + 1 || !hand.All(Cards.IsValid) || hand.Distinct().Count() != hand.Count)
        {
            return Rejection.InvalidHand<GinAnalysis>();
        }

        return Succeed(Melds.Best(hand));
    }

    public ComponentResponse<GinView> ViewOf(GinState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        bool finished = state.Phase is GinPhase.HandOver or GinPhase.GameOver;
        bool inPlay = state.Phase == GinPhase.InPlay;
        GinHandView? activeHand = inPlay && state.Revealed ? HandView(HandOf(state, state.Active), state.Stage == GinStage.Discard) : null;
        GinHandResultView? result = finished && state.Result is { } r
            ? new GinHandResultView(r.Kind, r.Knocker, r.Scorer, r.Points, HandView(state.HandOne, false), HandView(state.HandTwo, false))
            : null;
        GinPlayer? winner = state.Phase == GinPhase.GameOver ? state.Result?.Scorer : null;

        return Succeed(new GinView(
            state.Phase,
            inPlay ? state.Active : null,
            inPlay ? state.Stage : null,
            inPlay && !state.Revealed,
            state.ScoreOne,
            state.ScoreTwo,
            GinRules.TargetScore,
            state.Stock.Count,
            state.Discards.Count > 0 ? Cards.ViewOf(state.Discards[^1].Card) : null,
            state.Discards.Count,
            state.HandOne.Count,
            state.HandTwo.Count,
            activeHand,
            result,
            winner,
            StatusOf(state)));
    }

    public ComponentResponse<string> Snapshot(GinState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        return state.Phase == GinPhase.NoGame ? Rejection.NoActiveGame<string>() : Succeed(SnapshotText.Write(state));
    }

    public ComponentResponse<GinState> Restore(string snapshot)
    {
        GinState? state = snapshot is null ? null : SnapshotText.Read(snapshot);
        return state is null ? Rejection.InvalidSnapshot<GinState>() : Succeed(state);
    }

    private static bool IsArrangement(IReadOnlyList<int> arrangement) =>
        arrangement is not null && arrangement.Count == GinRules.DeckSize && arrangement.Order().SequenceEqual(Enumerable.Range(0, GinRules.DeckSize));

    private static GinState Deal(IReadOnlyList<int> arrangement, GinPlayer dealer, int scoreOne, int scoreTwo)
    {
        GinPlayer nonDealer = Cards.Opponent(dealer);
        List<GinCard> nonDealerHand = [];
        List<GinCard> dealerHand = [];
        for (int i = 0; i < 2 * GinRules.HandSize; i++)
        {
            (i % 2 == 0 ? nonDealerHand : dealerHand).Add(Cards.AtIndex(arrangement[i]));
        }

        GinDiscard turnedUp = new(Cards.AtIndex(arrangement[2 * GinRules.HandSize]), null);
        List<GinCard> stock = [.. arrangement.Skip((2 * GinRules.HandSize) + 1).Select(Cards.AtIndex)];
        return new GinState(
            GinPhase.InPlay,
            dealer,
            nonDealer,
            GinStage.Draw,
            false,
            Cards.Sorted(nonDealer == GinPlayer.One ? nonDealerHand : dealerHand),
            Cards.Sorted(nonDealer == GinPlayer.One ? dealerHand : nonDealerHand),
            stock,
            [turnedUp],
            scoreOne,
            scoreTwo,
            null);
    }

    private static IReadOnlyList<GinCard> HandOf(GinState state, GinPlayer player) => player == GinPlayer.One ? state.HandOne : state.HandTwo;

    private static GinState WithHand(GinState state, GinPlayer player, IReadOnlyList<GinCard> hand) =>
        player == GinPlayer.One ? state with { HandOne = hand } : state with { HandTwo = hand };

    private static ComponentResponse<GinState> Draw(GinState state, bool fromStock)
    {
        if (state.Stage != GinStage.Draw)
        {
            return Rejection.WrongStage<GinState>(GinStage.Discard);
        }

        GinCard drawn;
        GinState next;
        if (fromStock)
        {
            drawn = state.Stock[0];
            next = state with { Stock = [.. state.Stock.Skip(1)] };
        }
        else
        {
            GinDiscard top = state.Discards[^1];
            if (top.By == state.Active)
            {
                return Rejection.OwnDiscard<GinState>();
            }

            drawn = top.Card;
            next = state with { Discards = [.. state.Discards.Take(state.Discards.Count - 1)] };
        }

        return Succeed(WithHand(next, state.Active, Cards.Sorted([.. HandOf(state, state.Active), drawn])) with { Stage = GinStage.Discard });
    }

    private static ComponentResponse<GinState> EndTurn(GinState state, GinMove move)
    {
        if (state.Stage != GinStage.Discard)
        {
            return Rejection.WrongStage<GinState>(GinStage.Draw);
        }

        IReadOnlyList<GinCard> hand = HandOf(state, state.Active);
        if (move.Card is null || !hand.Contains(move.Card))
        {
            return Rejection.CardNotInHand<GinState>();
        }

        List<GinCard> remaining = [.. hand.Where(card => card != move.Card)];
        int deadwood = Melds.Best(remaining).DeadwoodPoints;
        if (move.Kind == GinMoveKind.Knock && deadwood > GinRules.KnockLimit)
        {
            return Rejection.DeadwoodTooHigh<GinState>(deadwood);
        }

        if (move.Kind == GinMoveKind.Gin && deadwood != 0)
        {
            return Rejection.NotGin<GinState>(deadwood);
        }

        GinState next = WithHand(state, state.Active, remaining) with
        {
            Discards = [.. state.Discards, new GinDiscard(move.Card, state.Active)],
            Revealed = false,
            Stage = GinStage.Draw,
        };

        if (move.Kind == GinMoveKind.Discard)
        {
            return next.Stock.Count == 0
                ? Succeed(next with { Phase = GinPhase.HandOver, Result = new GinHandResult(GinResultKind.Draw, null, null, 0) })
                : Succeed(next with { Active = Cards.Opponent(state.Active) });
        }

        return Succeed(Settle(next, state.Active, deadwood));
    }

    private static GinState Settle(GinState state, GinPlayer knocker, int knockerDeadwood)
    {
        int opponentDeadwood = Melds.Best(HandOf(state, Cards.Opponent(knocker))).DeadwoodPoints;
        GinHandResult result;
        if (knockerDeadwood == 0)
        {
            result = new GinHandResult(GinResultKind.Gin, knocker, knocker, GinRules.GinBonus + opponentDeadwood);
        }
        else if (opponentDeadwood > knockerDeadwood)
        {
            result = new GinHandResult(GinResultKind.Knock, knocker, knocker, opponentDeadwood - knockerDeadwood);
        }
        else if (opponentDeadwood < knockerDeadwood)
        {
            result = new GinHandResult(GinResultKind.Undercut, knocker, Cards.Opponent(knocker), GinRules.UndercutBonus + knockerDeadwood - opponentDeadwood);
        }
        else
        {
            result = new GinHandResult(GinResultKind.Tie, knocker, null, 0);
        }

        int scoreOne = state.ScoreOne + (result.Scorer == GinPlayer.One ? result.Points : 0);
        int scoreTwo = state.ScoreTwo + (result.Scorer == GinPlayer.Two ? result.Points : 0);
        bool gameOver = Math.Max(scoreOne, scoreTwo) >= GinRules.TargetScore;
        return state with { Phase = gameOver ? GinPhase.GameOver : GinPhase.HandOver, ScoreOne = scoreOne, ScoreTwo = scoreTwo, Result = result };
    }

    private static GinHandView HandView(IReadOnlyList<GinCard> hand, bool withDiscardFlags)
    {
        GinAnalysis analysis = Melds.Best(hand);
        HashSet<GinCard> melded = [.. analysis.Melds.SelectMany(meld => meld)];
        List<GinHandCardView> cards = [];
        foreach (GinCard card in Cards.Sorted(hand))
        {
            int after = withDiscardFlags ? Melds.Best([.. hand.Where(other => other != card)]).DeadwoodPoints : int.MaxValue;
            cards.Add(new GinHandCardView(Cards.ViewOf(card), melded.Contains(card), withDiscardFlags && after <= GinRules.KnockLimit, withDiscardFlags && after == 0));
        }

        return new GinHandView(cards, [.. analysis.Melds.Select(meld => (IReadOnlyList<GinCardView>)[.. meld.Select(Cards.ViewOf)])], analysis.DeadwoodPoints);
    }

    private static string StatusOf(GinState state)
    {
        string scores = $"Score: Player One {state.ScoreOne}, Player Two {state.ScoreTwo}, first to {GinRules.TargetScore}.";
        string who = Cards.PlayerName(state.Active);
        return state.Phase switch
        {
            GinPhase.InPlay when !state.Revealed => $"Hand-over: pass the device to {who}. {who} confirms to see their hand. {scores}",
            GinPhase.InPlay when state.Stage == GinStage.Draw => $"{who}: draw from the stock or take the top discard. {scores}",
            GinPhase.InPlay => $"{who}: discard a card, or knock or go gin by discarding. {scores}",
            GinPhase.HandOver or GinPhase.GameOver => ResultText(state) + " " + scores + (state.Phase == GinPhase.GameOver ? " Start a new game to play again." : " Deal the next hand to continue."),
            _ => "No game in progress.",
        };
    }

    private static string ResultText(GinState state)
    {
        GinHandResult result = state.Result!;
        string scorer = result.Scorer is { } s ? Cards.PlayerName(s) : string.Empty;
        string prefix = state.Phase == GinPhase.GameOver ? $"Game over: {scorer} wins. " : string.Empty;
        string text = result.Kind switch
        {
            GinResultKind.Gin => $"{Cards.PlayerName(result.Knocker!.Value)} went gin and scores {result.Points}.",
            GinResultKind.Knock => $"{Cards.PlayerName(result.Knocker!.Value)} knocked and scores {result.Points}.",
            GinResultKind.Undercut => $"{Cards.PlayerName(result.Knocker!.Value)} knocked but was undercut: {scorer} scores {result.Points}.",
            GinResultKind.Tie => $"{Cards.PlayerName(result.Knocker!.Value)} knocked and both hands hold equal deadwood: no score.",
            _ => "The stock ran out: the hand is a draw with no score.",
        };
        return prefix + text;
    }

    private static ComponentResponse<T> Succeed<T>(T value) => new(true, value);
}
