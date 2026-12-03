namespace Bomber.Domain.Maps.TileTypes
{
    public class ClassicDestructibleWall : DestructibleWall
    {
        public ClassicDestructibleWall()
        {
            Name = "Classic destructible wall";
            Theme = Map.MapType.Classic;
        }

        public override TResult Accept<TResult>(ITileTypeVisitor<TResult> visitor)
            => visitor.VisitClassicDestructibleWall(this);
    }
}
