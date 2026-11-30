using System;
using UnityEngine;

public class RoundTelemetry
{
    readonly int[] draws = new int[Match.PlayerCount];
    float startTime;
    float endTime;
    bool isRunning;

    public int RoundNumber { get; private set; }
    public int Turns { get; private set; }
    public int InvalidAttempts { get; private set; }
    public bool IsBlocked { get; private set; }
    public int WinnerIndex { get; private set; }
    public int Points { get; private set; }
    public int DurationSeconds => (int)((isRunning ? Time.time : endTime) - startTime);
    public int TotalDraws => draws[0] + draws[1];

    public void StartRound(int roundNumber)
    {
        RoundNumber = roundNumber;
        Turns = 0;
        InvalidAttempts = 0;
        IsBlocked = false;
        WinnerIndex = RoundResult.NoWinner;
        Points = 0;
        Array.Clear(draws, 0, draws.Length);
        startTime = Time.time;
        isRunning = true;
    }

    public void RecordTurn()
    {
        Turns++;
    }

    public void RecordDraw(int playerIndex)
    {
        draws[playerIndex]++;
    }

    public void RecordInvalidAttempt()
    {
        InvalidAttempts++;
    }

    public void EndRound(RoundResult result)
    {
        endTime = Time.time;
        isRunning = false;
        IsBlocked = result.IsBlocked;
        WinnerIndex = result.WinnerIndex;
        Points = result.Points;
    }

    public string ToCsv()
    {
        return string.Join(",", "telemetry", RoundNumber, DurationSeconds, Turns, draws[0], draws[1],
            InvalidAttempts, IsBlocked, WinnerIndex, Points);
    }
}
