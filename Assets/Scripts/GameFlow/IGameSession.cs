using System;
using System.Collections.Generic;

public interface IGameSession
{
    IRuleSet Rules { get; }
    int LocalPlayerIndex { get; }
    IReadOnlyList<Tile> LocalHand { get; }
    Board Board { get; }
    int PoolCount { get; }
    int CurrentPlayerIndex { get; }
    int RoundNumber { get; }
    bool IsOver { get; }
    bool CanMeditate { get; }
    bool CanPass { get; }

    event Action RoundStarted;
    event Action<int> TurnStarted;
    event Action<int> TilePlayed;
    event Action<int> TileDrawn;
    event Action<int> TurnPassed;
    event Action<MoveResult> MoveRejected;
    event Action<RoundResult> RoundEnded;

    int GetHandCount(int playerIndex);
    int GetScore(int playerIndex);
    void Play(int tileId, BoardEnd end, bool flipped);
    void Meditate();
    void Pass();
    void Continue();
}
