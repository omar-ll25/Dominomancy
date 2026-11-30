public class PlacedTile
{
    public Tile Tile { get; }
    public Domain LeftSide { get; }
    public Domain RightSide { get; }

    public PlacedTile(Tile tile, Domain leftSide, Domain rightSide)
    {
        Tile = tile;
        LeftSide = leftSide;
        RightSide = rightSide;
    }
}
