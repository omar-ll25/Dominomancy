public class PassCommand : IGameCommand
{
    public int PlayerIndex { get; }

    public PassCommand(int playerIndex)
    {
        PlayerIndex = playerIndex;
    }

    public MoveResult Execute(Match match)
    {
        return match.Pass();
    }
}
