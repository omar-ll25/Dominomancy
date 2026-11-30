using UnityEngine;

public class SnakeLayout
{
    readonly float longSide;
    readonly float shortSide;
    readonly float gap;
    readonly float halfWidth;
    int side;
    int direction;
    float edge;
    float rowY;
    bool hasJustTurned;

    int VerticalDirection => -side;

    public SnakeLayout(float longSide, float shortSide, float gap, float halfWidth)
    {
        this.longSide = longSide;
        this.shortSide = shortSide;
        this.gap = gap;
        this.halfWidth = halfWidth;
    }

    public TilePlacement[] Arrange(Board board)
    {
        TilePlacement[] placements = new TilePlacement[board.Tiles.Count];
        if (board.IsEmpty)
        {
            return placements;
        }
        int first = board.FirstTileIndex;
        float firstHalf = (board.Tiles[first].Tile.IsDouble ? shortSide : longSide) / 2;
        StartBranch(1, firstHalf);
        placements[first] = Create(board.Tiles[first], Vector2.zero, Vector2.right);
        for (int i = first + 1; i < placements.Length; i++)
        {
            placements[i] = Add(board.Tiles[i]);
        }
        StartBranch(-1, firstHalf);
        for (int i = first - 1; i >= 0; i--)
        {
            placements[i] = Add(board.Tiles[i]);
        }
        return placements;
    }

    void StartBranch(int branchSide, float firstHalf)
    {
        side = branchSide;
        direction = branchSide;
        edge = branchSide * firstHalf;
        rowY = 0;
        hasJustTurned = false;
    }

    TilePlacement Add(PlacedTile tile)
    {
        if (hasJustTurned)
        {
            return AddAfterCorner(tile);
        }
        bool isDouble = tile.Tile.IsDouble;
        float length = isDouble ? shortSide : longSide;
        return isDouble || Fits(length) ? AddToRow(tile, length) : AddCorner(tile);
    }

    bool Fits(float length)
    {
        float cornerSpace = (longSide + shortSide) / 2;
        return direction * edge + gap + length <= halfWidth - cornerSpace;
    }

    TilePlacement AddToRow(PlacedTile tile, float length)
    {
        Vector2 position = new Vector2(edge + direction * (gap + length / 2), rowY);
        edge += direction * (gap + length);
        return Create(tile, position, new Vector2(direction, 0));
    }

    TilePlacement AddCorner(PlacedTile tile)
    {
        float columnX = edge + direction * (gap + shortSide / 2);
        float overhang = (longSide - shortSide) / 2;
        Vector2 position = new Vector2(columnX, rowY + VerticalDirection * overhang);
        TilePlacement placement = Create(tile, position, new Vector2(0, VerticalDirection));
        edge = columnX + direction * shortSide / 2;
        rowY += VerticalDirection * (longSide + gap);
        direction = -direction;
        hasJustTurned = true;
        return placement;
    }

    TilePlacement AddAfterCorner(PlacedTile tile)
    {
        hasJustTurned = false;
        if (!tile.Tile.IsDouble)
        {
            Vector2 center = new Vector2(edge + direction * longSide / 2, rowY);
            edge += direction * longSide;
            return Create(tile, center, new Vector2(direction, 0));
        }
        float columnX = edge + direction * shortSide / 2;
        edge = columnX + direction * longSide / 2;
        return Create(tile, new Vector2(columnX, rowY), new Vector2(0, VerticalDirection));
    }

    TilePlacement Create(PlacedTile tile, Vector2 position, Vector2 flow)
    {
        Domain near = side > 0 ? tile.LeftSide : tile.RightSide;
        Domain far = side > 0 ? tile.RightSide : tile.LeftSide;
        float angle = GetAngle(tile.Tile.IsDouble, flow);
        bool isUpright = Mathf.Approximately(angle, 0) || Mathf.Approximately(Mathf.Abs(angle), 180);
        Vector2 size = isUpright ? new Vector2(shortSide, longSide) : new Vector2(longSide, shortSide);
        return new TilePlacement(position, size, angle, near, far);
    }

    static float GetAngle(bool isDouble, Vector2 flow)
    {
        if (isDouble)
        {
            return flow.x != 0 ? 0 : 90;
        }
        return Vector2.SignedAngle(Vector2.down, flow);
    }
}
