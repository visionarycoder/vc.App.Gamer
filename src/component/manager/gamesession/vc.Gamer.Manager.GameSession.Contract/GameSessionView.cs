namespace vc.Gamer.Manager.GameSession.Contract;

/// <summary>Common shape of every game's session view; each game derives its own typed view.</summary>
/// <param name="SessionId">The session the view belongs to.</param>
/// <param name="Status">A plain-language status line for the player.</param>
public abstract record GameSessionView(string SessionId, string Status);

/// <summary>A player's request to a game; each game defines its own typed actions.</summary>
public abstract record GameAction;
