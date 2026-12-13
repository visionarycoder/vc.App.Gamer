using vc.Gamer.Engine.BoardGames.Contract.Checkers;
using vc.Gamer.Manager.GameSession.Contract;

namespace vc.Gamer.Manager.GameSession.Service.Adapters.Checkers.Internal;

internal static class ViewMapper
{
    public static CheckersSessionView ToSessionView(string sessionId, CheckersView view) => new(
        sessionId,
        [.. view.Squares.Select(square => new CheckersSessionSquare(ToPosition(square.Square), ToPiece(square.Piece), square.Name))],
        ToSide(view.ActiveSide),
        view.Outcome is null ? null : ToOutcome(view.Outcome),
        [.. view.LegalMoves.Select(option => new CheckersSessionMoveOption(ToPosition(option.From), ToPosition(option.To), option.IsCapture))],
        view.ChainFrom is null ? null : ToPosition(view.ChainFrom),
        view.Status);

    public static CheckersSide ToEngine(CheckersSessionSide side) => side == CheckersSessionSide.Red ? CheckersSide.Red : CheckersSide.Black;

    public static CheckersSquare ToEngine(CheckersSessionPosition position) => new(position.Column, position.Row);

    public static CheckersSessionSide ToSession(CheckersSide side) => side == CheckersSide.Red ? CheckersSessionSide.Red : CheckersSessionSide.Black;

    public static CheckersSessionPosition ToSession(CheckersSquare square) => new(square.Column, square.Row);

    private static CheckersSessionOutcome ToOutcome(CheckersOutcome outcome) => new(
        outcome.Kind == CheckersOutcomeKind.Win ? CheckersSessionOutcomeKind.Win : CheckersSessionOutcomeKind.Draw,
        ToSide(outcome.Winner),
        outcome.Reason);

    private static CheckersSessionPosition ToPosition(CheckersSquare square) => new(square.Column, square.Row);

    private static CheckersSessionPiece? ToPiece(CheckersPiece? piece) => piece is null
        ? null
        : new CheckersSessionPiece(ToSide(piece.Side)!.Value, piece.Kind == CheckersPieceKind.King ? CheckersSessionPieceKind.King : CheckersSessionPieceKind.Man);

    private static CheckersSessionSide? ToSide(CheckersSide? side) => side switch
    {
        CheckersSide.Red => CheckersSessionSide.Red,
        CheckersSide.Black => CheckersSessionSide.Black,
        _ => null,
    };
}
