namespace Bomber.Domain.Maps.TileTypes;

public abstract class Floor : TileType
{
    public override bool IsWalkable => true;

    // Read-only after construction: this object is shared by many tiles (Flyweight).
    public float walkingSpeedModifier { get; protected init; } = 1f;
}
