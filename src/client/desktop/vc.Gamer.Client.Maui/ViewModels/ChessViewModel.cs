using vc.Gamer.Manager.ChessSession.Contract;

namespace vc.Gamer.Client.Maui.ViewModels;

/// <summary>Chess: select a piece, then its destination; the Manager's rules judge every move.</summary>
public sealed class ChessViewModel(IChessSessionManager sessions) : GameViewModelBase<SessionView>
{
    public const string PlayAgainKey = "play-again";

    private SessionSquare? selected;

    public override string StatusLine => View?.Status ?? string.Empty;

    public bool CanPlayAgain => View?.Outcome is not null;

    public string Hint => View is null || View.Outcome is not null
        ? string.Empty
        : selected is null ? "Select a piece to move." : $"{selected} selected. Select the square to move it to, or select it again to cancel.";

    /// <summary>Sixty-four squares from A8 across to H1.</summary>
    public IReadOnlyList<PresentedControl> Squares => View is null ? [] : [.. View.Cells.Select(Present)];

    protected override string UpdateFailureText => "The game could not be updated.";

    public override async Task StartAsync() => Show(await sessions.StartSessionAsync(Token), FocusTargets.First);

    public async Task ClickAsync(string key)
    {
        if (View is null)
        {
            return;
        }

        SessionCell cell = View.Cells.Single(candidate => candidate.Square.ToString() == key);
        SessionCell? from = selected is null ? null : View.Cells.Single(c => c.Square == selected);
        if (from is null)
        {
            if (cell.Piece is null)
            {
                Reject("Select a piece to move first.");
            }
            else
            {
                selected = cell.Square;
                Refresh();
            }

            return;
        }

        if (from.Square == cell.Square)
        {
            selected = null;
            Refresh();
            return;
        }

        if (cell.Piece is not null && cell.Piece.Side == from.Piece?.Side)
        {
            selected = cell.Square;
            Refresh();
            return;
        }

        selected = null;

        // One local player selects for whichever side is active; the rules reject anything else.
        SessionSide side = View.ActiveSide ?? SessionSide.White;
        var response = await sessions.MovePieceAsync(View.SessionId, side, from.Square, cell.Square, Token);
        Show(response, response.Success && response.Value?.Outcome is not null ? PlayAgainKey : null);
    }

    public async Task PlayAgainAsync()
    {
        if (View is not null)
        {
            Show(await sessions.StartAgainAsync(View.SessionId, Token), FocusTargets.First);
        }
    }

    protected override async Task LeaveAsync(SessionView view) =>
        await sessions.LeaveSessionAsync(view.SessionId, CancellationToken.None);

    private PresentedControl Present(SessionCell cell)
    {
        bool isSelected = cell.Square == selected;
        bool inCheck = cell.Square == View!.CheckedKing;
        return new PresentedControl(
            cell.Square.ToString(),
            cell.Piece is null ? "\u00A0" : GlyphOf(cell.Piece.Kind),
            $"{cell.Name}{(inCheck ? ", king in check" : null)}{(isSelected ? ", selected" : null)}",
            Tone: cell.Piece?.Side.ToString().ToLowerInvariant(),
            IsPressed: isSelected,
            IsHighlighted: inCheck,
            IsDark: ((cell.Square.File - 'A') + cell.Square.Rank) % 2 == 1);
    }

    private static string GlyphOf(SessionPieceKind kind) => kind switch
    {
        SessionPieceKind.King => "\u265A",
        SessionPieceKind.Queen => "\u265B",
        SessionPieceKind.Rook => "\u265C",
        SessionPieceKind.Bishop => "\u265D",
        SessionPieceKind.Knight => "\u265E",
        _ => "\u265F",
    };
}
