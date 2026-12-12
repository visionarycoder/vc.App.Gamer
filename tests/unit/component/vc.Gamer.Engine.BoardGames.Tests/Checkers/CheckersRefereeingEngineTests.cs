using vc.Gamer.Engine.BoardGames.Contract.Checkers;
using vc.Gamer.Engine.BoardGames.Service.Checkers;
using vc.Ifx.Component;

namespace vc.Gamer.Engine.BoardGames.Tests.Checkers;

public sealed class CheckersRefereeingEngineTests
{
    private readonly CheckersRefereeingEngine engine = new();

    [Fact]
    public void AC01_StartGivesTwelveMenEachOnTheDarkSquaresWithRedToMoveAndNoResult()
    {
        AssertRejected(engine.Apply(CheckersState.NoGame, Step(CheckersSide.Red, "A3", "B4")), CheckersReasonCodes.NoActiveGame);

        CheckersView view = ViewOf(Start());

        Assert.Equal(32, view.Squares.Count);
        Assert.All(view.Squares, square => Assert.Equal(0, (square.Square.Column - 'A' + square.Square.Row - 1) % 2));
        Assert.Equal(12, view.Squares.Count(s => s.Piece is { Side: CheckersSide.Red, Kind: CheckersPieceKind.Man } && s.Square.Row <= 3));
        Assert.Equal(12, view.Squares.Count(s => s.Piece is { Side: CheckersSide.Black, Kind: CheckersPieceKind.Man } && s.Square.Row >= 6));
        Assert.Equal(8, view.Squares.Count(s => s.Piece is null));
        Assert.Equal(CheckersSide.Red, view.ActiveSide);
        Assert.Null(view.Outcome);
        Assert.Equal("Red to move.", view.Status);
        Assert.Equal(7, view.LegalMoves.Count);
        Assert.Equal("A1, Red man", view.Squares.Single(s => s.Square.ToString() == "A1").Name);
        Assert.Equal("A5, empty", view.Squares.Single(s => s.Square.ToString() == "A5").Name);
    }

    [Fact]
    public void AC01_StartIsRejectedWhileAGameIsInProgress()
    {
        AssertRejected(engine.Start(Start()), CheckersReasonCodes.GameInProgress);
    }

    [Fact]
    public void AC02_ForwardStepPassesTheTurnAndBackwardStepIsRejectedWithoutChange()
    {
        CheckersState state = Place("D4:r D8:b", CheckersSide.Red);

        CheckersState moved = Ok(engine.Apply(state, Step(CheckersSide.Red, "D4", "E5")));
        Assert.Equal(CheckersSide.Black, moved.ActiveSide);
        Assert.Equal(CheckersPieceKind.Man, moved.Squares[Index("E5")]!.Kind);
        Assert.Null(moved.Squares[Index("D4")]);

        CheckersState again = Place("D4:r D8:b", CheckersSide.Red);
        ComponentResponse<CheckersState> backward = engine.Apply(again, Step(CheckersSide.Red, "D4", "C3"));
        AssertRejected(backward, CheckersReasonCodes.IllegalMove);
        Assert.Equal(Place("D4:r D8:b", CheckersSide.Red).Squares, again.Squares);
        Assert.Equal(CheckersSide.Red, again.ActiveSide);
    }

    [Fact]
    public void AC02_ADarkSquareDestinationBeyondOneStepOrOnALightSquareIsIllegal()
    {
        CheckersState state = Place("D4:r D8:b", CheckersSide.Red);

        AssertRejected(engine.Apply(state, Step(CheckersSide.Red, "D4", "D5")), CheckersReasonCodes.IllegalMove);
        AssertRejected(engine.Apply(state, Step(CheckersSide.Red, "D4", "F6")), CheckersReasonCodes.IllegalMove);
        AssertRejected(engine.Apply(state, Step(CheckersSide.Red, "D4", "D4")), CheckersReasonCodes.IllegalMove);
    }

    [Fact]
    public void CHK_BR_007_RejectionsExplainWrongSideNotYourPieceAndOutsideBoard()
    {
        CheckersState state = Place("D4:r D8:b", CheckersSide.Red);

        AssertRejected(engine.Apply(state, Step(CheckersSide.Black, "D8", "C7")), CheckersReasonCodes.WrongTurn);
        AssertRejected(engine.Apply(state, Step(CheckersSide.Red, "D8", "C7")), CheckersReasonCodes.NotYourPiece);
        AssertRejected(engine.Apply(state, Step(CheckersSide.Red, "E4", "F5")), CheckersReasonCodes.NotYourPiece);
        AssertRejected(engine.Apply(state, Step(CheckersSide.Red, "D4", "I5")), CheckersReasonCodes.OutsideBoard);
        AssertRejected(engine.Apply(state, Step(CheckersSide.Red, "D4", "E9")), CheckersReasonCodes.OutsideBoard);
        AssertRejected(engine.Apply(state, Step(CheckersSide.Red, "A0", "B1")), CheckersReasonCodes.OutsideBoard);
    }

    [Fact]
    public void AC03_ACaptureAvailableMakesPlainStepsIllegalAndTheCaptureRemovesTheJumpedMan()
    {
        CheckersState state = Place("C3:r G1:r D4:b H8:b", CheckersSide.Red);

        AssertRejected(engine.Apply(state, Step(CheckersSide.Red, "C3", "B4")), CheckersReasonCodes.MandatoryCapture);
        AssertRejected(engine.Apply(state, Step(CheckersSide.Red, "G1", "F2")), CheckersReasonCodes.MandatoryCapture);

        CheckersView view = ViewOf(state);
        CheckersMoveOption only = Assert.Single(view.LegalMoves);
        Assert.True(only.IsCapture);

        CheckersState captured = Ok(engine.Apply(state, Step(CheckersSide.Red, "C3", "E5")));
        Assert.Null(captured.Squares[Index("D4")]);
        Assert.Equal(CheckersSide.Red, captured.Squares[Index("E5")]!.Side);
        Assert.Equal(CheckersSide.Black, captured.ActiveSide);
    }

    [Fact]
    public void AC03_ManMayNotCaptureBackward()
    {
        CheckersState state = Place("D4:r C3:b H8:b", CheckersSide.Red);

        CheckersState moved = Ok(engine.Apply(state, Step(CheckersSide.Red, "D4", "E5")));

        Assert.Equal(CheckersSide.Black, moved.ActiveSide);
        Assert.NotNull(moved.Squares[Index("C3")]);
    }

    [Fact]
    public void AC04_AChainCompletesInOneTurnAndThePassesOnce()
    {
        CheckersState state = Place("C3:r A1:r D4:b F6:b A7:b", CheckersSide.Red);

        CheckersState mid = Ok(engine.Apply(state, Step(CheckersSide.Red, "C3", "E5")));
        Assert.Equal(CheckersSide.Red, mid.ActiveSide);
        Assert.Equal("E5", mid.ChainFrom!.ToString());
        Assert.Equal("Red must keep capturing with E5.", ViewOf(mid).Status);
        AssertRejected(engine.Apply(mid, Step(CheckersSide.Red, "A1", "B2")), CheckersReasonCodes.MandatoryCapture);
        AssertRejected(engine.Apply(mid, Step(CheckersSide.Red, "E5", "D6")), CheckersReasonCodes.MandatoryCapture);

        CheckersState done = Ok(engine.Apply(mid, Step(CheckersSide.Red, "E5", "G7")));
        Assert.Equal(CheckersSide.Black, done.ActiveSide);
        Assert.Null(done.ChainFrom);
        Assert.Null(done.Squares[Index("D4")]);
        Assert.Null(done.Squares[Index("F6")]);
        Assert.Equal(CheckersPieceKind.Man, done.Squares[Index("G7")]!.Kind);
    }

    [Fact]
    public void AC05_AManReachingTheFarRowBecomesAKingThatMovesBackward()
    {
        CheckersState state = Place("C7:r A5:b", CheckersSide.Red);

        CheckersState crowned = Ok(engine.Apply(state, Step(CheckersSide.Red, "C7", "D8")));
        Assert.Equal(CheckersPieceKind.King, crowned.Squares[Index("D8")]!.Kind);
        Assert.Equal("D8, Red king", ViewOf(crowned).Squares.Single(s => s.Square.ToString() == "D8").Name);

        CheckersState afterBlack = Ok(engine.Apply(crowned, Step(CheckersSide.Black, "A5", "B4")));
        CheckersState back = Ok(engine.Apply(afterBlack, Step(CheckersSide.Red, "D8", "C7")));
        Assert.Equal(CheckersPieceKind.King, back.Squares[Index("C7")]!.Kind);
    }

    [Fact]
    public void AC05_ABlackManIsCrownedOnRow1AndAKingCapturesBackward()
    {
        CheckersState crowned = Ok(engine.Apply(Place("D2:b H4:r", CheckersSide.Black), Step(CheckersSide.Black, "D2", "C1")));
        Assert.Equal(CheckersPieceKind.King, crowned.Squares[Index("C1")]!.Kind);

        CheckersState kingCapture = Place("E5:R F6:b H8:b", CheckersSide.Red);
        CheckersState taken = Ok(engine.Apply(kingCapture, Step(CheckersSide.Red, "E5", "G7")));
        Assert.Null(taken.Squares[Index("F6")]);

        CheckersState backward = Place("E5:R D4:b H8:b", CheckersSide.Red);
        Assert.Null(Ok(engine.Apply(backward, Step(CheckersSide.Red, "E5", "C3"))).Squares[Index("D4")]);
    }

    [Fact]
    public void AC05_ACrowningCaptureEndsTheTurnEvenWhenAKingCouldContinue()
    {
        CheckersState state = Place("D6:r E7:b G7:b A1:b", CheckersSide.Red);

        CheckersState crowned = Ok(engine.Apply(state, Step(CheckersSide.Red, "D6", "F8")));

        Assert.Equal(CheckersPieceKind.King, crowned.Squares[Index("F8")]!.Kind);
        Assert.Equal(CheckersSide.Black, crowned.ActiveSide);
        Assert.Null(crowned.ChainFrom);
        Assert.NotNull(crowned.Squares[Index("G7")]);
    }

    [Fact]
    public void AC06_CapturingTheLastManWinsAndFurtherMovesAreRejected()
    {
        CheckersState won = Ok(engine.Apply(Place("C3:r D4:b", CheckersSide.Red), Step(CheckersSide.Red, "C3", "E5")));

        CheckersView view = ViewOf(won);
        Assert.Equal(CheckersOutcomeKind.Win, view.Outcome!.Kind);
        Assert.Equal(CheckersSide.Red, view.Outcome.Winner);
        Assert.Equal("Red wins: Black has no pieces left.", view.Status);
        Assert.Empty(view.LegalMoves);
        AssertRejected(engine.Apply(won, Step(CheckersSide.Black, "H8", "G7")), CheckersReasonCodes.NoActiveGame);
        AssertRejected(engine.Apply(won, Step(CheckersSide.Red, "E5", "F6")), CheckersReasonCodes.NoActiveGame);
    }

    [Fact]
    public void AC06_BlockingTheOnlyRemainingPieceWinsAndFurtherMovesAreRejected()
    {
        CheckersState won = Ok(engine.Apply(Place("B2:r C1:r E3:r A3:b", CheckersSide.Red), Step(CheckersSide.Red, "E3", "F4")));

        CheckersView view = ViewOf(won);
        Assert.Equal(CheckersSide.Red, view.Outcome!.Winner);
        Assert.Equal("Red wins: Black has no legal move.", view.Status);
        AssertRejected(engine.Apply(won, Step(CheckersSide.Black, "A3", "B2")), CheckersReasonCodes.NoActiveGame);
    }

    [Fact]
    public void AC07_EightyKingOnlyMovesDrawAndSeventyNineDoNot()
    {
        CheckersState state = Place("A1:R H8:B", CheckersSide.Red);
        string[][] cycle = [["A1", "B2", "H8", "G7"], ["B2", "A1", "G7", "H8"]];

        for (int ply = 1; ply <= 80; ply++)
        {
            string[] path = cycle[((ply - 1) / 2) % 2];
            bool redPly = ply % 2 == 1;
            state = redPly
                ? Ok(engine.Apply(state, Step(CheckersSide.Red, path[0], path[1])))
                : Ok(engine.Apply(state, Step(CheckersSide.Black, path[2], path[3])));
            Assert.Equal(ply, state.QuietPlies);
            Assert.Equal(ply == 80 ? CheckersPhase.Drawn : CheckersPhase.InPlay, state.Phase);
        }

        CheckersView view = ViewOf(state);
        Assert.Equal(CheckersOutcomeKind.Draw, view.Outcome!.Kind);
        Assert.Null(view.Outcome.Winner);
        Assert.StartsWith("Draw:", view.Status, StringComparison.Ordinal);
        Assert.NotNull(state.Squares[Index("A1")]);
        Assert.NotNull(state.Squares[Index("H8")]);
        AssertRejected(engine.Apply(state, Step(CheckersSide.Red, "A1", "B2")), CheckersReasonCodes.NoActiveGame);
    }

    [Fact]
    public void AC07_AManMoveOrACaptureResetsTheCounter()
    {
        CheckersState manMove = Ok(engine.Apply(Place("A1:R H4:r H8:B", CheckersSide.Red, quiet: 78), Step(CheckersSide.Red, "H4", "G5")));
        Assert.Equal(0, manMove.QuietPlies);

        CheckersState capture = Ok(engine.Apply(Place("C3:R D4:b H8:B", CheckersSide.Red, quiet: 78), Step(CheckersSide.Red, "C3", "E5")));
        Assert.Equal(0, capture.QuietPlies);

        CheckersState kingMove = Ok(engine.Apply(Place("A1:R H8:B", CheckersSide.Red, quiet: 78), Step(CheckersSide.Red, "A1", "B2")));
        Assert.Equal(79, kingMove.QuietPlies);
        Assert.Equal(CheckersPhase.InPlay, kingMove.Phase);
    }

    [Fact]
    public void SnapshotRestoreRoundTripsEveryPhaseIncludingAnOpenChain()
    {
        CheckersState chain = Ok(engine.Apply(Place("C3:r A1:r D4:b F6:b A7:b", CheckersSide.Red), Step(CheckersSide.Red, "C3", "E5")));
        CheckersState won = Ok(engine.Apply(Place("C3:r D4:b", CheckersSide.Red), Step(CheckersSide.Red, "C3", "E5")));
        CheckersState drawn = Ok(engine.Apply(Place("A1:R H8:B", CheckersSide.Black, quiet: 79), Step(CheckersSide.Black, "H8", "G7")));

        foreach (CheckersState state in new[] { Start(), chain, won, drawn, Place("A1:R C3:r H8:B", CheckersSide.Black, quiet: 12) })
        {
            CheckersState restored = Ok(engine.Restore(Ok(engine.Snapshot(state))));
            Assert.Equal(state.Phase, restored.Phase);
            Assert.Equal(state.Squares, restored.Squares);
            Assert.Equal(state.ActiveSide, restored.ActiveSide);
            Assert.Equal(state.Winner, restored.Winner);
            Assert.Equal(state.ChainFrom, restored.ChainFrom);
            Assert.Equal(state.QuietPlies, restored.QuietPlies);
        }

        AssertRejected(engine.Snapshot(CheckersState.NoGame), CheckersReasonCodes.NoActiveGame);
    }

    public static TheoryData<string> BadSnapshots => new()
    {
        "",
        "nonsense",
        Pieces(new string('r', 12) + new string('.', 24) + new string('b', 11)) + "|I|R|-|0",
        Pieces(new string('r', 13) + new string('.', 6) + new string('b', 13)) + "|I|R|-|0",
        Pieces("x" + new string('.', 30) + "B") + "|I|R|-|0",
        Pieces(new string('.', 30) + "br") + "|I|R|-|0",
        Pieces("br" + new string('.', 30)) + "|I|R|-|0",
        Pieces("r" + new string('.', 30) + "B") + "|I|R|-|81",
        Pieces("r" + new string('.', 30) + "B") + "|I|R|-|-1",
        Pieces("r" + new string('.', 30) + "B") + "|X|R|-|0",
        Pieces("r" + new string('.', 30) + "B") + "|I|Z|-|0",
        Pieces("r" + new string('.', 30) + "B") + "|I|R|ZZ|0",
        Pieces("r" + new string('.', 30) + "B") + "|I|R|A1|0",
        Pieces("r" + new string('.', 30) + "B") + "|D|-|-|5",
        Pieces("r" + new string('.', 30) + "B") + "|R|-|-|0",
        Pieces("r" + new string('.', 30) + "B") + "|I|-|-|0",
        Pieces("r" + new string('.', 30) + "B") + "|I|R|-|0|extra",
    };

    private static string Pieces(string squares) => squares;

    [Theory]
    [MemberData(nameof(BadSnapshots))]
    public void RestoreRejectsPositionsThatCannotOccurInPlay(string snapshot)
    {
        AssertRejected(engine.Restore(snapshot), CheckersReasonCodes.InvalidSnapshot);
    }

    [Fact]
    public void RestoreAcceptsTheMinimalValidPosition()
    {
        Assert.Equal(CheckersPhase.InPlay, Ok(engine.Restore("r" + new string('.', 30) + "B|I|R|-|0")).Phase);
    }

    private CheckersState Start() => Ok(engine.Start(CheckersState.NoGame));

    private CheckersView ViewOf(CheckersState state) => Ok(engine.ViewOf(state));

    private static CheckersMove Step(CheckersSide side, string from, string to) => new(side, Square(from), Square(to));

    private static CheckersSquare Square(string name) => new(name[0], name[1] - '0');

    private static int Index(string name) => ((name[1] - '1') * 4) + ((name[0] - 'A') / 2);

    /// <summary>Builds a position from entries such as "C3:r" (Red man), "A1:R" (Red king), "D4:b" (Black man), "H8:B" (Black king).</summary>
    private static CheckersState Place(string pieces, CheckersSide active, int quiet = 0)
    {
        CheckersPiece?[] squares = new CheckersPiece?[32];
        foreach (string entry in pieces.Split(' '))
        {
            char code = entry[3];
            squares[Index(entry[..2])] = new CheckersPiece(
                code is 'r' or 'R' ? CheckersSide.Red : CheckersSide.Black,
                char.IsAsciiLetterUpper(code) ? CheckersPieceKind.King : CheckersPieceKind.Man);
        }

        return new CheckersState(CheckersPhase.InPlay, squares, active, null, null, quiet);
    }

    private static T Ok<T>(ComponentResponse<T> response)
    {
        Assert.True(response.Success, string.Join("; ", response.ErrorsCollection.Select(e => e.Description)));
        return response.Value!;
    }

    private static void AssertRejected<T>(ComponentResponse<T> response, string code)
    {
        Assert.False(response.Success);
        Assert.Equal(code, Assert.Single(response.ErrorsCollection).Code.Value);
    }
}
