using UnityEngine;

public class TilePlacement
{
    public Vector2 Position { get; }
    public Vector2 Size { get; }
    public float Angle { get; }
    public Domain Top { get; }
    public Domain Bottom { get; }

    public TilePlacement(Vector2 position, Vector2 size, float angle, Domain top, Domain bottom)
    {
        Position = position;
        Size = size;
        Angle = angle;
        Top = top;
        Bottom = bottom;
    }
}
