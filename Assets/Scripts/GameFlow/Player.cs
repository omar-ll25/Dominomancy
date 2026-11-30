using System.Collections.Generic;

public class Player
{
    public List<Tile> Hand { get; } = new List<Tile>();
    public int Score { get; private set; }

    public Tile FindTile(int tileId)
    {
        return Hand.Find(tile => tile.Id == tileId);
    }

    public void AddPoints(int points)
    {
        Score += points;
    }
}
