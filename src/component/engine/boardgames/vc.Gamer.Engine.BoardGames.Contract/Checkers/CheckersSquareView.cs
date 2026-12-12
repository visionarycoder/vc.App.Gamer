namespace vc.Gamer.Engine.BoardGames.Contract.Checkers;

/// <summary>A square as a viewer sees it. <paramref name="Name"/> is the accessible name, such as "B3, Red man" or "A1, empty".</summary>
public sealed record CheckersSquareView(CheckersSquare Square, CheckersPiece? Piece, string Name);
