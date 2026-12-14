namespace vc.Gamer.Client.Maui.ViewModels;

/// <summary>Remembers which games have shown their first-play hint. Only a "seen" flag per game is kept (security review: no gameplay data in the preference store).</summary>
public interface IFirstPlayStore
{
    bool IsSeen(string gameKey);

    void MarkSeen(string gameKey);

    void Reset(string gameKey);
}
