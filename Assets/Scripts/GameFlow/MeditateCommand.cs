public class MeditateCommand : IGameCommand
{
    public int PlayerIndex { get; }

    public MeditateCommand(int playerIndex)
    {
        PlayerIndex = playerIndex;
    }

    public MoveResult Execute(Match match)
    {
        return match.Meditate();
    }
}
