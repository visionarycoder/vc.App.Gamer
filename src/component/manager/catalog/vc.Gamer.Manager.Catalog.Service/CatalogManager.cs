using vc.Gamer.Access.Catalog.Contract;
using vc.Gamer.Manager.Catalog.Contract;
using vc.Ifx.Component;
using vc.Ifx.Errors;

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

    public async Task<ComponentResponse<IReadOnlyList<RulesSection>>> GetRulesAsync(string gameKey, CancellationToken cancellationToken)
    {
        ComponentResponse<IReadOnlyList<CatalogGame>> games = await catalogAccess.ListGamesAsync(cancellationToken);
        if (!games.Success || games.Value is null)
        {
            return new ComponentResponse<IReadOnlyList<RulesSection>>(false, null, games.ErrorsCollection, games.FaultsCollection);
        }

        CatalogGame? game = games.Value.FirstOrDefault(candidate => candidate.Key == gameKey);
        if (game is null)
        {
            const string code = CatalogManagerReasonCodes.UnknownGame;
            return new ComponentResponse<IReadOnlyList<RulesSection>>(false, null, new ErrorCollection([new Error(code, new(code), "There is no such game.", IsRecoverableError.No)]), FaultCollection.Empty);
        }

        RulesSection[] sections = [.. (game.Rules ?? []).Select(section => new RulesSection(section.Heading, section.Text))];
        return new ComponentResponse<IReadOnlyList<RulesSection>>(true, sections);
    }
}
