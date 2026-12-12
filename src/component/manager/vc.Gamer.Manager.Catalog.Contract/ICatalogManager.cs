using vc.Ifx.Component;

namespace vc.Gamer.Manager.Catalog.Contract;

public interface ICatalogManager
{
    /// <summary>Lists every game once in planned sequence, with its category and availability (SHELL-FR-001).</summary>
    Task<ComponentResponse<IReadOnlyList<CatalogEntry>>> ListGamesAsync(CancellationToken cancellationToken);
}
