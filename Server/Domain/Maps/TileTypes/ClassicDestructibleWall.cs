namespace Bomber.Domain.Maps.TileTypes
{
    public class ClassicDestructibleWall : DestructibleWall
    {
        public ClassicDestructibleWall()
        {
            Name = "Classic destructible wall";
            Theme = Map.MapType.Classic;
        }
    }
}
