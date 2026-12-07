namespace Gamer.Ifx;

/// <summary>
/// Creates sessions for one game. Games register a factory in the <see cref="GameCatalog"/>;
/// the shell resolves a descriptor to a factory and starts sessions through it.
/// </summary>
public interface IGameFactory
{
    /// <summary>The catalog identity declared by this game.</summary>
    GameDescriptor Descriptor { get; }

    /// <summary>Creates a fresh session governed by this game's rules engine.</summary>
    IGameSession CreateSession();
}
