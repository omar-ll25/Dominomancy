using System;
using UnityEngine;
using UnityEngine.UI;

public class TileView : MonoBehaviour
{
    [Tooltip("Same order as the Domain enum")]
    [SerializeField] Sprite[] domainIcons;
    [SerializeField] Image topIcon;
    [SerializeField] Image bottomIcon;
    [SerializeField] Button button;
    [SerializeField] GameObject highlight;
    [SerializeField] float selectedScale = 1.15f;

    public Tile Tile { get; private set; }

    public event Action<Tile> Clicked;

    void Awake()
    {
        if (button != null)
        {
            button.onClick.AddListener(() => Clicked?.Invoke(Tile));
        }
    }

    public void Show(Tile tile, Domain top, Domain bottom)
    {
        Tile = tile;
        topIcon.sprite = domainIcons[(int)top];
        bottomIcon.sprite = domainIcons[(int)bottom];
    }

    public void Place(Vector2 position, float angle)
    {
        RectTransform rectTransform = (RectTransform)transform;
        rectTransform.anchoredPosition = position;
        rectTransform.localRotation = Quaternion.Euler(0, 0, angle);
        topIcon.rectTransform.localRotation = Quaternion.Euler(0, 0, -angle);
        bottomIcon.rectTransform.localRotation = Quaternion.Euler(0, 0, -angle);
    }

    public void SetSelected(bool isSelected)
    {
        highlight.SetActive(isSelected);
        transform.localScale = Vector3.one * (isSelected ? selectedScale : 1f);
    }
}
