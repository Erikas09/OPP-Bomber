namespace Bomber.Domain.Maps.TileTypes
{
    public class ClassicFloor : Floor
    {
        public ClassicFloor()
        {
            Name = "Classic floor";
            Theme = Map.MapType.Classic;
            walkingSpeedModifier = 1f;
        }

        public override TResult Accept<TResult>(ITileTypeVisitor<TResult> visitor)
            => visitor.VisitClassicFloor(this);
    }
}
