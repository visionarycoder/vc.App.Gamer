namespace vc.Gamer.Engine.BoardGames.Contract.TicTacToe;

/// <summary>What a viewer may see: nine cells, the active mark during play, the outcome once finished, and a status sentence.</summary>
public sealed record TicTacToeView(
    IReadOnlyList<TicTacToeCellView> Cells,
    TicTacToeMark? ActiveMark,
    TicTacToeOutcome? Outcome,
    string Status);
