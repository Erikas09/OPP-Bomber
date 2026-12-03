using Bomber.Application.Models;
using Bomber.Domain.Maps.TileTypes;

namespace Bomber.Application.Visitors;

/// <summary>
/// Concrete Visitor #1: exports a tile type to the network DTO enum
/// <see cref="MapCellType"/> that the client uses to draw the map.
/// </summary>
public sealed class TileTypeExportVisitor : ITileTypeVisitor<MapCellType>
{
    public MapCellType VisitClassicFloor(ClassicFloor floor)
        => MapCellType.Floor;

    public MapCellType VisitIceFloor(IceFloor floor)
        => MapCellType.IceFloor;

    public MapCellType VisitClassicIndestructibleWall(ClassicIndestructibleWall wall)
        => MapCellType.IndestructibleWall;

    public MapCellType VisitIceIndestructibleWall(IceIndestructibleWall wall)
        => MapCellType.IceIndestructibleWall;

    public MapCellType VisitClassicDestructibleWall(ClassicDestructibleWall wall)
        => MapCellType.DestructibleWall;

    public MapCellType VisitIceDestructibleWall(IceDestructibleWall wall)
        => MapCellType.IceDestructibleWall;

    public MapCellType VisitClassicDestructibleWallSource(ClassicDestructibleWallSource source)
        => MapCellType.DestructibleWallSource;

    public MapCellType VisitIceDestructibleWallSource(IceDestructibleWallSource source)
        => MapCellType.IceDestructibleWallSource;
}
