using Bomber.Domain.Common;
using Bomber.Domain.Enums;
using Bomber.Domain.Factories;
using Bomber.Domain.PowerUps;

namespace Bomber.Domain.Maps.TileTypes;

public abstract class DestructibleWallSource : Wall, IDestructible
{
    public override bool CanBeDestroyed => true;

    List<IDestructible> connectedWalls = new();


    public void AddWall(IDestructible wall)
    {
        connectedWalls.Add(wall);
    }

    public void Destroy(Map map)
    {
        GridPosition position = map.FindPosition(this);

        if (position.X < 0 || position.Y < 0)
            return;

        DestroySelf(map, position);

        foreach (var wall in connectedWalls)
            wall.Destroy(map);
    }

    void DestroySelf(Map map, GridPosition position)
    {
        if (this is ClassicDestructibleWallSource)
            map.SetTileType(position, TileTypeFactory.Get<ClassicFloor>());
        else
            map.SetTileType(position, TileTypeFactory.Get<IceFloor>());
    }
}
