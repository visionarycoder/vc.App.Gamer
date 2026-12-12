using vc.Gamer.Access.Catalog.Contract;
using vc.Gamer.Manager.Catalog.Contract;
using vc.Ifx.Component;

namespace vc.Gamer.Manager.Catalog.Service;

public sealed class CatalogManager(ICatalogAccess catalogAccess) : ICatalogManager
{
    public async Task<ComponentResponse<IReadOnlyList<CatalogEntry>>> ListGamesAsync(CancellationToken cancellationToken)
    {
        ComponentResponse<IReadOnlyList<CatalogGame>> games = await catalogAccess.ListGamesAsync(cancellationToken);
        if (!games.Success || games.Value is null)
        {
            return new ComponentResponse<IReadOnlyList<CatalogEntry>>(false, null, games.ErrorsCollection, games.FaultsCollection);
        }

        CatalogEntry[] entries =
        [
            .. games.Value
                .OrderBy(game => game.Sequence)
                .Select(game => new CatalogEntry(
                    game.Key,
                    game.Name,
                    game.Category switch
                    {
                        CatalogGameCategory.Board => GameCategory.Board,
                        CatalogGameCategory.Card => GameCategory.Card,
                        _ => GameCategory.Strategy,
                    },
                    game.Shipped ? GameAvailability.Available : GameAvailability.Planned,
                    game.Sequence)),
        ];

        return new ComponentResponse<IReadOnlyList<CatalogEntry>>(true, entries);
    }
}
