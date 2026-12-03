namespace Bomber.Domain.Maps.TileTypes.Visitors;

/// <summary>
/// How a player moves on a surface.
/// </summary>
public enum MovementMode
{
    /// <summary>Not a surface you walk on (walls) – movement is not adjusted.</summary>
    None,

    /// <summary>Direct movement: speed × modifier.</summary>
    Normal,

    /// <summary>Ice: the player accelerates and slides.</summary>
    Sliding
}

public sealed record SurfaceMovement(MovementMode Mode, float SpeedModifier);

/// <summary>
/// Concrete Visitor #3: tells PlayerSystem how a player moves on each tile type.
/// </summary>
public sealed class SurfaceMovementVisitor : ITileTypeVisitor<SurfaceMovement>
{
    private static readonly SurfaceMovement NotASurface = new(MovementMode.None, 1f);

    public SurfaceMovement VisitClassicFloor(ClassicFloor floor)
        => new(MovementMode.Normal, floor.walkingSpeedModifier);

    public SurfaceMovement VisitIceFloor(IceFloor floor)
        => new(MovementMode.Sliding, floor.walkingSpeedModifier);

    public SurfaceMovement VisitClassicIndestructibleWall(ClassicIndestructibleWall wall)
        => NotASurface;

    public SurfaceMovement VisitIceIndestructibleWall(IceIndestructibleWall wall)
        => NotASurface;

    public SurfaceMovement VisitClassicDestructibleWall(ClassicDestructibleWall wall)
        => NotASurface;

    public SurfaceMovement VisitIceDestructibleWall(IceDestructibleWall wall)
        => NotASurface;

    public SurfaceMovement VisitClassicDestructibleWallSource(ClassicDestructibleWallSource source)
        => NotASurface;

    public SurfaceMovement VisitIceDestructibleWallSource(IceDestructibleWallSource source)
        => NotASurface;
}
