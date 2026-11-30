using System.Collections.Generic;
using UnityEngine;

public class BoardView : MonoBehaviour
{
    [SerializeField] RectTransform container;
    [SerializeField] TileView boardTilePrefab;
    [SerializeField] GameObject emptyHint;
    [SerializeField] float longSide = 120;
    [SerializeField] float shortSide = 66;
    [SerializeField] float gap = 3;
    [SerializeField] float margin = 10;

    readonly List<TileView> views = new List<TileView>();

    public void Show(Board board)
    {
        emptyHint.SetActive(board.IsEmpty);
        Vector2 halfArea = container.rect.size / 2 - Vector2.one * margin;
        SnakeLayout layout = new SnakeLayout(longSide, shortSide, gap, halfArea.x);
        TilePlacement[] placements = layout.Arrange(board);
        for (int i = 0; i < placements.Length; i++)
        {
            TileView view = GetView(i);
            view.Show(board.Tiles[i].Tile, placements[i].Top, placements[i].Bottom);
            view.Place(placements[i].Position, placements[i].Angle);
        }
        HideViewsFrom(placements.Length);
        container.localScale = Vector3.one * GetFitScale(placements, halfArea);
    }

    static float GetFitScale(TilePlacement[] placements, Vector2 halfArea)
    {
        float scale = 1;
        foreach (TilePlacement placement in placements)
        {
            float reachX = Mathf.Abs(placement.Position.x) + placement.Size.x / 2;
            float reachY = Mathf.Abs(placement.Position.y) + placement.Size.y / 2;
            scale = Mathf.Min(scale, halfArea.x / reachX, halfArea.y / reachY);
        }
        return scale;
    }

    TileView GetView(int index)
    {
        if (index == views.Count)
        {
            views.Add(Instantiate(boardTilePrefab, container));
        }
        views[index].gameObject.SetActive(true);
        return views[index];
    }

    void HideViewsFrom(int index)
    {
        for (int i = index; i < views.Count; i++)
        {
            views[i].gameObject.SetActive(false);
        }
    }
}
