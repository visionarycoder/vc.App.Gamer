namespace vc.Gamer.Access.Catalog.Contract;

/// <summary>
/// One game of the catalog document. <paramref name="Shipped"/> is false for a planned game.
/// <paramref name="Engine"/> names the rule-engine family that plays the game; planned games may leave it empty.
/// <paramref name="Rules"/> is the game's rules text, shown by both clients; a planned game may leave it empty.
/// </summary>
public sealed record CatalogGame(string Key, string Name, CatalogGameCategory Category, int Sequence, bool Shipped, string? Engine = null, IReadOnlyList<CatalogRulesSection>? Rules = null);
