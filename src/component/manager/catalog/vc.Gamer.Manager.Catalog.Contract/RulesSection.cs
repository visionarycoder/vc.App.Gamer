namespace vc.Gamer.Manager.Catalog.Contract;

/// <summary>One titled section of a game's rules text, shared by both clients (UI-FR-006).</summary>
public sealed record RulesSection(string Heading, string Text);
