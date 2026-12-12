namespace vc.Gamer.Client.Maui.ViewModels;

/// <summary>A named pile of cards: its visible cards, the text for an empty pile and the move-here target while a card is selected.</summary>
public sealed record PilePresentation(string Name, IReadOnlyList<PresentedControl> Items, string? EmptyText, PresentedControl? Target);
