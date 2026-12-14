using vc.Gamer.Client.Maui.ViewModels;

namespace vc.Gamer.Client.Maui;

/// <summary>The first-play flags in MAUI Preferences, next to the deck choice.</summary>
internal sealed class PreferencesFirstPlayStore : IFirstPlayStore
{
    private const string Prefix = "gamer.firstplay.";

    public bool IsSeen(string gameKey) => Preferences.Default.Get(Prefix + gameKey, false);

    public void MarkSeen(string gameKey) => Preferences.Default.Set(Prefix + gameKey, true);

    public void Reset(string gameKey) => Preferences.Default.Remove(Prefix + gameKey);
}
