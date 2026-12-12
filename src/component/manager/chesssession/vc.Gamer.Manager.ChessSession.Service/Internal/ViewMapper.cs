using vc.Gamer.Engine.ChessRefereeing.Contract;
using vc.Gamer.Manager.ChessSession.Contract;

namespace vc.Gamer.Manager.ChessSession.Service.Internal;

internal static class ViewMapper
{
    public static SessionView ToSessionView(string sessionId, ChessView view) => new(
        sessionId,
        [.. view.Squares.Select(square => new SessionCell(ToSquare(square.Square), ToPiece(square.Piece), square.Name))],
        ToSide(view.ActiveSide),
        view.InCheck,
        view.CheckedKing is null ? null : ToSquare(view.CheckedKing),
        view.Outcome is null ? null : new SessionOutcome(ToOutcomeKind(view.Outcome.Kind), ToSide(view.Outcome.Winner)),
        view.Status);

    public static ChessSide ToEngine(SessionSide side) => side == SessionSide.White ? ChessSide.White : ChessSide.Black;

    public static ChessSquare ToEngine(SessionSquare square) => new(square.File, square.Rank);

    private static SessionSquare ToSquare(ChessSquare square) => new(square.File, square.Rank);

    private static SessionPiece? ToPiece(ChessPiece? piece) =>
        piece is null ? null : new SessionPiece(ToSide(piece.Side)!.Value, (SessionPieceKind)(int)piece.Kind);

    private static SessionOutcomeKind ToOutcomeKind(ChessOutcomeKind kind) => kind switch
    {
        ChessOutcomeKind.Checkmate => SessionOutcomeKind.Checkmate,
        ChessOutcomeKind.Stalemate => SessionOutcomeKind.Stalemate,
        ChessOutcomeKind.FiftyMoveRule => SessionOutcomeKind.FiftyMoveRule,
        ChessOutcomeKind.ThreefoldRepetition => SessionOutcomeKind.ThreefoldRepetition,
        _ => SessionOutcomeKind.InsufficientMaterial,
    };

    private static SessionSide? ToSide(ChessSide? side) => side switch
    {
        ChessSide.White => SessionSide.White,
        ChessSide.Black => SessionSide.Black,
        _ => null,
    };
}
