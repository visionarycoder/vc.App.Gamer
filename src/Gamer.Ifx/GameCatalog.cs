namespace Gamer.Ifx;

/// <summary>
/// The shell's catalog: registered games grouped by category, in stable order.
/// Registration is explicit; a game that is not registered cannot appear in the shell.
/// </summary>
public sealed class GameCatalog
{
    private readonly List<IGameFactory> factories = [];

    /// <summary>Registers a game factory. Duplicate keys are rejected.</summary>
    /// <param name="factory">The game to register. Its descriptor is validated.</param>
    /// <exception cref="ArgumentException">The key is null, empty or whitespace.</exception>
    /// <exception cref="InvalidOperationException">A game with the same key is already registered.</exception>
    public void Register(IGameFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        factory.Descriptor.Validate();
        if (factories.Exists(f => f.Descriptor.Key == factory.Descriptor.Key))
        {
            throw new InvalidOperationException($"Game '{factory.Descriptor.Key}' is already registered.");
        }

        factories.Add(factory);
    }

    /// <summary>All registered games, ordered by category then display name.</summary>
    public IReadOnlyList<GameDescriptor> Games =>
        factories.ConvertAll(f => f.Descriptor)
                 .OrderBy(d => d.Category)
                 .ThenBy(d => d.DisplayName, StringComparer.Ordinal)
                 .ToList();

    /// <summary>Resolves the factory for a registered key, or null when the key is unknown.</summary>
    /// <param name="key">The catalog key to resolve.</param>
    /// <returns>The registered factory, or null.</returns>
    public IGameFactory? Find(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        return factories.Find(f => f.Descriptor.Key == key);
    }
}
