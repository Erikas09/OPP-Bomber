namespace Bomber.Domain.Maps.TileTypes
{
    public class IceDestructibleWallSource : DestructibleWallSource
    {
        public IceDestructibleWallSource()
        {
            Name = "Ice destructible wall source";
            Theme = Map.MapType.Ice;
        }

        public override TResult Accept<TResult>(ITileTypeVisitor<TResult> visitor)
            => visitor.VisitIceDestructibleWallSource(this);
    }
}
