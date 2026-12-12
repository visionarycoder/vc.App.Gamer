namespace vc.Gamer.Engine.GinRummyRefereeing.Contract;

public enum GinMoveKind
{
    /// <summary>The incoming player confirms the hand-over and sees their hand.</summary>
    Reveal,
    DrawStock,
    DrawDiscard,
    Discard,

    /// <summary>Discards a card and ends the hand with deadwood of 10 or fewer.</summary>
    Knock,

    /// <summary>Discards a card and ends the hand with every remaining card in a meld.</summary>
    Gin,
}

/// <summary>An action by <paramref name="Player"/>; <paramref name="Card"/> is the card to discard for the discard, knock and gin kinds.</summary>
public sealed record GinMove(GinMoveKind Kind, GinPlayer Player, GinCard? Card)
{
    public static GinMove Reveal(GinPlayer player) => new(GinMoveKind.Reveal, player, null);

    public static GinMove DrawStock(GinPlayer player) => new(GinMoveKind.DrawStock, player, null);

    public static GinMove DrawDiscard(GinPlayer player) => new(GinMoveKind.DrawDiscard, player, null);

    public static GinMove Discard(GinPlayer player, GinCard card) => new(GinMoveKind.Discard, player, card);

    public static GinMove Knock(GinPlayer player, GinCard card) => new(GinMoveKind.Knock, player, card);

    public static GinMove Gin(GinPlayer player, GinCard card) => new(GinMoveKind.Gin, player, card);
}
