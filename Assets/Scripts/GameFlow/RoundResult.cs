public class RoundResult
{
    public const int NoWinner = -1;

    public int WinnerIndex { get; }
    public int Points { get; }
    public bool IsBlocked { get; }
    public bool IsDraw => WinnerIndex == NoWinner;

    public RoundResult(int winnerIndex, int points, bool isBlocked)
    {
        WinnerIndex = winnerIndex;
        Points = points;
        IsBlocked = isBlocked;
    }
}
