public abstract class MatchState
{
    public virtual bool IsRoundActive => false;
    public virtual bool IsMatchOver => false;

    public virtual bool CanMeditate(Match match)
    {
        return false;
    }

    public virtual bool CanPass(Match match)
    {
        return false;
    }

    public virtual MoveResult StartRound(Match match)
    {
        return MoveResult.Fail(MoveError.RoundInProgress);
    }

    public virtual MoveResult Play(Match match, int tileId, BoardEnd end, bool flipped)
    {
        return MoveResult.Fail(MoveError.NoActiveRound);
    }

    public virtual MoveResult Meditate(Match match)
    {
        return MoveResult.Fail(MoveError.NoActiveRound);
    }

    public virtual MoveResult Pass(Match match)
    {
        return MoveResult.Fail(MoveError.NoActiveRound);
    }
}
