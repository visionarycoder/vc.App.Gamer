namespace vc.Gamer.Manager.Catalog.Contract;

/// <summary>A game as the shell lists it. A planned game is listed but cannot be started.</summary>
public sealed record CatalogEntry(string GameKey, string Name, GameCategory Category, GameAvailability Availability, int Sequence);
