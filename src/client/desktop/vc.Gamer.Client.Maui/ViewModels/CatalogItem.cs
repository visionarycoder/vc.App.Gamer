namespace vc.Gamer.Client.Maui.ViewModels;

/// <summary>One game in the catalog.</summary>
public sealed record CatalogItem(string GameKey, string Name, bool IsPlayable)
{
    /// <summary>The text shown: the name, or the name with the unavailable note.</summary>
    public string Text => IsPlayable ? Name : $"{Name} (not yet available)";
}
