using System.Buffers.Text;
using System.Security.Cryptography;
using vc.Gamer.Access.GameState.Contract;
using vc.Ifx.Component;
using vc.Ifx.Errors;

namespace vc.Gamer.Access.GameState.Service;

public sealed class GameStateAccess : IGameStateAccess
{
    private const int KeyBytes = 16;

    private readonly object gate = new();
    private readonly Dictionary<string, GameStateRecord> records = [];

    public Task<ComponentResponse<GameStateRecord>> CreateAsync(string gameKey, string board, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(gameKey);
        ArgumentNullException.ThrowIfNull(board);

        var record = new GameStateRecord(new SessionKey(Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(KeyBytes))), gameKey, board, 1);
        lock (gate)
        {
            records.Add(record.Key.Value, record);
        }

        return Task.FromResult(new ComponentResponse<GameStateRecord>(true, record));
    }

    public Task<ComponentResponse<GameStateRecord>> ReadAsync(SessionKey key, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(key);

        lock (gate)
        {
            return Task.FromResult(records.TryGetValue(key.Value, out GameStateRecord? record)
                ? new ComponentResponse<GameStateRecord>(true, record)
                : NotFound<GameStateRecord>());
        }
    }

    public Task<ComponentResponse<GameStateRecord>> ReplaceAsync(SessionKey key, string board, long expectedRevision, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(board);

        lock (gate)
        {
            if (!records.TryGetValue(key.Value, out GameStateRecord? current))
            {
                return Task.FromResult(NotFound<GameStateRecord>());
            }

            if (current.Revision != expectedRevision)
            {
                return Task.FromResult(Failure<GameStateRecord>(GameStateReasonCodes.StaleRevision, nameof(GameStateReasonCodes.StaleRevision), "The stored game changed since it was read."));
            }

            GameStateRecord replaced = current with { Board = board, Revision = current.Revision + 1 };
            records[key.Value] = replaced;
            return Task.FromResult(new ComponentResponse<GameStateRecord>(true, replaced));
        }
    }

    public Task<ComponentResponse> RemoveAsync(SessionKey key, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(key);

        lock (gate)
        {
            return Task.FromResult(records.Remove(key.Value) ? new ComponentResponse(true) : NotFound());
        }
    }

    private static ComponentResponse<T> NotFound<T>() =>
        Failure<T>(GameStateReasonCodes.NotFound, nameof(GameStateReasonCodes.NotFound), "No stored game has that key.");

    private static ComponentResponse NotFound() =>
        new(false, new ErrorCollection([Error(GameStateReasonCodes.NotFound, nameof(GameStateReasonCodes.NotFound), "No stored game has that key.")]));

    private static ComponentResponse<T> Failure<T>(string code, string name, string description) =>
        new(false, default, new ErrorCollection([Error(code, name, description)]));

    private static Error Error(string code, string name, string description) =>
        new(name, new(code), description, IsRecoverableError.No);
}
