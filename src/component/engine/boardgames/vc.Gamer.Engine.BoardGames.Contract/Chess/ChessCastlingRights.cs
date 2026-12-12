namespace vc.Gamer.Engine.BoardGames.Contract.Chess;

/// <summary>Which castling moves remain possible, ignoring whether pieces stand between or squares are attacked.</summary>
public sealed record ChessCastlingRights(bool WhiteKingSide, bool WhiteQueenSide, bool BlackKingSide, bool BlackQueenSide)
{
    public static ChessCastlingRights None { get; } = new(false, false, false, false);
}
