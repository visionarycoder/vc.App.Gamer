using vc.Gamer.Engine.BoardGames.Contract.TicTacToe;
using vc.Gamer.Engine.BoardGames.Service.TicTacToe;
using vc.Ifx.Component;

namespace vc.Gamer.Engine.BoardGames.Tests.TicTacToe;

public sealed class TicTacToeRefereeingEngineTests
{
    private readonly TicTacToeRefereeingEngine engine = new();

    public static TheoryData<string, string> WinningLines => new()
    {
        { "A1 B1 C1", "A2 B2" },
        { "A2 B2 C2", "A1 B1" },
        { "A3 B3 C3", "A1 B1" },
        { "A1 A2 A3", "B1 B2" },
        { "B1 B2 B3", "A1 A2" },
        { "C1 C2 C3", "A1 A2" },
        { "A1 B2 C3", "B1 A2" },
        { "C1 B2 A3", "B1 A2" },
    };

    [Fact]
    public void AC01_PlacementBeforeStartIsRejectedAndStartGivesEmptyBoardWithXActive()
    {
        ComponentResponse<TicTacToeState> early = engine.Apply(TicTacToeState.NoGame, Move(TicTacToeMark.X, "A1"));
        AssertRejected(early, TicTacToeReasonCodes.NoActiveGame);

        TicTacToeView view = ViewOf(Start());
        Assert.All(view.Cells, cell => Assert.Null(cell.Mark));
        Assert.Equal(TicTacToeMark.X, view.ActiveMark);
        Assert.Null(view.Outcome);
    }

    [Fact]
    public void AC02_MarksAlternateAndOnlyChosenCellsChange()
    {
        TicTacToeState state = Start();
        state = Place(state, "A1");
        Assert.Equal(TicTacToeMark.O, ViewOf(state).ActiveMark);
        state = Place(state, "B2");

        TicTacToeView view = ViewOf(state);
        Assert.Equal("X.. .O. ...", Board(state));
        Assert.Equal(TicTacToeMark.X, view.ActiveMark);
    }

    [Fact]
    public void AC03_OccupiedCellIsRejectedAndTheSamePlayerRetries()
    {
        TicTacToeState state = Place(Start(), "A1");

        ComponentResponse<TicTacToeState> repeated = engine.Apply(state, Move(TicTacToeMark.O, "A1"));
        AssertRejected(repeated, TicTacToeReasonCodes.CellOccupied);
        Assert.Equal(TicTacToeMark.O, ViewOf(state).ActiveMark);

        state = Place(state, "B2");
        Assert.Equal("X.. .O. ...", Board(state));
    }

    [Theory]
    [InlineData('D', 1)]
    [InlineData('A', 0)]
    public void AC04_PositionsOutsideTheBoardAreRejectedAndXCanStillPlay(char column, int row)
    {
        TicTacToeState state = Start();

        ComponentResponse<TicTacToeState> outside = engine.Apply(state, new TicTacToeMove(TicTacToeMark.X, new TicTacToeCell(column, row)));

        AssertRejected(outside, TicTacToeReasonCodes.OutsideBoard);
        Assert.Equal("... ... ...", Board(state));
        Assert.Equal(TicTacToeMark.X, ViewOf(state).ActiveMark);
    }

    [Fact]
    public void AC05_AttributedMoveByTheWrongMarkIsRejected()
    {
        TicTacToeState state = Place(Start(), "A1");

        ComponentResponse<TicTacToeState> wrong = engine.Apply(state, Move(TicTacToeMark.X, "B1"));

        AssertRejected(wrong, TicTacToeReasonCodes.WrongTurn);
        Assert.Equal("X.. ... ...", Board(state));
        Assert.Equal(TicTacToeMark.O, ViewOf(state).ActiveMark);
    }

    [Fact]
    public void AC05_RejectionsAreCheckedInOrderWrongMarkThenCoordinateThenOccupancy()
    {
        TicTacToeState state = Place(Start(), "A1");

        AssertRejected(engine.Apply(state, Move(TicTacToeMark.X, "A1")), TicTacToeReasonCodes.WrongTurn);
        AssertRejected(engine.Apply(state, new TicTacToeMove(TicTacToeMark.O, new TicTacToeCell('D', 9))), TicTacToeReasonCodes.OutsideBoard);
    }

    [Fact]
    public void AC06_TwoMarksInAColumnDoNotWin()
    {
        TicTacToeState state = Play("A1 B1 A2 B2");

        TicTacToeView view = ViewOf(state);
        Assert.Null(view.Outcome);
        Assert.Equal(TicTacToeMark.X, view.ActiveMark);
    }

    [Theory]
    [MemberData(nameof(WinningLines))]
    public void AC07_EachLineWinsForXOnMoveFive(string xCells, string oCells)
    {
        string[] x = xCells.Split(' ');
        string[] o = oCells.Split(' ');
        TicTacToeState state = Start();

        for (int turn = 0; turn < 2; turn++)
        {
            state = Place(Place(state, x[turn]), o[turn]);
        }

        Assert.Null(ViewOf(state).Outcome);
        state = Place(state, x[2]);

        TicTacToeOutcome outcome = Assert.IsType<TicTacToeOutcome>(ViewOf(state).Outcome);
        Assert.Equal(TicTacToeOutcomeKind.Win, outcome.Kind);
        Assert.Equal(TicTacToeMark.X, outcome.Winner);
        Assert.Equal([x.OrderBy(c => c, StringComparer.Ordinal).ToArray()], outcome.WinningLines.Select(line => line.Select(c => c.ToString()).OrderBy(c => c, StringComparer.Ordinal).ToArray()));
    }

    [Fact]
    public void AC07_OWinsOnMoveSixAlongTheMiddleRow()
    {
        TicTacToeState state = Play("A1 A2 B1 B2 C3 C2");

        TicTacToeOutcome outcome = Assert.IsType<TicTacToeOutcome>(ViewOf(state).Outcome);
        Assert.Equal(TicTacToeMark.O, outcome.Winner);
        Assert.Equal(["A2", "B2", "C2"], Assert.Single(outcome.WinningLines).Select(c => c.ToString()));
    }

    [Fact]
    public void AC08_WinOnTheLastCellIsAWinNotADraw()
    {
        TicTacToeState state = Play("A1 B1 C1 A2 B2 C2 B3 A3 C3");

        TicTacToeOutcome outcome = Assert.IsType<TicTacToeOutcome>(ViewOf(state).Outcome);
        Assert.Equal(TicTacToeOutcomeKind.Win, outcome.Kind);
        Assert.Equal(TicTacToeMark.X, outcome.Winner);
        Assert.Equal(["A1", "B2", "C3"], Assert.Single(outcome.WinningLines).Select(c => c.ToString()));
    }

    [Fact]
    public void AC09_BothDiagonalsOnOneMoveAreOneWinWithTwoLines()
    {
        TicTacToeState state = Play("A1 B1 C1 A2 A3 C2 C3 B3 B2");

        TicTacToeOutcome outcome = Assert.IsType<TicTacToeOutcome>(ViewOf(state).Outcome);
        Assert.Equal(TicTacToeMark.X, outcome.Winner);
        Assert.Equal(2, outcome.WinningLines.Count);
        Assert.Contains("A1, B2, C3", ViewOf(state).Status);
        Assert.Contains("C1, B2, A3", ViewOf(state).Status);
    }

    [Fact]
    public void AC10_FullBoardWithoutALineIsADraw()
    {
        TicTacToeState state = Play("A1 B1 C1 B2 A2 C2 B3 A3");
        Assert.Equal(TicTacToeMark.X, ViewOf(state).ActiveMark);
        Assert.Null(ViewOf(state).Outcome);

        state = Place(state, "C3");

        TicTacToeView view = ViewOf(state);
        Assert.Equal(TicTacToeOutcomeKind.Draw, view.Outcome!.Kind);
        Assert.Null(view.Outcome.Winner);
        Assert.Empty(view.Outcome.WinningLines);
        Assert.Null(view.ActiveMark);
        Assert.Equal("Draw: the board is full and no line is complete.", view.Status);
    }

    [Fact]
    public void AC11_MovesAfterAWinAreRejectedAndTheResultStands()
    {
        TicTacToeState won = Play("A1 A2 B1 B2 C1");

        AssertRejected(engine.Apply(won, Move(TicTacToeMark.O, "C3")), TicTacToeReasonCodes.NoActiveGame);

        Assert.Equal("XXX OO. ...", Board(won));
        Assert.Equal(TicTacToeMark.X, ViewOf(won).Outcome!.Winner);
    }

    [Fact]
    public void AC11_MovesAfterADrawAreRejectedAndTheResultStands()
    {
        TicTacToeState drawn = Play("A1 B1 C1 B2 A2 C2 B3 A3 C3");

        AssertRejected(engine.Apply(drawn, Move(TicTacToeMark.X, "A1")), TicTacToeReasonCodes.NoActiveGame);

        Assert.Equal(TicTacToeOutcomeKind.Draw, ViewOf(drawn).Outcome!.Kind);
    }

    [Fact]
    public void AC12_StartIsRejectedWhileAGameIsInProgress()
    {
        TicTacToeState state = Place(Start(), "A1");

        AssertRejected(engine.Start(state), TicTacToeReasonCodes.GameInProgress);

        Assert.Equal("X.. ... ...", Board(state));
        Assert.Equal(TicTacToeMark.O, ViewOf(state).ActiveMark);
    }

    [Theory]
    [InlineData("A1 A2 B1 B2 C1")]
    [InlineData("A1 A2 B1 B2 C3 C2")]
    [InlineData("A1 B1 C1 B2 A2 C2 B3 A3 C3")]
    public void AC12_StartAgainAfterAnyResultGivesAFreshBoard(string moves)
    {
        TicTacToeState finished = Play(moves);
        Assert.NotNull(ViewOf(finished).Outcome);

        TicTacToeView fresh = ViewOf(Succeeded(engine.Start(finished)));

        Assert.All(fresh.Cells, cell => Assert.Null(cell.Mark));
        Assert.Equal(TicTacToeMark.X, fresh.ActiveMark);
        Assert.Null(fresh.Outcome);
    }

    [Fact]
    public void ViewNamesEveryCellWithPositionAndContent()
    {
        TicTacToeView view = ViewOf(Place(Start(), "B2"));

        Assert.Equal(9, view.Cells.Count);
        Assert.Equal("A1, empty", view.Cells[0].Name);
        Assert.Equal("B2, X", view.Cells[4].Name);
        Assert.Equal("O to move.", view.Status);
    }

    [Fact]
    public void SnapshotRestoreRoundTripsEveryPhase()
    {
        foreach (string moves in new[] { "A1 B2", "A1 A2 B1 B2 C1", "A1 B1 C1 B2 A2 C2 B3 A3 C3" })
        {
            TicTacToeState state = Play(moves);
            TicTacToeState restored = Succeeded(engine.Restore(Succeeded(engine.Snapshot(state))));

            Assert.Equal(state.Phase, restored.Phase);
            Assert.Equal(state.ActiveMark, restored.ActiveMark);
            Assert.Equal(state.Cells, restored.Cells);
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("XO")]
    [InlineData("XXXXXXXXX")]
    [InlineData("XX.......")]
    [InlineData("XXXOOO...")]
    [InlineData("XXXOO.O..")]
    [InlineData("abcdefghi")]
    public void RestoreRejectsPositionsThatCannotOccurInPlay(string snapshot)
    {
        AssertRejected(engine.Restore(snapshot), TicTacToeReasonCodes.InvalidSnapshot);
    }

    [Fact]
    public void SnapshotOfNoGameIsRejected()
    {
        AssertRejected(engine.Snapshot(TicTacToeState.NoGame), TicTacToeReasonCodes.NoActiveGame);
    }

    [Fact]
    public void EveryLegalGameEndsInExactlyTheRightResult()
    {
        var tally = new Dictionary<string, int> { ["X"] = 0, ["O"] = 0, ["Draw"] = 0 };

        Explore(Start(), TicTacToeMark.X, 0, tally);

        Assert.Equal(131184, tally["X"]);
        Assert.Equal(77904, tally["O"]);
        Assert.Equal(46080, tally["Draw"]);
    }

    private void Explore(TicTacToeState state, TicTacToeMark mover, int moves, Dictionary<string, int> tally)
    {
        for (int index = 0; index < 9; index++)
        {
            if (state.Cells[index] is not null)
            {
                continue;
            }

            ComponentResponse<TicTacToeState> response = engine.Apply(state, new TicTacToeMove(mover, new TicTacToeCell((char)('A' + (index % 3)), (index / 3) + 1)));
            TicTacToeState next = Succeeded(response);
            switch (next.Phase)
            {
                case TicTacToePhase.Won:
                    Assert.True(moves + 1 >= 5);
                    tally[mover.ToString()]++;
                    break;
                case TicTacToePhase.Drawn:
                    Assert.Equal(8, moves);
                    tally["Draw"]++;
                    break;
                default:
                    Explore(next, mover == TicTacToeMark.X ? TicTacToeMark.O : TicTacToeMark.X, moves + 1, tally);
                    break;
            }
        }
    }

    private TicTacToeState Start() => Succeeded(engine.Start(TicTacToeState.NoGame));

    private TicTacToeState Play(string cells) => cells.Split(' ').Aggregate(Start(), Place);

    private TicTacToeState Place(TicTacToeState state, string cell)
    {
        TicTacToeMark mark = ViewOf(state).ActiveMark!.Value;
        return Succeeded(engine.Apply(state, Move(mark, cell)));
    }

    private TicTacToeView ViewOf(TicTacToeState state) => Succeeded(engine.ViewOf(state));

    private string Board(TicTacToeState state)
    {
        string text = Succeeded(engine.Snapshot(state));
        return $"{text[..3]} {text[3..6]} {text[6..]}";
    }

    private static TicTacToeMove Move(TicTacToeMark mark, string cell) => new(mark, new TicTacToeCell(cell[0], cell[1] - '0'));

    private static T Succeeded<T>(ComponentResponse<T> response)
    {
        Assert.True(response.Success, string.Join("; ", response.ErrorsCollection.Select(error => error.Description)));
        return response.Value!;
    }

    private static void AssertRejected<T>(ComponentResponse<T> response, string code)
    {
        Assert.False(response.Success);
        Assert.Null(response.Value);
        Assert.Equal(code, Assert.Single(response.ErrorsCollection).Code.Value);
    }
}
