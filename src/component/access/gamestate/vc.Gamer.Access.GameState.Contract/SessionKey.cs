namespace vc.Gamer.Access.GameState.Contract;

/// <summary>An opaque, unguessable key naming one stored game.</summary>
public sealed record SessionKey(string Value)
{
    public override string ToString() => Value;
}
