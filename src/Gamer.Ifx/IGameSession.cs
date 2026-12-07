namespace Gamer.Ifx;

/// <summary>
/// One running instance of a game, governed by that game's rules engine.
/// The shell observes IsFinished and ResultText; it never decides legality or outcomes.
/// </summary>
public interface IGameSession
{
    /// <summary>The catalog identity of the game this session belongs to.</summary>
    GameDescriptor Descriptor { get; }

    /// <summary>True once the rules engine has reached a terminal state for this session.</summary>
    bool IsFinished { get; }

    /// <summary>The result the rules engine reports; empty until a terminal state is reached.</summary>
    string? ResultText { get; }

    /// <summary>Starts a fresh session state with no inherited moves, exactly as the game rules require.</summary>
    void NewGame();
}
