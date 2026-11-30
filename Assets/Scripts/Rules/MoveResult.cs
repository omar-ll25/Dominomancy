public class MoveResult
{
    public static readonly MoveResult Success = new MoveResult(MoveError.None);

    public MoveError Error { get; }
    public Domain AttackingDomain { get; }
    public Domain ExposedDomain { get; }
    public bool IsSuccess => Error == MoveError.None;

    MoveResult(MoveError error, Domain attackingDomain = default, Domain exposedDomain = default)
    {
        Error = error;
        AttackingDomain = attackingDomain;
        ExposedDomain = exposedDomain;
    }

    public static MoveResult Fail(MoveError error)
    {
        return new MoveResult(error);
    }

    public static MoveResult DoesNotBeat(Domain attackingDomain, Domain exposedDomain)
    {
        return new MoveResult(MoveError.DoesNotBeat, attackingDomain, exposedDomain);
    }
}
