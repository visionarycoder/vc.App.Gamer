namespace vc.Gamer.Engine.ChessRefereeing.Contract;

public sealed record ChessPiece(ChessSide Side, ChessPieceKind Kind)
{
    public override string ToString() => $"{Side} {Kind}".ToLowerInvariant();
}
