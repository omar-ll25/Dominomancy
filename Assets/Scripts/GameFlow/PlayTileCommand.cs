public class PlayTileCommand : IGameCommand
{
    public int PlayerIndex { get; }
    public int TileId { get; }
    public BoardEnd End { get; }
    public bool Flipped { get; }

    public PlayTileCommand(int playerIndex, int tileId, BoardEnd end, bool flipped)
    {
        PlayerIndex = playerIndex;
        TileId = tileId;
        End = end;
        Flipped = flipped;
    }

    public MoveResult Execute(Match match)
    {
        return match.Play(TileId, End, Flipped);
    }
}
