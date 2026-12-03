using Bomber.Domain.Maps.TileTypes;

namespace Bomber.Domain.Factories;

public class ClassicMapFactory : IMapFactory
{
    public DestructibleWall CreateDestructibleWall()
    {
        return TileTypeFactory.Get<ClassicDestructibleWall>();
    }

    public Floor CreateFloor()
    {
        return TileTypeFactory.Get<ClassicFloor>();
    }

    public IndestructibleWall CreateIndestructibleWall()
    {
        return TileTypeFactory.Get<ClassicIndestructibleWall>();
    }

    public DestructibleWallSource CreateDestructibleWallSource()
    {
        return TileTypeFactory.Get<ClassicDestructibleWallSource>();
    }
}
