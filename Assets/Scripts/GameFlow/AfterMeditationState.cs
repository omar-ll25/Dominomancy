public class AfterMeditationState : TurnStartState
{
    public override bool CanMeditate(Match match)
    {
        return false;
    }

    public override bool CanPass(Match match)
    {
        return true;
    }

    public override MoveResult Meditate(Match match)
    {
        return MoveResult.Fail(MoveError.AlreadyMeditated);
    }
}
