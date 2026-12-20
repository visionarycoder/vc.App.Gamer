using vc.Gamer.Manager.GameSession.Contract;
using vc.Ifx.Component;

namespace vc.Gamer.Client.Maui.ViewModels;

/// <summary>Gin Rummy for two players on one device: hand-over screen, the active hand, then the hand result.</summary>
public sealed class GinRummyViewModel(IGameSessionManager manager) : GameViewModelBase<GinSessionView>
{
    private readonly GinRummySessions sessions = new(manager);

    public const string RevealKey = "reveal";
    public const string NextKey = "next";

    private GinSessionCard? selected;
    private string? selectionText;
    private IReadOnlyList<GameAction> legal = [];

    public enum GinScreen
    {
        None,
        HandOver,
        Hand,
        Result,
    }

    public override string StatusLine => View is null ? string.Empty : $"{View.Status} {selectionText}".TrimEnd();

    public GinScreen Screen => View switch
    {
        { Phase: GinSessionPhase.InPlay, HandHidden: true } => GinScreen.HandOver,
        { Phase: GinSessionPhase.InPlay, ActiveHand: not null } => GinScreen.Hand,
        { Result: not null } => GinScreen.Result,
        _ => GinScreen.None,
    };

    public PresentedControl Stock => new("stock", $"Draw from the stock, {View!.StockCount} cards left", $"Draw from the stock, {View.StockCount} cards left", IsEnabled: CanDraw);

    public PresentedControl Discard
    {
        get
        {
            GinSessionCard? top = View!.DiscardTop;
            string text = top is null ? "Discard pile is empty" : $"Take the discard: {top.Label} ({top.Name})";
            return new PresentedControl("discard", text, text, Tone: ToneOf(top), IsEnabled: CanDraw);
        }
    }

    public string HandOverHeading => "Hand-over";

    public string HandOverInstruction => $"Pass the device to {PlayerName(View!.Active!.Value)}. Both hands are hidden until they confirm.";

    public string HandOverCounts => $"Player One holds {View!.HandSizeOne} cards and Player Two holds {View.HandSizeTwo} cards.";

    public PresentedControl Reveal => new(RevealKey, $"Show {PlayerName(View!.Active!.Value)}'s hand", $"Show {PlayerName(View.Active!.Value)}'s hand");

    public string HandHeading => $"{PlayerName(View!.Active!.Value)}'s hand";

    public string HandSummary => $"Deadwood: {View!.ActiveHand!.Deadwood} points. {MeldText(View.ActiveHand)}";

    public IReadOnlyList<PresentedControl> HandCards => [.. View!.ActiveHand!.Cards.Select(entry => new PresentedControl(
        $"card|{entry.Card.Rank}|{entry.Card.Suit}",
        entry.Card.Label,
        $"{entry.Card.Name}, {(entry.InMeld ? "in a meld" : "deadwood")}",
        Tone: ToneOf(entry.Card),
        IsPressed: selected == entry.Card,
        IsHighlighted: entry.InMeld))];

    /// <summary>Discard, knock and go-gin actions, offered only in the discard stage.</summary>
    public IReadOnlyList<PresentedControl> Actions => View?.Stage != GinSessionStage.Discard
        ? []
        : [
            ActionControl("discard", $"Discard {selected?.Label}".TrimEnd(), Allows<GinDiscardAction>(a => (a.Rank, a.Suit))),
            ActionControl("knock", $"Knock, discarding {selected?.Label}".TrimEnd(), Allows<GinKnockAction>(a => (a.Rank, a.Suit))),
            ActionControl("gin", $"Go gin, discarding {selected?.Label}".TrimEnd(), Allows<GinDeclareGinAction>(a => (a.Rank, a.Suit))),
        ];

    public string ResultHeading => View!.Phase == GinSessionPhase.GameOver ? "Game over" : "Hand over";

    public IReadOnlyList<PresentedControl> ResultHands => [
        ResultHand("Player One", View!.Result!.HandOne),
        ResultHand("Player Two", View.Result.HandTwo),
    ];

    public PresentedControl Next
    {
        get
        {
            string text = View!.Phase == GinSessionPhase.GameOver ? "Start a new game" : "Deal the next hand";
            return new PresentedControl(NextKey, text, text);
        }
    }

    protected override string UpdateFailureText => "The game could not be updated.";

    private bool CanDraw => View is { Phase: GinSessionPhase.InPlay, HandHidden: false, Stage: GinSessionStage.Draw };

    public override Task StartAsync() => RunAsync(() => sessions.StartSessionAsync(Token));

    public Task RevealAsync() => RunAsync(() => sessions.RevealAsync(View!.SessionId, View.Active!.Value, Token));

    public Task DrawStockAsync() => RunAsync(() => sessions.DrawAsync(View!.SessionId, View.Active!.Value, GinSessionDrawSource.Stock, Token));

    public Task DrawDiscardAsync() => RunAsync(() => sessions.DrawAsync(View!.SessionId, View.Active!.Value, GinSessionDrawSource.Discard, Token));

    public Task DiscardAsync() => RunAsync(() => sessions.DiscardAsync(View!.SessionId, View.Active!.Value, selected!.Rank, selected.Suit, Token));

    public Task KnockAsync() => RunAsync(() => sessions.KnockAsync(View!.SessionId, View.Active!.Value, selected!.Rank, selected.Suit, Token));

    public Task GinAsync() => RunAsync(() => sessions.GinAsync(View!.SessionId, View.Active!.Value, selected!.Rank, selected.Suit, Token));

    public Task NextAsync() => RunAsync(() => View!.Phase == GinSessionPhase.GameOver
        ? sessions.StartAgainAsync(View.SessionId, Token)
        : sessions.NextHandAsync(View.SessionId, Token));

    /// <summary>Selects or deselects a hand card by key.</summary>
    public void Choose(string key)
    {
        GinSessionCard card = View!.ActiveHand!.Cards.Select(entry => entry.Card).Single(candidate => $"card|{candidate.Rank}|{candidate.Suit}" == key);
        selected = selected == card ? null : card;
        selectionText = selected is null ? null : $"{selected.Name} selected.";
        Refresh();
    }

    public override void CancelSelection()
    {
        if (selected is not null)
        {
            ClearSelection();
            Refresh();
        }
    }

    protected override async Task LeaveAsync(GinSessionView view) =>
        await sessions.LeaveSessionAsync(view.SessionId, CancellationToken.None);

    private async Task RunAsync(Func<Task<ComponentResponse<GinSessionView>>> action)
    {
        ComponentResponse<GinSessionView> response = await action();
        if (response.Success)
        {
            ClearSelection();
        }

        string? focus = response.Success && response.Value is { } current
            ? current.HandHidden ? RevealKey : current.Phase is GinSessionPhase.HandOver or GinSessionPhase.GameOver ? NextKey : null
            : null;
        Show(response, focus);
        await RefreshLegalAsync();
        Notify();
    }

    private void ClearSelection()
    {
        selected = null;
        selectionText = null;
    }

    private PresentedControl ActionControl(string key, string text, bool enabled) => new(key, text, text, IsEnabled: enabled);

    private bool Allows<TAction>(Func<TAction, (int Rank, GinSessionSuit Suit)> cardOf)
        where TAction : GameAction =>
        selected is not null && legal.OfType<TAction>().Any(action => cardOf(action) == (selected.Rank, selected.Suit));

    private async Task RefreshLegalAsync()
    {
        legal = [];
        if (View is { Phase: GinSessionPhase.InPlay, HandHidden: false, Stage: GinSessionStage.Discard })
        {
            var response = await sessions.GetLegalActionsAsync(View.SessionId, Token);
            if (response.Success)
            {
                legal = response.Value!;
            }
        }
    }

    private static PresentedControl ResultHand(string owner, GinSessionHand hand) => new(
        null,
        $"{owner}: " + string.Join(' ', hand.Cards.Select(entry => entry.Card.Label)) + $". Deadwood {hand.Deadwood}. {MeldText(hand)}",
        $"{owner}'s hand");

    private static string PlayerName(GinSessionPlayer player) => player == GinSessionPlayer.One ? "Player One" : "Player Two";

    private static string? ToneOf(GinSessionCard? card) => card is null ? null : card.Suit is GinSessionSuit.Diamonds or GinSessionSuit.Hearts ? "red" : "black";

    private static string MeldText(GinSessionHand hand) => hand.Melds.Count == 0
        ? "No melds yet."
        : "Melds: " + string.Join("; ", hand.Melds.Select(meld => string.Join(' ', meld.Select(card => card.Label)))) + ".";
}
