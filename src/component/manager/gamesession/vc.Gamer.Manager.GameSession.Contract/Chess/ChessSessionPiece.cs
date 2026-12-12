namespace vc.Gamer.Manager.GameSession.Contract;

public sealed record ChessSessionPiece(ChessSessionSide Side, ChessSessionPieceKind Kind)
{
    public override string ToString() => $"{Side} {Kind}".ToLowerInvariant();
}
