using vc.Ifx.Component;

namespace vc.Gamer.Access.GameState.Contract;

/// <summary>Stores game state per session. Nothing outlives the process in the default implementation.</summary>
public interface IGameStateAccess
{
    Task<ComponentResponse<GameStateRecord>> CreateAsync(string gameKey, string board, CancellationToken cancellationToken);

    /// <summary>Fails with <see cref="GameStateReasonCodes.NotFound"/> for an unknown key.</summary>
    Task<ComponentResponse<GameStateRecord>> ReadAsync(SessionKey key, CancellationToken cancellationToken);

    /// <summary>Fails with <see cref="GameStateReasonCodes.StaleRevision"/> unless <paramref name="expectedRevision"/> is the stored revision.</summary>
    Task<ComponentResponse<GameStateRecord>> ReplaceAsync(SessionKey key, string board, long expectedRevision, CancellationToken cancellationToken);

    Task<ComponentResponse> RemoveAsync(SessionKey key, CancellationToken cancellationToken);
}
