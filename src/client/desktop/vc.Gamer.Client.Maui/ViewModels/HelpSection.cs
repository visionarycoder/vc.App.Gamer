namespace vc.Gamer.Client.Maui.ViewModels;

/// <summary>A titled block of the help page: a paragraph, or a list of lines for the controls.</summary>
public sealed record HelpSection(string Heading, IReadOnlyList<string> Lines);
