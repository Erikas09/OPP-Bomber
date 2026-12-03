namespace Bomber.Domain.Maps.TileTypes;

public abstract class Wall : TileType
{
    public override bool IsWalkable => false;

    public abstract bool CanBeDestroyed { get; }
}
