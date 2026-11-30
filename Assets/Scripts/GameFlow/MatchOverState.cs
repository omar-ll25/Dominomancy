public class MatchOverState : MatchState
{
    public override bool IsMatchOver => true;

    public override MoveResult StartRound(Match match)
    {
        return MoveResult.Fail(MoveError.MatchOver);
    }

    public override MoveResult Play(Match match, int tileId, BoardEnd end, bool flipped)
    {
        return MoveResult.Fail(MoveError.MatchOver);
    }

    public override MoveResult Meditate(Match match)
    {
        return MoveResult.Fail(MoveError.MatchOver);
    }

    public override MoveResult Pass(Match match)
    {
        return MoveResult.Fail(MoveError.MatchOver);
    }
}
