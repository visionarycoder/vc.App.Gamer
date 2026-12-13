using vc.Gamer.Manager.GameSession.Contract;
using vc.Ifx.Component;

namespace vc.Gamer.Manager.GameSession.Service;

/// <summary>
/// The Manager's private, normalized view of a game's rule engine.
/// An adapter over each Engine family contract implements it; the manager chooses one by the catalog's engine family and game key.
/// Game state travels as an opaque snapshot text.
/// </summary>
internal interface IGameEngine
{
    /// <summary>The catalog game key this engine plays.</summary>
    string GameKey { get; }

    /// <summary>The catalog engine family this engine belongs to.</summary>
    string Family { get; }

    /// <summary>Starts a game; the snapshot of a finished or running game is passed to start again, or null for the first game.</summary>
    ComponentResponse<string> Start(string? snapshot);

    /// <summary>Applies an action to the game held in the snapshot and returns the new snapshot.</summary>
    ComponentResponse<string> Apply(string snapshot, GameAction action);

    /// <summary>Lists the actions the game held in the snapshot accepts now; rejected when no game is in play.</summary>
    ComponentResponse<IReadOnlyList<GameAction>> LegalActions(string snapshot);

    /// <summary>Checks an action against the game held in the snapshot without keeping the result.</summary>
    ComponentResponse Check(string snapshot, GameAction action);

    /// <summary>Describes the game held in the snapshot as a typed session view.</summary>
    ComponentResponse<GameSessionView> ViewOf(string sessionId, string snapshot);
}
