using Bomber.Domain.Common;
using Bomber.Domain.Enums;
using Bomber.Domain.Factories;
using Bomber.Domain.PowerUps;

namespace Bomber.Domain.Maps.TileTypes;

public abstract class DestructibleWall : Wall, IDestructible
{
    public override bool CanBeDestroyed => true;

    public void Destroy(Map map)
    {
        GridPosition position = map.FindPosition(this);

        if (position.X < 0 || position.Y < 0)
            return;

        if (this is ClassicDestructibleWall)
            map.SetTileType(position, TileTypeFactory.Get<ClassicFloor>());
        else
            map.SetTileType(position, TileTypeFactory.Get<IceFloor>());
    }
}
