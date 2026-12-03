namespace Bomber.Domain.Maps.TileTypes
{
    public class ClassicIndestructibleWall : IndestructibleWall
    {
        public ClassicIndestructibleWall()
        {
            Name = "Classic indestructible wall";
            Theme = Map.MapType.Classic;
        }

        public override TResult Accept<TResult>(ITileTypeVisitor<TResult> visitor)
            => visitor.VisitClassicIndestructibleWall(this);

        public override bool CanBeDestroyed => true;
    }
}
