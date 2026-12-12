namespace vc.Gamer.Engine.BoardGames.Contract.Checkers;

/// <summary>A board square: column A to H left to right, row 1 to 8 bottom to top. Play uses the dark squares, where column and row parity match (A1 is dark). Any value may be submitted; the Engine rejects squares outside the board.</summary>
public sealed record CheckersSquare(char Column, int Row)
{
    public override string ToString() => $"{Column}{Row}";
}
