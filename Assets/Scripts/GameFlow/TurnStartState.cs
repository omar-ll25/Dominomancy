public class TurnStartState : MatchState
{
    public override bool IsRoundActive => true;

    public override bool CanMeditate(Match match)
    {
        return match.PoolCount > 0;
    }

    public override bool CanPass(Match match)
    {
        return match.PoolCount == 0;
    }

    public override MoveResult Play(Match match, int tileId, BoardEnd end, bool flipped)
    {
        return match.PlaceTile(tileId, end, flipped);
    }

    public override MoveResult Meditate(Match match)
    {
        if (!CanMeditate(match))
        {
            return MoveResult.Fail(MoveError.PoolEmpty);
        }
        match.ChangeState(new AfterMeditationState());
        match.DrawTile();
        return MoveResult.Success;
    }

    public override MoveResult Pass(Match match)
    {
        if (!CanPass(match))
        {
            return MoveResult.Fail(MoveError.MustMeditateFirst);
        }
        match.PassTurn();
        return MoveResult.Success;
    }
}
