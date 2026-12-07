namespace Gamer.Ifx;

/// <summary>
/// The catalog categories a game belongs to. A game belongs to exactly one category.
/// </summary>
public enum GameCategory
{
    /// <summary>Games played on a board of cells, squares or points.</summary>
    Board = 0,

    /// <summary>Games played with cards: hands, decks, piles and tables.</summary>
    Card = 1,

    /// <summary>Games of planning against an opponent: Chess and successors.</summary>
    Strategy = 2,
}
