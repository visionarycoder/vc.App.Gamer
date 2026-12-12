namespace vc.Gamer.Engine.BoardGames.Contract.Chess;

/// <summary>A board square: file A to H left to right, rank 1 to 8 from White's side. Any value may be submitted; the Engine rejects squares outside the board.</summary>
public sealed record ChessSquare(char File, int Rank)
{
    public override string ToString() => $"{File}{Rank}";
}
