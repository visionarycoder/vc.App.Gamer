using vc.Gamer.Manager.Catalog.Contract;

namespace vc.Gamer.Client.Maui.ViewModels;

/// <summary>The catalog: games grouped by category; a game without an available screen in this client is shown as unavailable.</summary>
/// <param name="catalog">The Catalog Manager.</param>
/// <param name="screenKeys">Game keys this client has a screen for.</param>
public sealed class CatalogViewModel(ICatalogManager catalog, IReadOnlyCollection<string> screenKeys)
{
    public bool Failed { get; private set; }

    public bool IsLoaded { get; private set; }

    public IReadOnlyList<CatalogGroup> Groups { get; private set; } = [];

    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        var response = await catalog.ListGamesAsync(cancellationToken);
        Failed = !response.Success;
        Groups =
        [
            .. (response.Value ?? [])
                .GroupBy(entry => entry.Category)
                .Select(group => new CatalogGroup(
                    $"{group.Key} games",
                    [.. group.Select(entry => new CatalogItem(
                        entry.GameKey,
                        entry.Name,
                        entry.Availability == GameAvailability.Available && screenKeys.Contains(entry.GameKey)))])),
        ];
        IsLoaded = true;
    }
}
