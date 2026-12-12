using vc.Gamer.Manager.GameSession.Contract;

namespace vc.Gamer.Client.Maui.ViewModels;

/// <summary>Tic-Tac-Toe: nine cells, the mover in the status, a play-again action once there is an outcome.</summary>
public sealed class TicTacToeViewModel(IGameSessionManager manager) : GameViewModelBase<TicTacToeSessionView>
{
    private readonly TicTacToeSessions sessions = new(manager);

    public const string PlayAgainKey = "play-again";

    public override string StatusLine => View?.Status ?? string.Empty;

    public bool CanPlayAgain => View?.Outcome is not null;

    public IReadOnlyList<PresentedControl> Cells =>
        View is null ? [] : [.. View.Cells.Select(Present)];

    protected override string UpdateFailureText => "The game could not be updated.";

    public override async Task StartAsync() => Show(await sessions.StartSessionAsync(Token), FocusTargets.First);

    public async Task PlaceAsync(string key)
    {
        if (View is null)
        {
            return;
        }

        TicTacToeSessionCell cell = View.Cells.Single(candidate => candidate.Position.ToString() == key);

        // One local player selects for whichever mark is active; the rules reject anything else.
        TicTacToeSessionMark mark = View.ActiveMark ?? TicTacToeSessionMark.X;
        var response = await sessions.PlaceMarkAsync(View.SessionId, mark, cell.Position, Token);
        Show(response, response.Success && response.Value?.Outcome is not null ? PlayAgainKey : null);
    }

    public async Task PlayAgainAsync()
    {
        if (View is not null)
        {
            Show(await sessions.StartAgainAsync(View.SessionId, Token), FocusTargets.First);
        }
    }

    protected override async Task LeaveAsync(TicTacToeSessionView view) =>
        await sessions.LeaveSessionAsync(view.SessionId, CancellationToken.None);

    private PresentedControl Present(TicTacToeSessionCell cell)
    {
        bool winning = View!.Outcome?.WinningLines.SelectMany(line => line).Any(position => position == cell.Position) == true;
        return new PresentedControl(
            cell.Position.ToString(),
            cell.Mark?.ToString() ?? "\u00A0",
            winning ? $"{cell.Name}, in winning line" : cell.Name,
            Tone: cell.Mark?.ToString().ToLowerInvariant(),
            IsHighlighted: winning);
    }
}
