namespace vc.Gamer.Access.Catalog.Contract;

/// <summary>One game of the catalog document. <paramref name="Shipped"/> is false for a planned game.</summary>
public sealed record CatalogGame(string Key, string Name, CatalogGameCategory Category, int Sequence, bool Shipped);
