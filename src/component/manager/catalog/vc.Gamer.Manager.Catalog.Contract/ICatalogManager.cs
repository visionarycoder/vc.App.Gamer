using vc.Ifx.Component;

namespace vc.Gamer.Manager.Catalog.Contract;

public interface ICatalogManager
{
    /// <summary>Lists every game once in planned sequence, with its category and availability (SHELL-FR-001).</summary>
    Task<ComponentResponse<IReadOnlyList<CatalogEntry>>> ListGamesAsync(CancellationToken cancellationToken);

    /// <summary>Returns the rules text (Goal, Rules, Tips) of one game, identical for every client (UI-FR-006). An unknown game key is a rejection.</summary>
    Task<ComponentResponse<IReadOnlyList<RulesSection>>> GetRulesAsync(string gameKey, CancellationToken cancellationToken);
}
