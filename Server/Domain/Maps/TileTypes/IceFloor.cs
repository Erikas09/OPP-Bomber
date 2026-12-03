namespace Bomber.Domain.Maps.TileTypes
{
    public class IceFloor : Floor
    {
        public IceFloor()
        {
            Name = "Ice floor";
            Theme = Map.MapType.Ice;
            walkingSpeedModifier = 1.5f;
        }

        public override TResult Accept<TResult>(ITileTypeVisitor<TResult> visitor)
            => visitor.VisitIceFloor(this);
    }
}
