using vc.Ifx.Component;

namespace vc.Gamer.Client.Maui.ViewModels;

/// <summary>Holds the Manager's latest view for one game and the rejection of the last action.</summary>
/// <typeparam name="TView">The game's Manager session view.</typeparam>
public abstract class GameViewModelBase<TView> : IGameViewModel
    where TView : class
{
    private readonly CancellationTokenSource disposal = new();

    public event EventHandler? Changed;

    public bool IsStarted => View is not null;

    public abstract string StatusLine { get; }

    public string? Rejection { get; private set; }

    public string? FocusKey { get; private set; }

    protected CancellationToken Token => disposal.Token;

    protected TView? View { get; private set; }

    protected abstract string UpdateFailureText { get; }

    public abstract Task StartAsync();

    public virtual void CancelSelection()
    {
    }

    public async ValueTask DisposeAsync()
    {
        await disposal.CancelAsync();
        disposal.Dispose();
        if (View is not null)
        {
            await LeaveAsync(View);
        }
    }

    protected abstract Task LeaveAsync(TView view);

    protected virtual void OnViewChanged(bool success)
    {
    }

    /// <summary>Takes the Manager's view when there is one and shows the rejection when the action failed.</summary>
    protected void Show(ComponentResponse<TView> response, string? focusKey = null)
    {
        if (response.Value is not null)
        {
            View = response.Value;
            OnViewChanged(response.Success);
        }

        Rejection = response.Success
            ? null
            : string.Join(" ", response.ErrorsCollection.Select(error => error.Description).DefaultIfEmpty(UpdateFailureText));
        FocusKey = focusKey;
        Notify();
    }

    /// <summary>Redraws after a local selection change, clearing the previous rejection.</summary>
    protected void Refresh()
    {
        Rejection = null;
        FocusKey = null;
        Notify();
    }

    protected void Reject(string text)
    {
        Rejection = text;
        FocusKey = null;
        Notify();
    }

    protected void Notify() => Changed?.Invoke(this, EventArgs.Empty);
}
