namespace vc.Gamer.Manager.TicTacToeSession.Contract;

/// <summary>A board position: column A to C left to right, row 1 to 3 top to bottom. The rules reject positions outside the board.</summary>
public sealed record SessionPosition(char Column, int Row)
{
    public override string ToString() => $"{Column}{Row}";
}
