using vc.Gamer.Manager.GameSession.Contract;

namespace vc.Gamer.Client.Maui.ViewModels;

/// <summary>Chess: select a piece, then its destination; the Manager's rules judge every move.</summary>
public sealed class ChessViewModel(IGameSessionManager manager) : GameViewModelBase<ChessSessionView>
{
    private readonly ChessSessions sessions = new(manager);

    public const string PlayAgainKey = "play-again";

    private ChessSessionSquare? selected;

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

        ChessSessionCell cell = View.Cells.Single(candidate => candidate.Square.ToString() == key);
        ChessSessionCell? from = selected is null ? null : View.Cells.Single(c => c.Square == selected);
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
        ChessSessionSide side = View.ActiveSide ?? ChessSessionSide.White;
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

    protected override async Task LeaveAsync(ChessSessionView view) =>
        await sessions.LeaveSessionAsync(view.SessionId, CancellationToken.None);

    private PresentedControl Present(ChessSessionCell cell)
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

    private static string GlyphOf(ChessSessionPieceKind kind) => kind switch
    {
        ChessSessionPieceKind.King => "\u265A",
        ChessSessionPieceKind.Queen => "\u265B",
        ChessSessionPieceKind.Rook => "\u265C",
        ChessSessionPieceKind.Bishop => "\u265D",
        ChessSessionPieceKind.Knight => "\u265E",
        _ => "\u265F",
    };
}
