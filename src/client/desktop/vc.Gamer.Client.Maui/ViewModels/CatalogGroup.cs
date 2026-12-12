namespace vc.Gamer.Client.Maui.ViewModels;

/// <summary>A category heading and its games.</summary>
public sealed record CatalogGroup(string Heading, IReadOnlyList<CatalogItem> Items);
