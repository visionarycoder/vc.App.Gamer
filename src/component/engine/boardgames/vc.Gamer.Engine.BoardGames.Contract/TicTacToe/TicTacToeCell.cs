namespace vc.Gamer.Engine.BoardGames.Contract.TicTacToe;

/// <summary>A board position: column A to C left to right, row 1 to 3 top to bottom. Any value may be submitted; the Engine rejects positions outside the board.</summary>
public sealed record TicTacToeCell(char Column, int Row)
{
    public override string ToString() => $"{Column}{Row}";
}
