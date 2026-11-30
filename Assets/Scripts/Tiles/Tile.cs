public class Tile
{
    public int Id { get; }
    public Domain SideA { get; }
    public Domain SideB { get; }
    public bool IsDouble => SideA == SideB;

    public Tile(int id, Domain sideA, Domain sideB)
    {
        Id = id;
        SideA = sideA;
        SideB = sideB;
    }

    public Domain GetConnectingSide(bool flipped)
    {
        return flipped ? SideB : SideA;
    }

    public Domain GetExposedSide(bool flipped)
    {
        return flipped ? SideA : SideB;
    }
}
