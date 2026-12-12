namespace vc.Gamer.Engine.BoardGames.Contract.Checkers;

/// <summary>A move the active side may make now.</summary>
public sealed record CheckersMoveOption(CheckersSquare From, CheckersSquare To, bool IsCapture);
