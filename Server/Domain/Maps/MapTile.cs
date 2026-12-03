using Bomber.Domain.Common;
using Bomber.Domain.Maps.TileTypes;

namespace Bomber.Domain.Maps;

/// <summary>
/// Flyweight Context. Holds the extrinsic (unique) state of one map tile
/// (its id and position) together with a reference to a shared <see cref="TileType"/> flyweight.
/// </summary>
public sealed class MapTile
{
    public Guid Id { get; }
    public GridPosition Position { get; }
    public TileType Type { get; }

    public MapTile(GridPosition position, TileType type)
    {
        Id = Guid.NewGuid();
        Position = position;
        Type = type;
    }

    public bool IsWalkable => Type.IsWalkable;

    public string Describe()
    {
        return Type.Describe(Position);
    }
}
