using vc.Gamer.Manager.GameSession.Contract;

namespace vc.Gamer.Client.Maui.ViewModels;

/// <summary>Solitaire (Klondike): select a card or run, then the pile to move it to, or draw from the stock.</summary>
public sealed class SolitaireViewModel(IGameSessionManager manager) : GameViewModelBase<SolitaireSessionView>
{
    private readonly SolitaireSessions sessions = new(manager);

    public const string NewDealKey = "new-deal";

    private SolitaireSessionPile? selection;
    private int selectionCount;
    private string? selectionText;
    private HashSet<SolitaireSessionPile> legalTargets = [];

    public override string StatusLine => View is null ? string.Empty : $"{View.Status} {selectionText}".TrimEnd();

    public bool HasSelection => selection is not null;

    public bool CanStartNewDeal => View?.Outcome is not null;

    public PresentedControl Stock => new(
        "stock",
        DrawLabel,
        DrawLabel,
        IsEnabled: View!.Outcome is null);

    public PilePresentation WastePile => Present("waste", SolitaireSessionPile.Waste, "Waste", View!.Waste, topOnly: true);

    public IReadOnlyList<PilePresentation> FoundationPiles => View is null
        ? []
        : [.. Enumerable.Range(0, View.Foundations.Count).Select(index =>
            Present($"foundation-{index}", SolitaireSessionPile.Foundation(index), $"Foundation {index + 1}", View.Foundations[index], topOnly: true))];

    public IReadOnlyList<PilePresentation> TableauPiles => View is null
        ? []
        : [.. Enumerable.Range(0, View.Tableau.Count).Select(index =>
            Present($"tableau-{index}", SolitaireSessionPile.Tableau(index), $"Tableau pile {index + 1}", View.Tableau[index], topOnly: false))];

    protected override string UpdateFailureText => "The game could not be updated.";

    private string DrawLabel => View!.StockCount > 0
        ? $"Draw a card, {View.StockCount} in stock"
        : View.Waste.Count > 0 ? $"Turn waste over, starting pass {Math.Min(View.Pass + 1, View.PassLimit)} of {View.PassLimit}" : "Stock is empty";

    public override async Task StartAsync() => Show(await sessions.StartSessionAsync(Token));

    public async Task DrawAsync()
    {
        if (View is null)
        {
            return;
        }

        ClearSelection();
        var response = await sessions.DrawAsync(View.SessionId, Token);
        Show(response, response.Value?.Outcome is not null ? NewDealKey : null);
    }

    public async Task NewDealAsync()
    {
        if (View is not null)
        {
            ClearSelection();
            Show(await sessions.StartAgainAsync(View.SessionId, Token));
        }
    }

    /// <summary>Activates a card (select, deselect or move to its pile) or a move-here target by key.</summary>
    public async Task ActivateAsync(string key)
    {
        string[] parts = key.Split('|');
        SolitaireSessionPile pile = ParsePile(parts[1]);
        if (parts[0] == "target")
        {
            await MoveToAsync(pile);
            return;
        }

        int runLength = int.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture);
        if (selection is null)
        {
            selection = pile;
            selectionCount = pile.Kind == SolitaireSessionPileKind.Tableau ? runLength : 1;
            await ShowLegalTargetsAsync();
            selectionText = legalTargets.Count > 0
                ? "Card selected. The highlighted piles are legal moves; press Escape to cancel."
                : "Card selected, but it has no legal move. Press Escape to cancel.";
            Refresh();
            return;
        }

        if (selection == pile)
        {
            ClearSelection();
            Refresh();
            return;
        }

        await MoveToAsync(pile);
    }

    public override void CancelSelection()
    {
        if (selection is not null)
        {
            ClearSelection();
            Refresh();
        }
    }

    protected override async Task LeaveAsync(SolitaireSessionView view) =>
        await sessions.LeaveSessionAsync(view.SessionId, CancellationToken.None);

    private async Task MoveToAsync(SolitaireSessionPile destination)
    {
        if (View is null || selection is null)
        {
            return;
        }

        var response = await sessions.MoveCardsAsync(View.SessionId, selection, destination, selectionCount, Token);
        ClearSelection();
        Show(response, response.Success && response.Value?.Outcome is not null ? NewDealKey : null);
    }

    private void ClearSelection()
    {
        selection = null;
        selectionCount = 0;
        selectionText = null;
        legalTargets = [];
    }

    private async Task ShowLegalTargetsAsync()
    {
        legalTargets = [];
        var legal = await sessions.GetLegalActionsAsync(View!.SessionId, Token);
        if (legal.Success)
        {
            legalTargets = [.. legal.Value!
                .OfType<SolitaireMoveCardsAction>()
                .Where(move => move.Source == selection && move.Count == selectionCount)
                .Select(move => move.Destination)];
        }
    }

    private static SolitaireSessionPile ParsePile(string id) => id switch
    {
        "waste" => SolitaireSessionPile.Waste,
        _ when id.StartsWith("foundation-", StringComparison.Ordinal) => SolitaireSessionPile.Foundation(Index(id)),
        _ => SolitaireSessionPile.Tableau(Index(id)),
    };

    private static int Index(string id) => int.Parse(id[(id.IndexOf('-', StringComparison.Ordinal) + 1)..], System.Globalization.CultureInfo.InvariantCulture);

    private PilePresentation Present(string id, SolitaireSessionPile pile, string pileName, IReadOnlyList<SolitaireSessionCard> cards, bool topOnly)
    {
        List<PresentedControl> items = [];
        for (int position = 0; position < cards.Count; position++)
        {
            if (topOnly && position < cards.Count - 1)
            {
                continue;
            }

            SolitaireSessionCard card = cards[position];
            if (!card.FaceUp)
            {
                items.Add(new PresentedControl(null, "\u2592", "Face-down card"));
                continue;
            }

            bool selected = selection == pile && position >= cards.Count - selectionCount;
            items.Add(new PresentedControl(
                $"card|{id}|{cards.Count - position}",
                card.Label,
                $"{card.Name}, {pileName}" + (selected ? ", selected" : null),
                Tone: card.Suit is SolitaireSessionSuit.Diamonds or SolitaireSessionSuit.Hearts ? "red" : "black",
                IsPressed: selected));
        }

        PresentedControl? target = selection is not null && selection != pile
            ? new PresentedControl($"target|{id}", $"Move here: {pileName}", $"Move here: {pileName}", IsHighlighted: legalTargets.Contains(pile))
            : null;
        return new PilePresentation(pileName, items, cards.Count == 0 ? $"{pileName}, empty" : null, target);
    }
}
