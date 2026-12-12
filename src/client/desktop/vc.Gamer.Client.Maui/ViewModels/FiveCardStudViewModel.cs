using vc.Gamer.Manager.GameSession.Contract;

namespace vc.Gamer.Client.Maui.ViewModels;

/// <summary>Five-Card Stud for two players on one device: both hands face up, then the showdown.</summary>
public sealed class FiveCardStudViewModel(IGameSessionManager manager) : GameViewModelBase<StudSessionView>
{
    private readonly FiveCardStudSessions sessions = new(manager);

    public const string NewDealKey = "new-deal";

    public override string StatusLine => View?.Status ?? string.Empty;

    public bool ShowdownCalled => View?.ShowdownCalled == true;

    public string PlayerOneHeading => "Player One" + Suffix(StudSessionOutcomeKind.PlayerOneWins);

    public string PlayerTwoHeading => "Player Two" + Suffix(StudSessionOutcomeKind.PlayerTwoWins);

    public bool PlayerOneWon => View?.Outcome?.Kind == StudSessionOutcomeKind.PlayerOneWins;

    public bool PlayerTwoWon => View?.Outcome?.Kind == StudSessionOutcomeKind.PlayerTwoWins;

    /// <summary>The cards of Player One, each announced by its full name.</summary>
    public IReadOnlyList<PresentedControl> PlayerOneCards => Cards(View!.PlayerOne);

    public IReadOnlyList<PresentedControl> PlayerTwoCards => Cards(View!.PlayerTwo);

    public string? PlayerOneRank => View?.PlayerOne.Rank?.Description;

    public string? PlayerTwoRank => View?.PlayerTwo.Rank?.Description;

    protected override string UpdateFailureText => "The hand could not be updated.";

    public override async Task StartAsync() => Show(await sessions.StartSessionAsync(Token));

    public async Task ShowdownAsync()
    {
        if (View is not null)
        {
            var response = await sessions.ShowdownAsync(View.SessionId, Token);
            Show(response, response.Value?.ShowdownCalled == true ? NewDealKey : null);
        }
    }

    public async Task NewDealAsync()
    {
        if (View is not null)
        {
            Show(await sessions.StartAgainAsync(View.SessionId, Token));
        }
    }

    protected override async Task LeaveAsync(StudSessionView view) =>
        await sessions.LeaveSessionAsync(view.SessionId, CancellationToken.None);

    private string Suffix(StudSessionOutcomeKind winner) =>
        View?.Outcome is { } outcome ? (outcome.Kind == winner ? " (winner)" : outcome.Kind == StudSessionOutcomeKind.Tie ? " (tie, split pot)" : string.Empty) : string.Empty;

    private static IReadOnlyList<PresentedControl> Cards(StudSessionHand hand) => [.. hand.Cards.Select(card => new PresentedControl(
        null,
        card.Label,
        card.Name,
        Tone: card.Suit is StudSessionSuit.Diamonds or StudSessionSuit.Hearts ? "red" : "black"))];
}
