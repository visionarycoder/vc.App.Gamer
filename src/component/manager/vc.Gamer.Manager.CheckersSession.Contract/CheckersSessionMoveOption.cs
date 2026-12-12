namespace vc.Gamer.Manager.CheckersSession.Contract;

/// <summary>A step the active side may make now.</summary>
public sealed record CheckersSessionMoveOption(CheckersSessionPosition From, CheckersSessionPosition To, bool IsCapture);
