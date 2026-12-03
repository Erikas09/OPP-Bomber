namespace Bomber.Domain.Maps.TileTypes;

/// <summary>
/// Visitor. Declares one Visit method per concrete <see cref="TileType"/>.
/// A new operation on tile types is added as a new visitor class,
/// without changing the tile type classes themselves.
/// TResult is the value the operation produces (e.g. a DTO enum).
/// </summary>
public interface ITileTypeVisitor<TResult>
{
    TResult VisitClassicFloor(ClassicFloor floor);
    TResult VisitIceFloor(IceFloor floor);

    TResult VisitClassicIndestructibleWall(ClassicIndestructibleWall wall);
    TResult VisitIceIndestructibleWall(IceIndestructibleWall wall);

    TResult VisitClassicDestructibleWall(ClassicDestructibleWall wall);
    TResult VisitIceDestructibleWall(IceDestructibleWall wall);

    TResult VisitClassicDestructibleWallSource(ClassicDestructibleWallSource source);
    TResult VisitIceDestructibleWallSource(IceDestructibleWallSource source);
}
