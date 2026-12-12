using vc.Gamer.Engine.BoardGames.Contract.Chess;
using vc.Gamer.Engine.BoardGames.Service.Chess;
using vc.Gamer.Engine.BoardGames.Service.Chess.Internal;
using vc.Ifx.Component;

namespace vc.Gamer.Engine.BoardGames.Tests.Chess;

public sealed class ChessRefereeingEngineTests
{
    private const string Kiwipete = "r3k2r/p1ppqpb1/bn2pnp1/3PN3/1p2P3/2N2Q1p/PPPBBPPP/R3K2R w KQkq - 0 1";
    private const string EndgamePins = "8/2p5/3p4/KP5r/1R3p1k/8/4P1P1/8 w - - 0 1";
    private const string PromotionHeavy = "r3k2r/Pppp1ppp/1b3nbN/nP6/BBP1P3/q4N2/Pp1P2PP/R2Q1RK1 w kq - 0 1";
    private const string MiddleGame = "rnbq1k1r/pp1Pbppp/2p5/8/2B5/8/PPP1NnPP/RNBQK2R w KQ - 1 8";

    private readonly ChessRefereeingEngine engine = new();

    // CHS-AC-01
    [Fact]
    public void StartGivesTheStandardPositionWithWhiteToMoveAndNoResult()
    {
        ChessState state = Ok(engine.Start(ChessState.NoGame));
        ChessView view = Ok(engine.ViewOf(state));

        Assert.Equal(ChessPhase.InPlay, state.Phase);
        Assert.Equal(Fen.StartPosition, Ok(engine.Snapshot(state)).Split('|')[0]);
        Assert.Equal(32, state.Board.Count(piece => piece is not null));
        Assert.Equal(ChessSide.White, view.ActiveSide);
        Assert.Null(view.Outcome);
        Assert.False(view.InCheck);
        Assert.Equal("White to move.", view.Status);
        Assert.Equal("A8, black rook", view.Squares[0].Name);
        Assert.Equal("E1, white king", view.Squares[60].Name);
        Assert.Equal("E4, empty", view.Squares.Single(square => square.Square.ToString() == "E4").Name);
    }

    [Fact]
    public void StartIsRejectedMidGameAndAllowedAfterAMate()
    {
        ChessState state = Started();
        Assert.Equal(ChessReasonCodes.GameInProgress, Code(engine.Start(state)));

        ChessState mated = Play(state, "f2f3", "e7e5", "g2g4", "d8h4");
        Assert.Equal(ChessPhase.InPlay, Ok(engine.Start(mated)).Phase);
    }

    // CHS-AC-02
    [Theory]
    [InlineData(1, 20L)]
    [InlineData(2, 400L)]
    [InlineData(3, 8902L)]
    [InlineData(4, 197281L)]
    public void PerftFromTheStartPositionMatchesTheKnownCounts(int depth, long expected) =>
        Assert.Equal(expected, Perft(Position.Start(), depth));

    [Fact]
    public void PerftDepthFiveFromTheStartPositionMatchesTheKnownCount() =>
        Assert.Equal(4_865_609L, Perft(Position.Start(), 5));

    [Theory]
    [InlineData(Kiwipete, 1, 48L)]
    [InlineData(Kiwipete, 2, 2039L)]
    [InlineData(Kiwipete, 3, 97862L)]
    [InlineData(EndgamePins, 1, 14L)]
    [InlineData(EndgamePins, 3, 2812L)]
    [InlineData(EndgamePins, 4, 43238L)]
    [InlineData(PromotionHeavy, 1, 6L)]
    [InlineData(PromotionHeavy, 3, 9467L)]
    [InlineData(MiddleGame, 1, 44L)]
    [InlineData(MiddleGame, 3, 62379L)]
    public void PerftOfCastlingEnPassantAndPromotionPositionsMatchesTheKnownCounts(string fen, int depth, long expected) =>
        Assert.Equal(expected, Perft(Fen.TryParse(fen)!, depth));

    [Fact]
    public void LegalMovesAndApplyThroughTheContractAgreeWithPerftToDepthThree()
    {
        Assert.Equal(8902L, PublicPerft(Started(), 3));
    }

    // CHS-AC-03
    [Fact]
    public void FoolsMateEndsInAWhiteLossAndFurtherMovesAreRejected()
    {
        ChessState mated = Play(Started(), "f2f3", "e7e5", "g2g4", "d8h4");
        ChessView view = Ok(engine.ViewOf(mated));

        Assert.Equal(ChessPhase.Checkmate, mated.Phase);
        Assert.Equal(new ChessOutcome(ChessOutcomeKind.Checkmate, ChessSide.Black), view.Outcome);
        Assert.True(view.InCheck);
        Assert.Equal("E1", view.CheckedKing!.ToString());
        Assert.Null(view.ActiveSide);
        Assert.Equal("Checkmate. Black wins.", view.Status);
        Assert.Equal(ChessReasonCodes.NoActiveGame, Code(engine.Apply(mated, Move(ChessSide.White, "a2a3"))));
        Assert.Equal(ChessReasonCodes.NoActiveGame, Code(engine.LegalMoves(mated)));
    }

    // CHS-AC-04
    [Fact]
    public void LegalCastlingMovesTheRookToo()
    {
        ChessState kingSide = Play(Restored("r3k2r/8/8/8/8/8/8/R3K2R w KQkq - 0 1"), "e1g1");
        Assert.Equal(Piece(ChessSide.White, ChessPieceKind.King), At(kingSide, "g1"));
        Assert.Equal(Piece(ChessSide.White, ChessPieceKind.Rook), At(kingSide, "f1"));
        Assert.Null(At(kingSide, "h1"));

        ChessState queenSide = Play(Restored("r3k2r/8/8/8/8/8/8/R3K2R b KQkq - 0 1"), "e8c8");
        Assert.Equal(Piece(ChessSide.Black, ChessPieceKind.King), At(queenSide, "c8"));
        Assert.Equal(Piece(ChessSide.Black, ChessPieceKind.Rook), At(queenSide, "d8"));
        Assert.Null(At(queenSide, "a8"));
    }

    [Fact]
    public void CastlingQueenSideIsAllowedWhenOnlyTheRookPathSquareIsAttacked()
    {
        ChessState state = Restored("1r2k3/8/8/8/8/8/8/R3K3 w Q - 0 1");

        Assert.Equal(ChessPhase.InPlay, Play(state, "e1c1").Phase);
    }

    [Fact]
    public void CastlingWithPiecesBetweenIsRejectedAsBlocked()
    {
        ChessState start = Started();

        Assert.Equal(ChessReasonCodes.CastleBlocked, Code(engine.Apply(start, Move(ChessSide.White, "e1g1"))));
        Assert.Equal(ChessReasonCodes.CastleBlocked, Code(engine.Apply(start, Move(ChessSide.White, "e1c1"))));
    }

    [Fact]
    public void CastlingOutOfThroughOrIntoCheckIsRejectedWithTheMatchingReason()
    {
        Assert.Equal(ChessReasonCodes.CastleFromCheck, Code(engine.Apply(Restored("1k2r3/8/8/8/8/8/8/R3K2R w KQ - 0 1"), Move(ChessSide.White, "e1g1"))));
        Assert.Equal(ChessReasonCodes.CastleThroughCheck, Code(engine.Apply(Restored("1k3r2/8/8/8/8/8/8/R3K2R w KQ - 0 1"), Move(ChessSide.White, "e1g1"))));
        Assert.Equal(ChessReasonCodes.CastleThroughCheck, Code(engine.Apply(Restored("1k4r1/8/8/8/8/8/8/R3K2R w KQ - 0 1"), Move(ChessSide.White, "e1g1"))));
        Assert.Equal(ChessReasonCodes.CastleThroughCheck, Code(engine.Apply(Restored("1k1r4/8/8/8/8/8/8/R3K2R w KQ - 0 1"), Move(ChessSide.White, "e1c1"))));
    }

    [Fact]
    public void CastlingAfterTheKingOrTheRookHasMovedIsRejectedAsNotAllowed()
    {
        ChessState kingMoved = Play(Restored("4k3/8/8/8/8/8/8/R3K2R w KQ - 0 1"), "e1e2", "e8e7", "e2e1", "e7e8");
        Assert.Equal(ChessReasonCodes.CastleNotAllowed, Code(engine.Apply(kingMoved, Move(ChessSide.White, "e1g1"))));
        Assert.Equal(ChessReasonCodes.CastleNotAllowed, Code(engine.Apply(kingMoved, Move(ChessSide.White, "e1c1"))));

        ChessState rookMoved = Play(Restored("4k3/8/8/8/8/8/8/R3K2R w KQ - 0 1"), "h1g1", "e8e7", "g1h1", "e7e8");
        Assert.Equal(ChessReasonCodes.CastleNotAllowed, Code(engine.Apply(rookMoved, Move(ChessSide.White, "e1g1"))));
        Assert.Equal(ChessPhase.InPlay, Ok(engine.Apply(rookMoved, Move(ChessSide.White, "e1c1"))).Phase);
    }

    // CHS-AC-05
    [Fact]
    public void ImmediateEnPassantCaptureIsLegalAndRemovesThePassedPawn()
    {
        ChessState state = Play(Started(), "e2e4", "a7a6", "e4e5", "d7d5");

        Assert.Equal("D6", Ok(engine.Snapshot(state)).Split(' ')[3].ToUpperInvariant());
        ChessState captured = Play(state, "e5d6");

        Assert.Equal(Piece(ChessSide.White, ChessPieceKind.Pawn), At(captured, "d6"));
        Assert.Null(At(captured, "d5"));
        Assert.Null(At(captured, "e5"));
    }

    [Fact]
    public void DelayedEnPassantCaptureIsRejected()
    {
        ChessState state = Play(Started(), "e2e4", "a7a6", "e4e5", "d7d5", "g1f3", "a6a5");

        Assert.Equal(ChessReasonCodes.IllegalMove, Code(engine.Apply(state, Move(ChessSide.White, "e5d6"))));
        Assert.Equal(Piece(ChessSide.Black, ChessPieceKind.Pawn), At(state, "d5"));
    }

    // CHS-AC-06
    [Fact]
    public void PawnReachingTheLastRankBecomesAQueen()
    {
        ChessState promoted = Play(Restored("8/P6k/8/8/8/8/8/K7 w - - 0 1"), "a7a8");

        Assert.Equal(Piece(ChessSide.White, ChessPieceKind.Queen), At(promoted, "a8"));

        ChessState capture = Play(Restored("1r5k/P7/8/8/8/8/8/K7 w - - 0 1"), "a7b8");
        Assert.Equal(Piece(ChessSide.White, ChessPieceKind.Queen), At(capture, "b8"));
    }

    [Fact]
    public void StalemateIsAnnouncedAsADraw()
    {
        ChessState drawn = Play(Restored("7k/5K2/8/6Q1/8/8/8/8 w - - 0 1"), "g5g6");
        ChessView view = Ok(engine.ViewOf(drawn));

        Assert.Equal(ChessPhase.Drawn, drawn.Phase);
        Assert.Equal(new ChessOutcome(ChessOutcomeKind.Stalemate, null), view.Outcome);
        Assert.False(view.InCheck);
        Assert.StartsWith("Draw by stalemate", view.Status, StringComparison.Ordinal);
    }

    [Fact]
    public void FiftyMovesByEachSideWithoutACaptureOrPawnMoveIsADraw()
    {
        ChessState almost = Restored("4k3/8/8/8/8/8/8/R3K3 w - - 98 80");
        ChessState oneShort = Play(almost, "a1a2");
        Assert.Equal(ChessPhase.InPlay, oneShort.Phase);

        ChessState drawn = Play(oneShort, "e8d8");

        Assert.Equal(ChessPhase.Drawn, drawn.Phase);
        Assert.Equal(ChessOutcomeKind.FiftyMoveRule, Ok(engine.ViewOf(drawn)).Outcome!.Kind);
    }

    [Fact]
    public void AClockResetByACaptureOrPawnMoveDoesNotDraw()
    {
        ChessState state = Play(Restored("4k3/8/8/8/8/8/P7/R3K3 w - - 99 80"), "a2a3");

        Assert.Equal(ChessPhase.InPlay, state.Phase);
        Assert.Equal(0, state.HalfmoveClock);
    }

    [Fact]
    public void ThirdOccurrenceOfThePositionWithTheSameSideToMoveIsADraw()
    {
        ChessState state = Started();
        string[] cycle = ["g1f3", "g8f6", "f3g1", "f6g8"];

        state = Play(state, cycle);
        Assert.Equal(ChessPhase.InPlay, state.Phase);
        state = Play(state, cycle);

        ChessView view = Ok(engine.ViewOf(state));
        Assert.Equal(ChessPhase.Drawn, state.Phase);
        Assert.Equal(ChessOutcomeKind.ThreefoldRepetition, view.Outcome!.Kind);
        Assert.Equal(ChessReasonCodes.NoActiveGame, Code(engine.Apply(state, Move(ChessSide.White, "a2a3"))));
    }

    [Fact]
    public void RepetitionIgnoresEarlierPositionsThatDifferInCastlingRights()
    {
        ChessState state = Play(Restored("r3k3/8/8/8/8/8/8/R3K3 w Qq - 0 1"), "a1b1", "a8b8", "b1a1", "b8a8", "a1b1", "a8b8", "b1a1", "b8a8");

        Assert.Equal(ChessPhase.InPlay, state.Phase);
    }

    [Theory]
    [InlineData("4k3/8/8/8/8/8/8/4K3 w - - 0 1")]
    [InlineData("4k3/8/8/8/8/8/8/3BK3 w - - 0 1")]
    [InlineData("4k3/8/8/8/8/8/8/3NK3 b - - 0 1")]
    [InlineData("3bk3/8/8/8/8/8/8/4K3 w - - 0 1")]
    public void KingAgainstKingOrKingAndOneMinorPieceIsADrawByInsufficientMaterial(string fen)
    {
        ChessState state = Restored(fen);

        Assert.Equal(ChessPhase.Drawn, state.Phase);
        Assert.Equal(ChessOutcomeKind.InsufficientMaterial, Ok(engine.ViewOf(state)).Outcome!.Kind);
    }

    [Fact]
    public void CapturingTheLastMinorPieceLeavesAnInsufficientMaterialDraw()
    {
        ChessState drawn = Play(Restored("4k3/8/8/8/2B5/8/n7/4K3 w - - 0 1"), "c4a2");

        Assert.Equal(ChessOutcomeKind.InsufficientMaterial, Ok(engine.ViewOf(drawn)).Outcome!.Kind);
    }

    [Theory]
    [InlineData("4k3/8/8/8/8/8/8/3RK3 w - - 0 1")]
    [InlineData("4k3/8/8/8/8/8/P7/4K3 w - - 0 1")]
    [InlineData("4k3/8/8/8/8/8/8/2BBK3 w - - 0 1")]
    public void OtherMaterialCanStillCheckmateSoPlayContinues(string fen) =>
        Assert.Equal(ChessPhase.InPlay, Restored(fen).Phase);

    // CHS-BR-003 and CHS-BR-008
    [Fact]
    public void RejectedMovesExplainTheReasonAndPreserveTheState()
    {
        ChessState state = Started();

        (ChessMove Move, string Code)[] cases =
        [
            (Move(ChessSide.Black, "e7e5"), ChessReasonCodes.WrongSide),
            (Move(ChessSide.White, "e4e5"), ChessReasonCodes.NotYourPiece),
            (Move(ChessSide.White, "e7e5"), ChessReasonCodes.NotYourPiece),
            (Move(ChessSide.White, "e2e5"), ChessReasonCodes.IllegalMove),
            (Move(ChessSide.White, "b1b3"), ChessReasonCodes.IllegalMove),
            (Move(ChessSide.White, "a1a3"), ChessReasonCodes.IllegalMove),
            (new ChessMove(ChessSide.White, new ChessSquare('I', 2), new ChessSquare('I', 3)), ChessReasonCodes.OutsideBoard),
            (new ChessMove(ChessSide.White, new ChessSquare('E', 2), new ChessSquare('E', 9)), ChessReasonCodes.OutsideBoard),
        ];

        foreach ((ChessMove move, string code) in cases)
        {
            ComponentResponse<ChessState> response = engine.Apply(state, move);
            Assert.Equal(code, Code(response));
            Assert.Null(response.Value);
        }

        Assert.Equal(ChessReasonCodes.NoActiveGame, Code(engine.Apply(ChessState.NoGame, Move(ChessSide.White, "e2e4"))));
    }

    [Fact]
    public void AMoveThatLeavesTheKingInCheckIsRejectedAsSuch()
    {
        ChessState pinned = Restored("4r1k1/8/8/8/8/8/4R3/4K3 w - - 0 1");

        Assert.Equal(ChessReasonCodes.LeavesKingInCheck, Code(engine.Apply(pinned, Move(ChessSide.White, "e2a2"))));
        Assert.Equal(ChessPhase.InPlay, Play(pinned, "e2e8").Phase);
    }

    [Fact]
    public void CheckIsReportedAndOnlyCheckEvadingMovesAreLegal()
    {
        ChessState state = Play(Started(), "e2e4", "f7f6", "d1h5");
        ChessView view = Ok(engine.ViewOf(state));

        Assert.True(view.InCheck);
        Assert.Equal("E8", view.CheckedKing!.ToString());
        Assert.Equal("Black to move. Black is in check.", view.Status);
        Assert.Equal(["G7G6"], [.. Ok(engine.LegalMoves(state)).Select(move => $"{move.From}{move.To}")]);
    }

    [Fact]
    public void SnapshotRoundTripsAMidGameStateIncludingHistory()
    {
        ChessState state = Play(Started(), "g1f3", "g8f6", "f3g1", "f6g8", "e2e4", "d7d5", "e4e5", "f7f5");

        ChessState restored = Restored(Ok(engine.Snapshot(state)));

        Assert.Equal(Ok(engine.Snapshot(state)), Ok(engine.Snapshot(restored)));
        Assert.Equal(state.EnPassantTarget, restored.EnPassantTarget);
        Assert.Equal(Ok(engine.LegalMoves(state)).Count, Ok(engine.LegalMoves(restored)).Count);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not a position")]
    [InlineData("8/8/8/8/8/8/8/8 w - - 0 1")]
    [InlineData("4k3/8/8/8/8/8/8/4K3 x - - 0 1")]
    [InlineData("P3k3/8/8/8/8/8/8/4K3 w - - 0 1")]
    [InlineData("4k3/8/8/8/8/8/8/4K2R w KQ - 0 1")]
    [InlineData("4k3/8/8/8/8/8/4R3/4K3 w - - 0 1")]
    [InlineData("4k3/8/8/8/8/8/8/4K3 w - e3 0 1")]
    [InlineData("4k3/8/8/8/8/8/8/4K3 w - - 0 0")]
    [InlineData("rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1|wrong")]
    public void ImpossiblePositionsAreRejectedOnRestore(string snapshot) =>
        Assert.Equal(ChessReasonCodes.InvalidSnapshot, Code(engine.Restore(snapshot)));

    [Fact]
    public void SnapshotOfNoGameIsRejected() =>
        Assert.Equal(ChessReasonCodes.NoActiveGame, Code(engine.Snapshot(ChessState.NoGame)));

    private static long Perft(Position position, int depth)
    {
        List<Move> moves = MoveGenerator.Legal(position, allPromotions: true);
        return depth == 1 ? moves.Count : moves.Sum(move => Perft(position.Make(move), depth - 1));
    }

    private long PublicPerft(ChessState state, int depth)
    {
        IReadOnlyList<ChessMove> moves = Ok(engine.LegalMoves(state));
        return depth == 1 ? moves.Count : moves.Sum(move => PublicPerft(Ok(engine.Apply(state, move)), depth - 1));
    }

    private ChessState Started() => Ok(engine.Start(ChessState.NoGame));

    private ChessState Restored(string snapshot) => Ok(engine.Restore(snapshot));

    private ChessState Play(ChessState state, params string[] moves)
    {
        foreach (string text in moves)
        {
            state = Ok(engine.Apply(state, Move(state.ActiveSide, text)));
        }

        return state;
    }

    private static ChessMove Move(ChessSide side, string text) => new(side, Square(text[..2]), Square(text[2..]));

    private static ChessSquare Square(string text) => new(char.ToUpperInvariant(text[0]), text[1] - '0');

    private static ChessPiece? At(ChessState state, string square) => state.Board[((square[1] - '1') * 8) + (square[0] - 'a')];

    private static ChessPiece Piece(ChessSide side, ChessPieceKind kind) => new(side, kind);

    private static T Ok<T>(ComponentResponse<T> response)
    {
        Assert.True(response.Success, string.Join("; ", response.ErrorsCollection.Select(error => error.Code.Value)));
        return response.Value!;
    }

    private static string Code<T>(ComponentResponse<T> response)
    {
        Assert.False(response.Success);
        return Assert.Single(response.ErrorsCollection).Code.Value;
    }
}
