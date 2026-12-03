namespace Bomber.Domain.Maps.TileTypes;

public abstract class IndestructibleWall : Wall
{
    public override bool CanBeDestroyed => false;
}
