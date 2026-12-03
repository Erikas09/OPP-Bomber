namespace Bomber.Domain.Maps.TileTypes
{
    public class IceDestructibleWall : DestructibleWall
    {
        public IceDestructibleWall()
        {
            Name = "Ice destructible wall";
            Theme = Map.MapType.Ice;
        }

        public override TResult Accept<TResult>(ITileTypeVisitor<TResult> visitor)
            => visitor.VisitIceDestructibleWall(this);
    }
}
