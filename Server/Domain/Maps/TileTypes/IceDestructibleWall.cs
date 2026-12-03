namespace Bomber.Domain.Maps.TileTypes
{
    public class IceDestructibleWall : DestructibleWall
    {
        public IceDestructibleWall()
        {
            Name = "Ice destructible wall";
            Theme = Map.MapType.Ice;
        }
    }
}
