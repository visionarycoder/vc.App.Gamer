namespace vc.Gamer.Engine.BoardGames.Contract.Chess;

public sealed record ChessPiece(ChessSide Side, ChessPieceKind Kind)
{
    public override string ToString() => $"{Side} {Kind}".ToLowerInvariant();
}
