namespace vc.Gamer.Access.GameState.Contract;

/// <summary>
/// A stored game. <paramref name="Board"/> is text written and read by the owning Manager; Access never interprets it.
/// <paramref name="Revision"/> starts at 1 and rises on every replacement.
/// </summary>
public sealed record GameStateRecord(SessionKey Key, string GameKey, string Board, long Revision);
