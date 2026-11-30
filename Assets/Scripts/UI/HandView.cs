using System;
using System.Collections.Generic;
using UnityEngine;

public class HandView : MonoBehaviour
{
    [SerializeField] RectTransform container;
    [SerializeField] TileView tilePrefab;

    readonly List<TileView> views = new List<TileView>();

    public event Action<Tile> TileClicked;

    public void Show(IReadOnlyList<Tile> tiles, Tile selectedTile, bool flipped)
    {
        Clear();
        foreach (Tile tile in tiles)
        {
            AddTile(tile, tile == selectedTile, flipped);
        }
    }

    void AddTile(Tile tile, bool isSelected, bool flipped)
    {
        TileView view = Instantiate(tilePrefab, container);
        bool showFlipped = isSelected && flipped;
        view.Show(tile, tile.GetConnectingSide(showFlipped), tile.GetExposedSide(showFlipped));
        view.SetSelected(isSelected);
        view.Clicked += clickedTile => TileClicked?.Invoke(clickedTile);
        views.Add(view);
    }

    void Clear()
    {
        foreach (TileView view in views)
        {
            view.gameObject.SetActive(false);
            Destroy(view.gameObject);
        }
        views.Clear();
    }
}
