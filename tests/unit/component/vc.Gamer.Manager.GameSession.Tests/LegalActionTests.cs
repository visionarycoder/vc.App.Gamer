using vc.Gamer.Manager.GameSession.Contract;
using vc.Ifx.Component;

namespace vc.Gamer.Manager.GameSession.Tests;

public sealed class LegalActionTests
{
    private readonly IGameSessionManager manager = TestManagers.Create();

    [Theory]
    [InlineData("tic-tac-toe")]
    [InlineData("checkers")]
    [InlineData("chess")]
    [InlineData("solitaire")]
    [InlineData("gin-rummy")]
    [InlineData("five-card-stud")]
    public async Task EveryListedActionIsAcceptedAndNothingChanges(string gameKey)
    {
        string id = (await manager.StartSessionAsync(gameKey, default)).Value!.SessionId;

        ComponentResponse<IReadOnlyList<GameAction>> legal = await manager.GetLegalActionsAsync(id, default);

        Assert.True(legal.Success);
        Assert.NotEmpty(legal.Value!);
        foreach (GameAction action in legal.Value!)
        {
            Assert.True((await manager.ValidateActionAsync(id, action, default)).Success, action.ToString());
        }

        Assert.Equal(legal.Value, (await manager.GetLegalActionsAsync(id, default)).Value);
    }

    [Fact]
    public async Task TicTacToeOffersOnlyEmptyCellsForTheMarkToMove()
    {
        string id = (await manager.StartSessionAsync("tic-tac-toe", default)).Value!.SessionId;
        await manager.PerformAsync(id, new TicTacToePlaceMarkAction(TicTacToeSessionMark.X, new TicTacToeSessionPosition('B', 2)), default);

        IReadOnlyList<GameAction> legal = (await manager.GetLegalActionsAsync(id, default)).Value!;

        Assert.Equal(8, legal.Count);
        Assert.All(legal, action => Assert.Equal(TicTacToeSessionMark.O, ((TicTacToePlaceMarkAction)action).Mark));
        Assert.DoesNotContain(legal, action => ((TicTacToePlaceMarkAction)action).Position == new TicTacToeSessionPosition('B', 2));

        ComponentResponse occupied = await manager.ValidateActionAsync(id, new TicTacToePlaceMarkAction(TicTacToeSessionMark.O, new TicTacToeSessionPosition('B', 2)), default);
        ComponentResponse wrongTurn = await manager.ValidateActionAsync(id, new TicTacToePlaceMarkAction(TicTacToeSessionMark.X, new TicTacToeSessionPosition('A', 1)), default);
        Assert.False(occupied.Success);
        Assert.False(wrongTurn.Success);
        Assert.NotEqual(occupied.ErrorsCollection.Single().Code, wrongTurn.ErrorsCollection.Single().Code);
    }

    [Fact]
    public async Task AFinishedGameOffersNoActions()
    {
        string id = (await manager.StartSessionAsync("tic-tac-toe", default)).Value!.SessionId;
        (TicTacToeSessionMark Mark, char Column, int Row)[] game =
            [(TicTacToeSessionMark.X, 'A', 1), (TicTacToeSessionMark.O, 'A', 2), (TicTacToeSessionMark.X, 'B', 1), (TicTacToeSessionMark.O, 'B', 2), (TicTacToeSessionMark.X, 'C', 1)];
        foreach ((TicTacToeSessionMark mark, char column, int row) in game)
        {
            Assert.True((await manager.PerformAsync(id, new TicTacToePlaceMarkAction(mark, new TicTacToeSessionPosition(column, row)), default)).Success);
        }

        Assert.False((await manager.GetLegalActionsAsync(id, default)).Success);
    }

    [Fact]
    public async Task CheckersOffersTheStartingSideItsOpeningSteps()
    {
        string id = (await manager.StartSessionAsync("checkers", default)).Value!.SessionId;

        IReadOnlyList<GameAction> legal = (await manager.GetLegalActionsAsync(id, default)).Value!;

        Assert.Equal(7, legal.Count);
        Assert.All(legal, action => Assert.Equal(CheckersSessionSide.Red, ((CheckersMoveAction)action).Side));
        Assert.False((await manager.ValidateActionAsync(id, new CheckersMoveAction(CheckersSessionSide.Black, new CheckersSessionPosition('B', 6), new CheckersSessionPosition('A', 5)), default)).Success);
    }

    [Fact]
    public async Task ChessOffersTwentyOpeningMovesAndRejectsAnIllegalOne()
    {
        string id = (await manager.StartSessionAsync("chess", default)).Value!.SessionId;

        Assert.Equal(20, (await manager.GetLegalActionsAsync(id, default)).Value!.Count);
        Assert.False((await manager.ValidateActionAsync(id, new ChessMovePieceAction(ChessSessionSide.White, new ChessSessionSquare('E', 2), new ChessSessionSquare('E', 5)), default)).Success);
    }

    [Fact]
    public async Task SolitaireAlwaysOffersADrawAndRejectsAnOversizedRun()
    {
        string id = (await manager.StartSessionAsync("solitaire", default)).Value!.SessionId;

        IReadOnlyList<GameAction> legal = (await manager.GetLegalActionsAsync(id, default)).Value!;

        Assert.Contains(legal, action => action is SolitaireDrawAction);
        ComponentResponse oversized = await manager.ValidateActionAsync(id, new SolitaireMoveCardsAction(SolitaireSessionPile.Tableau(0), SolitaireSessionPile.Tableau(1), 99), default);
        Assert.False(oversized.Success);
    }

    [Fact]
    public async Task GinOffersOnlyTheNextStepOfTheTurn()
    {
        string id = (await manager.StartSessionAsync("gin-rummy", default)).Value!.SessionId;
        GinSessionPlayer player = (await manager.GetViewAsync(id, default)).Value is GinSessionView { Active: { } active } ? active : GinSessionPlayer.One;

        Assert.Equal([new GinRevealAction(player)], (await manager.GetLegalActionsAsync(id, default)).Value);

        await manager.PerformAsync(id, new GinRevealAction(player), default);
        IReadOnlyList<GameAction> draws = (await manager.GetLegalActionsAsync(id, default)).Value!;
        Assert.All(draws, action => Assert.IsType<GinDrawAction>(action));
        Assert.False((await manager.ValidateActionAsync(id, new GinRevealAction(player), default)).Success);

        await manager.PerformAsync(id, draws[0], default);
        IReadOnlyList<GameAction> turn = (await manager.GetLegalActionsAsync(id, default)).Value!;
        Assert.Equal(11, turn.OfType<GinDiscardAction>().Count());
        Assert.DoesNotContain(turn, action => action is GinDrawAction);
    }

    [Fact]
    public async Task StudOffersTheShowdownOnlyOnce()
    {
        string id = (await manager.StartSessionAsync("five-card-stud", default)).Value!.SessionId;

        Assert.Equal([new StudShowdownAction()], (await manager.GetLegalActionsAsync(id, default)).Value);

        await manager.PerformAsync(id, new StudShowdownAction(), default);

        Assert.False((await manager.GetLegalActionsAsync(id, default)).Success);
        Assert.False((await manager.ValidateActionAsync(id, new StudShowdownAction(), default)).Success);
    }

    [Fact]
    public async Task AnUnknownSessionIsRejected()
    {
        ComponentResponse<IReadOnlyList<GameAction>> legal = await manager.GetLegalActionsAsync("missing", default);
        ComponentResponse validated = await manager.ValidateActionAsync("missing", new SolitaireDrawAction(), default);

        Assert.Equal(GameSessionReasonCodes.UnknownSession, legal.ErrorsCollection.Single().Code.Value);
        Assert.Equal(GameSessionReasonCodes.UnknownSession, validated.ErrorsCollection.Single().Code.Value);
    }

    [Fact]
    public async Task AnActionForAnotherGameIsNotSupported()
    {
        string id = (await manager.StartSessionAsync("tic-tac-toe", default)).Value!.SessionId;

        ComponentResponse validated = await manager.ValidateActionAsync(id, new SolitaireDrawAction(), default);

        Assert.Equal(GameSessionReasonCodes.ActionNotSupported, validated.ErrorsCollection.Single().Code.Value);
    }
}
