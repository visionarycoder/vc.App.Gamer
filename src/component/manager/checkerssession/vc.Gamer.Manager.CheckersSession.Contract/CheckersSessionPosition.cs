namespace vc.Gamer.Manager.CheckersSession.Contract;

/// <summary>A board position: column A to H left to right, row 1 to 8 bottom to top. The rules reject positions outside the board.</summary>
public sealed record CheckersSessionPosition(char Column, int Row)
{
    public override string ToString() => $"{Column}{Row}";
}
