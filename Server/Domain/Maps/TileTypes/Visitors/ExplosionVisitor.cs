namespace Bomber.Domain.Maps.TileTypes.Visitors;

/// <summary>
/// How an explosion interacts with a tile.
/// </summary>
public enum ExplosionInteraction
{
    /// <summary>Explosion covers the tile and keeps going (floor).</summary>
    PassThrough,

    /// <summary>Explosion covers the tile and destroys it; normal bombs stop here.</summary>
    Destroy,

    /// <summary>Explosion stops before the tile (indestructible wall).</summary>
    Block
}

/// <summary>
/// Concrete Visitor #2: decides how an explosion interacts with each tile type.
/// Used by BombSystem and by the bots' BombAvoidStrategy.
/// </summary>
public sealed class ExplosionVisitor : ITileTypeVisitor<ExplosionInteraction>
{
    public ExplosionInteraction VisitClassicFloor(ClassicFloor floor)
        => ExplosionInteraction.PassThrough;

    public ExplosionInteraction VisitIceFloor(IceFloor floor)
        => ExplosionInteraction.PassThrough;

    public ExplosionInteraction VisitClassicIndestructibleWall(ClassicIndestructibleWall wall)
        => ExplosionInteraction.Block;

    public ExplosionInteraction VisitIceIndestructibleWall(IceIndestructibleWall wall)
        => ExplosionInteraction.Block;

    public ExplosionInteraction VisitClassicDestructibleWall(ClassicDestructibleWall wall)
        => ExplosionInteraction.Destroy;

    public ExplosionInteraction VisitIceDestructibleWall(IceDestructibleWall wall)
        => ExplosionInteraction.Destroy;

    public ExplosionInteraction VisitClassicDestructibleWallSource(ClassicDestructibleWallSource source)
        => ExplosionInteraction.Destroy;

    public ExplosionInteraction VisitIceDestructibleWallSource(IceDestructibleWallSource source)
        => ExplosionInteraction.Destroy;
}
