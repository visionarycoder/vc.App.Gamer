using vc.Ifx.Component;
using vc.Ifx.Errors;

namespace vc.Gamer.Manager.GameSession.Contract;

/// <summary>Narrows a session response to one game's typed view, keeping any errors and faults.</summary>
public static class GameSessionResponses
{
    public static ComponentResponse<TView> As<TView>(this ComponentResponse<GameSessionView> response)
        where TView : GameSessionView
    {
        ArgumentNullException.ThrowIfNull(response);

        if (response.Value is null || response.Value is TView)
        {
            return new ComponentResponse<TView>(response.Success, response.Value as TView, response.ErrorsCollection, response.FaultsCollection);
        }

        return new ComponentResponse<TView>(false, null, ErrorCollection.Empty, new FaultCollection([new Fault(GameSessionReasonCodes.ViewMismatch, "The session belongs to a different game.")]));
    }

    public static async Task<ComponentResponse<TView>> As<TView>(this Task<ComponentResponse<GameSessionView>> response)
        where TView : GameSessionView =>
        (await response.ConfigureAwait(false)).As<TView>();
}
