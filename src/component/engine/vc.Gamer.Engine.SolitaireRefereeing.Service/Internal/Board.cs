using vc.Gamer.Engine.SolitaireRefereeing.Contract;

namespace vc.Gamer.Engine.SolitaireRefereeing.Service.Internal;

/// <summary>A mutable working copy of a position; the Engine edits one and freezes it into a new state.</summary>
internal sealed class Board
{
    private Board()
    {
    }

    public int Pass { get; set; }

    public List<SolitaireCard> Stock { get; private set; } = [];

    public List<SolitaireCard> Waste { get; private set; } = [];

    public List<List<SolitaireTableauCard>> Tableau { get; private set; } = [];

    public List<List<SolitaireCard>> Foundations { get; private set; } = [];

    public static Board From(SolitaireState state) => new()
    {
        Pass = state.Pass,
        Stock = [.. state.Stock],
        Waste = [.. state.Waste],
        Tableau = [.. state.Tableau.Select(pile => pile.ToList())],
        Foundations = [.. state.Foundations.Select(pile => pile.ToList())],
    };

    public static Board Empty(int pass) => new()
    {
        Pass = pass,
        Tableau = [.. Enumerable.Range(0, SolitaireDeck.TableauPiles).Select(_ => new List<SolitaireTableauCard>())],
        Foundations = [.. Enumerable.Range(0, SolitaireDeck.Foundations).Select(_ => new List<SolitaireCard>())],
    };

    public SolitaireState ToState(SolitairePhase phase) => new(
        phase,
        Pass,
        [.. Stock],
        [.. Waste],
        [.. Tableau.Select(pile => (IReadOnlyList<SolitaireTableauCard>)[.. pile])],
        [.. Foundations.Select(pile => (IReadOnlyList<SolitaireCard>)[.. pile])]);
}
