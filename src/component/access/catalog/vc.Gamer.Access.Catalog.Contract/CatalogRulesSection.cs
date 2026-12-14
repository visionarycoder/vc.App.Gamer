namespace vc.Gamer.Access.Catalog.Contract;

/// <summary>One titled section of a game's rules text (Goal, Rules, Tips).</summary>
public sealed record CatalogRulesSection(string Heading, string Text);
