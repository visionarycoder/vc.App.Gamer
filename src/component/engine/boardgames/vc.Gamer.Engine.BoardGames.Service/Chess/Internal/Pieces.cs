namespace vc.Gamer.Engine.BoardGames.Service.Chess.Internal;

/// <summary>Piece codes: the low three bits are the kind (1 pawn to 6 king), bit 3 is set for Black.</summary>
internal static class Pieces
{
    public const byte Pawn = 1;
    public const byte Knight = 2;
    public const byte Bishop = 3;
    public const byte Rook = 4;
    public const byte Queen = 5;
    public const byte King = 6;

    public static int SideOf(byte piece) => piece >> 3;

    public static int KindOf(byte piece) => piece & 7;

    public static byte Make(int side, int kind) => (byte)((side << 3) | kind);
}
