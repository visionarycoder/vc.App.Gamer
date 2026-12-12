namespace vc.Gamer.Manager.ChessSession.Contract;

public sealed record SessionPiece(SessionSide Side, SessionPieceKind Kind)
{
    public override string ToString() => $"{Side} {Kind}".ToLowerInvariant();
}
