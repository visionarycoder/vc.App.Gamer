namespace Gamer.Ifx;

/// <summary>
/// Stable catalog identity for one game: key, display name, category and availability.
/// The shell never invents rules; it presents what the registered factory declares.
/// </summary>
/// <param name="Key">Stable unique key used by the catalog and saved records.</param>
/// <param name="DisplayName">Name shown in the catalog.</param>
/// <param name="Category">The single catalog category for this game.</param>
/// <param name="IsAvailable">Whether the game can currently be started.</param>
public sealed record GameDescriptor(string Key, string DisplayName, GameCategory Category, bool IsAvailable = true)
{
    /// <summary>Throws when the key is null, empty or whitespace.</summary>
    public GameDescriptor Validate()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(Key);
        ArgumentException.ThrowIfNullOrWhiteSpace(DisplayName);
        return this;
    }
}
