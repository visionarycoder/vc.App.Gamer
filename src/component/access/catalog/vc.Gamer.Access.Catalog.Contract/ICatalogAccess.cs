using vc.Ifx.Component;

namespace vc.Gamer.Access.Catalog.Contract;

/// <summary>Read-only access to the catalog document. A malformed document is a fault, never an empty list.</summary>
public interface ICatalogAccess
{
    /// <summary>Returns every game in the document in document order.</summary>
    Task<ComponentResponse<IReadOnlyList<CatalogGame>>> ListGamesAsync(CancellationToken cancellationToken);
}
