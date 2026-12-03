namespace Bomber.Domain.Maps.TileTypes
{
    public class IceIndestructibleWall : IndestructibleWall
    {
        public IceIndestructibleWall()
        {
            Name = "Ice indestructible wall";
            Theme = Map.MapType.Ice;
        }

        public override TResult Accept<TResult>(ITileTypeVisitor<TResult> visitor)
            => visitor.VisitIceIndestructibleWall(this);

        public override bool CanBeDestroyed => true;
    }
}
