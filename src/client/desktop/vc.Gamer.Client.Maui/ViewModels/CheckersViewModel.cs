using vc.Gamer.Manager.GameSession.Contract;

namespace vc.Gamer.Client.Maui.ViewModels;

/// <summary>Checkers: select a piece, then its destination; the Manager's rules judge every move.</summary>
public sealed class CheckersViewModel(IGameSessionManager manager) : GameViewModelBase<CheckersSessionView>
{
    private readonly CheckersSessions sessions = new(manager);

    public const string PlayAgainKey = "play-again";

    private CheckersSessionPosition? selected;
    private HashSet<string> destinations = [];

    public override string StatusLine => View?.Status ?? string.Empty;

    public bool CanPlayAgain => View?.Outcome is not null;

    /// <summary>Eight rows from row 8 down to row 1, each with eight entries; null marks a square that is never used.</summary>
    public IReadOnlyList<IReadOnlyList<PresentedControl?>> Rows => View is null
        ? []
        : [.. Enumerable.Range(0, 8).Select(index => 8 - index).Select(row =>
            (IReadOnlyList<PresentedControl?>)[.. "ABCDEFGH".Select(column => Present(SquareAt(column, row)))])];

    protected override string UpdateFailureText => "The game could not be updated.";

    public override async Task StartAsync() => Show(await sessions.StartSessionAsync(Token), FocusTargets.First);

    public async Task ChooseAsync(string key)
    {
        if (View is null)
        {
            return;
        }

        CheckersSessionSquare square = View.Squares.Single(candidate => candidate.Position.ToString() == key);
        if (selected is null || square.Piece?.Side == View.ActiveSide)
        {
            // Selecting is only a pointer; the rules judge every move submitted.
            if (square.Piece is null)
            {
                Reject("Select a piece first.");
                return;
            }

            selected = selected == square.Position ? null : square.Position;
            RefreshDestinations();
            Refresh();
            return;
        }

        CheckersSessionSide side = View.ActiveSide ?? CheckersSessionSide.Red;
        var response = await sessions.MoveAsync(View.SessionId, side, selected, square.Position, Token);
        Show(response, response.Success && response.Value?.Outcome is not null ? PlayAgainKey : null);
    }

    public async Task PlayAgainAsync()
    {
        if (View is not null)
        {
            Show(await sessions.StartAgainAsync(View.SessionId, Token), FocusTargets.First);
        }
    }

    protected override void OnViewChanged(bool success)
    {
        if (success)
        {
            selected = View!.ChainFrom;
        }

        RefreshDestinations();
    }

    protected override async Task LeaveAsync(CheckersSessionView view) =>
        await sessions.LeaveSessionAsync(view.SessionId, CancellationToken.None);

    private CheckersSessionSquare? SquareAt(char column, int row) =>
        View!.Squares.FirstOrDefault(square => square.Position.Column == column && square.Position.Row == row);

    private void RefreshDestinations() =>
        destinations = View is null || selected is null
            ? []
            : [.. View.LegalMoves.Where(option => option.From == selected).Select(option => option.To.ToString())];

    private PresentedControl? Present(CheckersSessionSquare? square)
    {
        if (square is null)
        {
            return null;
        }

        string key = square.Position.ToString();
        bool isSelected = key == selected?.ToString();
        bool isDestination = destinations.Contains(key);
        return new PresentedControl(
            key,
            PieceText(square.Piece),
            isSelected ? $"{square.Name}, selected" : isDestination ? $"{square.Name}, legal destination" : square.Name,
            Tone: square.Piece is null ? null : square.Piece.Side == CheckersSessionSide.Red ? "red" : "black",
            IsPressed: isSelected,
            IsHighlighted: isDestination);
    }

    private static string PieceText(CheckersSessionPiece? piece) => piece switch
    {
        null => "\u00A0",
        { Side: CheckersSessionSide.Red, Kind: CheckersSessionPieceKind.Man } => "R",
        { Side: CheckersSessionSide.Red } => "RK",
        { Kind: CheckersSessionPieceKind.Man } => "B",
        _ => "BK",
    };
}
