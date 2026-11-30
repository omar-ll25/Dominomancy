using System.Collections.Generic;

public class Board
{
    readonly List<PlacedTile> tiles = new List<PlacedTile>();

    public IReadOnlyList<PlacedTile> Tiles => tiles;
    public bool IsEmpty => tiles.Count == 0;
    public int FirstTileIndex { get; private set; }

    public Domain GetExposedDomain(BoardEnd end)
    {
        return end == BoardEnd.Left ? tiles[0].LeftSide : tiles[tiles.Count - 1].RightSide;
    }

    public PlacedTile Place(Tile tile, BoardEnd end, bool flipped)
    {
        PlacedTile placedTile = Orient(tile, end, flipped);
        int index = end == BoardEnd.Left ? 0 : tiles.Count;
        if (end == BoardEnd.Left && !IsEmpty)
        {
            FirstTileIndex++;
        }
        tiles.Insert(index, placedTile);
        return placedTile;
    }

    PlacedTile Orient(Tile tile, BoardEnd end, bool flipped)
    {
        Domain connecting = tile.GetConnectingSide(flipped);
        Domain exposed = tile.GetExposedSide(flipped);
        if (IsEmpty || end == BoardEnd.Right)
        {
            return new PlacedTile(tile, connecting, exposed);
        }
        return new PlacedTile(tile, exposed, connecting);
    }
}
