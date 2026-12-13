using vc.Gamer.Engine.BoardGames.Contract.Chess;
using vc.Gamer.Manager.GameSession.Contract;

namespace vc.Gamer.Manager.GameSession.Service.Adapters.Chess.Internal;

internal static class ViewMapper
{
    public static ChessSessionView ToSessionView(string sessionId, ChessView view) => new(
        sessionId,
        [.. view.Squares.Select(square => new ChessSessionCell(ToSquare(square.Square), ToPiece(square.Piece), square.Name))],
        ToSide(view.ActiveSide),
        view.InCheck,
        view.CheckedKing is null ? null : ToSquare(view.CheckedKing),
        view.Outcome is null ? null : new ChessSessionOutcome(ToOutcomeKind(view.Outcome.Kind), ToSide(view.Outcome.Winner)),
        view.Status);

    public static ChessSide ToEngine(ChessSessionSide side) => side == ChessSessionSide.White ? ChessSide.White : ChessSide.Black;

    public static ChessSquare ToEngine(ChessSessionSquare square) => new(square.File, square.Rank);

    public static ChessSessionSide ToSession(ChessSide side) => side == ChessSide.White ? ChessSessionSide.White : ChessSessionSide.Black;

    public static ChessSessionSquare ToSession(ChessSquare square) => ToSquare(square);

    private static ChessSessionSquare ToSquare(ChessSquare square) => new(square.File, square.Rank);

    private static ChessSessionPiece? ToPiece(ChessPiece? piece) =>
        piece is null ? null : new ChessSessionPiece(ToSide(piece.Side)!.Value, (ChessSessionPieceKind)(int)piece.Kind);

    private static ChessSessionOutcomeKind ToOutcomeKind(ChessOutcomeKind kind) => kind switch
    {
        ChessOutcomeKind.Checkmate => ChessSessionOutcomeKind.Checkmate,
        ChessOutcomeKind.Stalemate => ChessSessionOutcomeKind.Stalemate,
        ChessOutcomeKind.FiftyMoveRule => ChessSessionOutcomeKind.FiftyMoveRule,
        ChessOutcomeKind.ThreefoldRepetition => ChessSessionOutcomeKind.ThreefoldRepetition,
        _ => ChessSessionOutcomeKind.InsufficientMaterial,
    };

    private static ChessSessionSide? ToSide(ChessSide? side) => side switch
    {
        ChessSide.White => ChessSessionSide.White,
        ChessSide.Black => ChessSessionSide.Black,
        _ => null,
    };
}
