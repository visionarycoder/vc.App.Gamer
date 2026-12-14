using vc.Gamer.Manager.Catalog.Contract;

namespace vc.Gamer.Client.Maui.ViewModels;

/// <summary>A game's help page (UI-FR-006): Goal, Rules and Tips from the Catalog Manager and this client's Controls, in the same order as the web client.</summary>
/// <param name="catalog">The Catalog Manager.</param>
/// <param name="gameKey">Catalog game key.</param>
public sealed class HelpViewModel(ICatalogManager catalog, string gameKey)
{
    public bool Failed { get; private set; }

    public string Title { get; private set; } = "How to play";

    public IReadOnlyList<HelpSection> Sections { get; private set; } = [];

    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        var games = await catalog.ListGamesAsync(cancellationToken);
        CatalogEntry? entry = games.Value?.FirstOrDefault(candidate => candidate.GameKey == gameKey);
        var rules = entry is null || !HelpContent.IsKnown(gameKey) ? null : await catalog.GetRulesAsync(gameKey, cancellationToken);
        if (entry is null || rules is not { Success: true, Value: not null })
        {
            Failed = true;
            return;
        }

        Title = $"How to play {entry.Name}";
        List<HelpSection> sections = [.. rules.Value.Where(section => section.Heading != "Tips").Select(section => new HelpSection(section.Heading, [section.Text]))];
        int afterRules = sections.FindIndex(section => section.Heading == "Rules") + 1;
        sections.Insert(afterRules, new HelpSection("Controls", HelpContent.Controls(gameKey)));
        sections.AddRange(rules.Value.Where(section => section.Heading == "Tips").Select(section => new HelpSection(section.Heading, [section.Text])));
        Sections = sections;
    }
}
