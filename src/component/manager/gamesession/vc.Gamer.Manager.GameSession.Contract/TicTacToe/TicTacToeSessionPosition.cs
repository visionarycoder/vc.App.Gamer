namespace vc.Gamer.Manager.GameSession.Contract;

/// <summary>A board position: column A to C left to right, row 1 to 3 top to bottom. The rules reject positions outside the board.</summary>
public sealed record TicTacToeSessionPosition(char Column, int Row)
{
    public override string ToString() => $"{Column}{Row}";
}
