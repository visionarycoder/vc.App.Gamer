namespace vc.Gamer.Engine.ChessRefereeing.Service.Internal;

internal enum MoveKind
{
    Normal,
    EnPassant,
    Castle,
}

/// <summary>A move between square indexes (rank * 8 + file, A1 = 0). <paramref name="Promotion"/> is a piece kind, or 0.</summary>
internal readonly record struct Move(int From, int To, int Promotion, MoveKind Kind);
