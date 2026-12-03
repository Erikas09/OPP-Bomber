namespace Bomber.Domain.Maps.TileTypes
{
    public class ClassicDestructibleWallSource : DestructibleWallSource
    {
        public ClassicDestructibleWallSource()
        {
            Name = "Classic destructible wall source";
            Theme = Map.MapType.Classic;
        }
    }
}
