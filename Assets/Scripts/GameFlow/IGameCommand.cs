public interface IGameCommand
{
    int PlayerIndex { get; }
    MoveResult Execute(Match match);
}
