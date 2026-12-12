namespace vc.Gamer.Manager.GameSession.Contract;

/// <summary>A board square: file A to H left to right, rank 1 to 8 from White's side. The rules reject squares outside the board.</summary>
public sealed record ChessSessionSquare(char File, int Rank)
{
    public override string ToString() => $"{File}{Rank}";
}
