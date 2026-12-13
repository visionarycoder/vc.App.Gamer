using System.Globalization;
using vc.Gamer.Engine.BoardGames.Contract.Checkers;
using vc.Gamer.Engine.BoardGames.Service.Checkers.Internal;
using vc.Ifx.Component;

namespace vc.Gamer.Engine.BoardGames.Service.Checkers;

/// <summary>
/// American checkers (ADR-013): men move and capture forward only, kings one square in any direction, captures are mandatory
/// and chains must continue. A man crowned during a capture ends the turn. The draw counter counts moves with no capture and
/// no man move; 80 of them (40 by each side) draw the game.
/// </summary>
public sealed class CheckersRefereeingEngine : ICheckersRefereeingEngine
{
    public ComponentResponse<CheckersState> Start(CheckersState current)
    {
        ArgumentNullException.ThrowIfNull(current);
        return current.Phase == CheckersPhase.InPlay
            ? Rejection.GameInProgress<CheckersState>()
            : Succeed(new CheckersState(CheckersPhase.InPlay, Board.Initial(), CheckersSide.Red, null, null, 0));
    }

    public ComponentResponse<CheckersState> Apply(CheckersState state, CheckersMove move)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(move);
        ArgumentNullException.ThrowIfNull(move.From);
        ArgumentNullException.ThrowIfNull(move.To);

        if (state.Phase != CheckersPhase.InPlay)
        {
            return Rejection.NoActiveGame<CheckersState>();
        }

        CheckersSide side = state.ActiveSide!.Value;
        if (move.Side != side)
        {
            return Rejection.WrongTurn<CheckersState>(move.Side, side);
        }

        foreach (CheckersSquare square in new[] { move.From, move.To })
        {
            if (!Board.InBounds(square))
            {
                return Rejection.OutsideBoard<CheckersState>(square);
            }
        }

        if (!Board.TryIndexOf(move.From, out int from) || state.Squares[from]?.Side != side)
        {
            return Rejection.NotYourPiece<CheckersState>(side, move.From);
        }

        int? chain = ChainIndex(state);
        List<Step> legal = Board.LegalSteps(state.Squares, side, chain);
        bool toIsDark = Board.TryIndexOf(move.To, out int to);
        Step? chosen = toIsDark ? legal.Cast<Step?>().FirstOrDefault(step => step!.Value.From == from && step.Value.To == to) : null;
        if (chosen is null)
        {
            return RejectIllegal(state, legal, chain, from, toIsDark ? to : null, move);
        }

        return Succeed(Play(state, side, chosen.Value));
    }

    public ComponentResponse<IReadOnlyList<CheckersMove>> LegalMoves(CheckersState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        if (state.Phase != CheckersPhase.InPlay)
        {
            return Rejection.NoActiveGame<IReadOnlyList<CheckersMove>>();
        }

        CheckersSide side = state.ActiveSide!.Value;
        return Succeed<IReadOnlyList<CheckersMove>>([.. Board.LegalSteps(state.Squares, side, ChainIndex(state))
            .Select(step => new CheckersMove(side, Board.SquareAt(step.From), Board.SquareAt(step.To)))]);
    }

    public ComponentResponse<CheckersView> ViewOf(CheckersState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        List<CheckersSquareView> squares = [];
        for (int row = 7; row >= 0; row--)
        {
            for (int k = 0; k < 4; k++)
            {
                int index = (row * 4) + k;
                CheckersSquare square = Board.SquareAt(index);
                CheckersPiece? piece = state.Squares[index];
                squares.Add(new CheckersSquareView(square, piece, $"{square}, {Describe(piece)}"));
            }
        }

        List<CheckersMoveOption> options = state.Phase == CheckersPhase.InPlay
            ? [.. Board.LegalSteps(state.Squares, state.ActiveSide!.Value, ChainIndex(state))
                .Select(step => new CheckersMoveOption(Board.SquareAt(step.From), Board.SquareAt(step.To), step.IsCapture))]
            : [];

        CheckersOutcome? outcome = OutcomeOf(state);
        return Succeed(new CheckersView(squares, state.ActiveSide, outcome, options, state.ChainFrom, StatusOf(state, outcome)));
    }

    public ComponentResponse<string> Snapshot(CheckersState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (state.Phase == CheckersPhase.NoGame)
        {
            return Rejection.NoActiveGame<string>();
        }

        char phase = state.Phase switch
        {
            CheckersPhase.InPlay => 'I',
            CheckersPhase.Drawn => 'D',
            _ => state.Winner == CheckersSide.Red ? 'R' : 'B',
        };
        string pieces = new([.. state.Squares.Select(PieceChar)]);
        string active = state.ActiveSide is null ? "-" : SideChar(state.ActiveSide.Value).ToString();
        return Succeed($"{pieces}|{phase}|{active}|{state.ChainFrom?.ToString() ?? "-"}|{state.QuietPlies.ToString(CultureInfo.InvariantCulture)}");
    }

    public ComponentResponse<CheckersState> Restore(string snapshot)
    {
        CheckersState? state = Parse(snapshot);
        return state is not null && IsReachable(state) ? Succeed(state) : Rejection.InvalidSnapshot<CheckersState>();
    }

    private static CheckersState? Parse(string? snapshot)
    {
        string[]? parts = snapshot?.Split('|');
        if (parts is not { Length: 5 } || parts[0].Length != Board.SquareCount || parts[1].Length != 1 || parts[2].Length != 1
            || !int.TryParse(parts[4], NumberStyles.None, CultureInfo.InvariantCulture, out int quiet) || quiet > Board.QuietPlyLimit)
        {
            return null;
        }

        CheckersPiece?[] squares = new CheckersPiece?[Board.SquareCount];
        for (int index = 0; index < squares.Length; index++)
        {
            switch (parts[0][index])
            {
                case '.': break;
                case 'r': squares[index] = new(CheckersSide.Red, CheckersPieceKind.Man); break;
                case 'R': squares[index] = new(CheckersSide.Red, CheckersPieceKind.King); break;
                case 'b': squares[index] = new(CheckersSide.Black, CheckersPieceKind.Man); break;
                case 'B': squares[index] = new(CheckersSide.Black, CheckersPieceKind.King); break;
                default: return null;
            }
        }

        if (parts[2][0] is not ('R' or 'B' or '-'))
        {
            return null;
        }

        CheckersSide? active = parts[2][0] switch { 'R' => CheckersSide.Red, 'B' => CheckersSide.Black, _ => null };
        CheckersSquare? chain = null;
        if (parts[3] != "-")
        {
            if (parts[3] is not { Length: 2 } || !char.IsAsciiDigit(parts[3][1]))
            {
                return null;
            }

            chain = new CheckersSquare(parts[3][0], parts[3][1] - '0');
        }

        if (parts[1][0] is not ('I' or 'D' or 'R' or 'B'))
        {
            return null;
        }

        CheckersPhase phase = parts[1][0] switch { 'I' => CheckersPhase.InPlay, 'D' => CheckersPhase.Drawn, _ => CheckersPhase.Won };
        CheckersSide? winner = parts[1][0] switch { 'R' => CheckersSide.Red, 'B' => CheckersSide.Black, _ => null };
        return new CheckersState(phase, squares, active, winner, chain, quiet);
    }

    private static bool IsReachable(CheckersState state)
    {
        CheckersPiece?[] squares = [.. state.Squares];
        int Count(CheckersSide side) => squares.Count(piece => piece?.Side == side);
        bool crownedManMisplaced = squares.Select((piece, index) => (piece, index))
            .Any(entry => entry.piece is { Kind: CheckersPieceKind.Man } p && (entry.index / 4) == Board.CrownRow(p.Side));
        if (Count(CheckersSide.Red) > 12 || Count(CheckersSide.Black) > 12 || crownedManMisplaced)
        {
            return false;
        }

        int? chain = null;
        if (state.ChainFrom is not null)
        {
            if (!Board.TryIndexOf(state.ChainFrom, out int chainIndex))
            {
                return false;
            }

            chain = chainIndex;
        }

        switch (state.Phase)
        {
            case CheckersPhase.InPlay:
                if (state.ActiveSide is not { } active || state.Winner is not null || state.QuietPlies >= Board.QuietPlyLimit
                    || Count(Board.Other(active)) == 0 || (chain is not null && (squares[chain.Value]?.Side != active || state.QuietPlies != 0)))
                {
                    return false;
                }

                return Board.LegalSteps(squares, active, chain).Count > 0;
            case CheckersPhase.Won:
                if (state.Winner is not { } winner || state.ActiveSide is not null || chain is not null)
                {
                    return false;
                }

                CheckersSide loser = Board.Other(winner);
                return Count(winner) > 0 && (Count(loser) == 0 || Board.LegalSteps(squares, loser, null).Count == 0);
            default:
                return state.ActiveSide is null && state.Winner is null && chain is null && state.QuietPlies == Board.QuietPlyLimit && Count(CheckersSide.Red) > 0 && Count(CheckersSide.Black) > 0;
        }
    }

    private static ComponentResponse<CheckersState> RejectIllegal(CheckersState state, List<Step> legal, int? chain, int from, int? to, CheckersMove move)
    {
        bool captureRequired = legal.Any(step => step.IsCapture);
        if (captureRequired)
        {
            if (chain is not null && chain != from)
            {
                return Rejection.MandatoryCapture<CheckersState>($"Capture chain in progress: {Board.SquareAt(chain.Value)} must keep capturing.");
            }

            bool plainStep = to is int target && Board.StepsFrom(state.Squares, from, capturesOnly: false).Any(step => !step.IsCapture && step.To == target);
            if (plainStep)
            {
                return Rejection.MandatoryCapture<CheckersState>(chain is null
                    ? "A capture is available, so a capture must be made."
                    : $"Capture chain in progress: {Board.SquareAt(chain.Value)} must keep capturing.");
            }
        }

        return Rejection.IllegalMove<CheckersState>(move.From, move.To);
    }

    private static CheckersState Play(CheckersState state, CheckersSide side, Step step)
    {
        CheckersPiece?[] squares = [.. state.Squares];
        CheckersPiece piece = squares[step.From]!;
        bool wasMan = piece.Kind == CheckersPieceKind.Man;
        bool crowned = wasMan && (step.To / 4) == Board.CrownRow(side);
        squares[step.From] = null;
        squares[step.To] = crowned ? piece with { Kind = CheckersPieceKind.King } : piece;
        if (step.IsCapture)
        {
            squares[step.Over] = null;
        }

        if (step.IsCapture && !crowned && Board.StepsFrom(squares, step.To, capturesOnly: true).Any())
        {
            return new CheckersState(CheckersPhase.InPlay, squares, side, null, Board.SquareAt(step.To), 0);
        }

        int quiet = step.IsCapture || wasMan ? 0 : state.QuietPlies + 1;
        CheckersSide next = Board.Other(side);
        bool opponentStuck = !squares.Any(p => p?.Side == next) || Board.LegalSteps(squares, next, null).Count == 0;
        if (opponentStuck)
        {
            return new CheckersState(CheckersPhase.Won, squares, null, side, null, quiet);
        }

        return quiet >= Board.QuietPlyLimit
            ? new CheckersState(CheckersPhase.Drawn, squares, null, null, null, quiet)
            : new CheckersState(CheckersPhase.InPlay, squares, next, null, null, quiet);
    }

    private static int? ChainIndex(CheckersState state) =>
        state.ChainFrom is not null && Board.TryIndexOf(state.ChainFrom, out int index) ? index : null;

    private static CheckersOutcome? OutcomeOf(CheckersState state)
    {
        if (state.Phase == CheckersPhase.Drawn)
        {
            return new CheckersOutcome(CheckersOutcomeKind.Draw, null, "40 moves by each side passed with no capture and no man move.");
        }

        if (state.Phase != CheckersPhase.Won)
        {
            return null;
        }

        CheckersSide loser = Board.Other(state.Winner!.Value);
        string reason = state.Squares.Any(piece => piece?.Side == loser) ? $"{loser} has no legal move." : $"{loser} has no pieces left.";
        return new CheckersOutcome(CheckersOutcomeKind.Win, state.Winner, reason);
    }

    private static string StatusOf(CheckersState state, CheckersOutcome? outcome) => state.Phase switch
    {
        CheckersPhase.InPlay when state.ChainFrom is not null => $"{state.ActiveSide} must keep capturing with {state.ChainFrom}.",
        CheckersPhase.InPlay => $"{state.ActiveSide} to move.",
        CheckersPhase.Won => $"{outcome!.Winner} wins: {outcome.Reason}",
        CheckersPhase.Drawn => $"Draw: {outcome!.Reason}",
        _ => "No game in progress.",
    };

    private static string Describe(CheckersPiece? piece) =>
        piece is null ? "empty" : $"{piece.Side} {(piece.Kind == CheckersPieceKind.King ? "king" : "man")}";

    private static char SideChar(CheckersSide side) => side == CheckersSide.Red ? 'R' : 'B';

    private static char PieceChar(CheckersPiece? piece) => piece switch
    {
        null => '.',
        { Side: CheckersSide.Red, Kind: CheckersPieceKind.Man } => 'r',
        { Side: CheckersSide.Red } => 'R',
        { Kind: CheckersPieceKind.Man } => 'b',
        _ => 'B',
    };

    private static ComponentResponse<T> Succeed<T>(T value) => new(true, value);
}
