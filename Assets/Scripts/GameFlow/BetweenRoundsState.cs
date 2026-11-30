public class BetweenRoundsState : MatchState
{
    public override MoveResult StartRound(Match match)
    {
        match.DealRound();
        return MoveResult.Success;
    }
}
