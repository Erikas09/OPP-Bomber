using Bomber.Domain.Maps.TileTypes;

namespace Bomber.Domain.Factories;

public class IceMapFactory : IMapFactory
{
    public DestructibleWall CreateDestructibleWall()
    {
        return TileTypeFactory.Get<IceDestructibleWall>();
    }

    public Floor CreateFloor()
    {
        return TileTypeFactory.Get<IceFloor>();
    }

    public IndestructibleWall CreateIndestructibleWall()
    {
        return TileTypeFactory.Get<IceIndestructibleWall>();
    }

    public DestructibleWallSource CreateDestructibleWallSource()
    {
        return TileTypeFactory.Get<IceDestructibleWallSource>();
    }
}
