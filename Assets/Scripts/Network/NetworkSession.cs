using System;
using System.Collections.Generic;

public class NetworkSession : IGameSession
{
    readonly NetworkGameManager manager;
    readonly List<Tile> catalog;
    readonly List<Tile> hand = new List<Tile>();
    int[] handCounts = new int[Match.PlayerCount];
    int[] scores = new int[Match.PlayerCount];
    bool canMeditate;
    bool canPass;

    public IRuleSet Rules { get; }
    public int LocalPlayerIndex { get; }
    public IReadOnlyList<Tile> LocalHand => hand;
    public Board Board { get; private set; } = new Board();
    public int PoolCount { get; private set; }
    public int CurrentPlayerIndex { get; private set; }
    public int RoundNumber { get; private set; }
    public bool IsOver { get; private set; }
    public bool CanMeditate => IsLocalTurn && canMeditate;
    public bool CanPass => IsLocalTurn && canPass;

    bool IsLocalTurn => CurrentPlayerIndex == LocalPlayerIndex;

    public event Action RoundStarted;
    public event Action<int> TurnStarted;
    public event Action<int> TilePlayed;
    public event Action<int> TileDrawn;
    public event Action<int> TurnPassed;
    public event Action<MoveResult> MoveRejected;
    public event Action<RoundResult> RoundEnded;

    public NetworkSession(NetworkGameManager manager, IRuleSet rules, int localPlayerIndex)
    {
        this.manager = manager;
        Rules = rules;
        LocalPlayerIndex = localPlayerIndex;
        catalog = rules.CreateTiles();
    }

    public int GetHandCount(int playerIndex)
    {
        return handCounts[playerIndex];
    }

    public int GetScore(int playerIndex)
    {
        return scores[playerIndex];
    }

    public void Play(int tileId, BoardEnd end, bool flipped)
    {
        manager.RequestPlay(tileId, end, flipped);
    }

    public void Meditate()
    {
        manager.RequestMeditate();
    }

    public void Pass()
    {
        manager.RequestPass();
    }

    public void Continue()
    {
        manager.RequestNextRound();
    }

    public void ApplyRoundStarted(int roundNumber)
    {
        Board = new Board();
        hand.Clear();
        RoundNumber = roundNumber;
        RoundStarted?.Invoke();
    }

    public void ApplyHand(int[] tileIds)
    {
        hand.Clear();
        foreach (int tileId in tileIds)
        {
            hand.Add(FindTile(tileId));
        }
    }

    public void ApplyState(int currentPlayerIndex, int poolCount, int[] newHandCounts, int[] newScores)
    {
        CurrentPlayerIndex = currentPlayerIndex;
        PoolCount = poolCount;
        handCounts = newHandCounts;
        scores = newScores;
    }

    public void ApplyPermissions(bool newCanMeditate, bool newCanPass, bool isOver)
    {
        canMeditate = newCanMeditate;
        canPass = newCanPass;
        IsOver = isOver;
    }

    public void ApplyTilePlayed(int playerIndex, int tileId, BoardEnd end, bool flipped)
    {
        Board.Place(FindTile(tileId), end, flipped);
        TilePlayed?.Invoke(playerIndex);
    }

    public void NotifyTurnStarted(int playerIndex)
    {
        TurnStarted?.Invoke(playerIndex);
    }

    public void NotifyTileDrawn(int playerIndex)
    {
        TileDrawn?.Invoke(playerIndex);
    }

    public void NotifyTurnPassed(int playerIndex)
    {
        TurnPassed?.Invoke(playerIndex);
    }

    public void NotifyMoveRejected(MoveResult result)
    {
        MoveRejected?.Invoke(result);
    }

    public void NotifyRoundEnded(RoundResult result)
    {
        RoundEnded?.Invoke(result);
    }

    Tile FindTile(int tileId)
    {
        return catalog.Find(tile => tile.Id == tileId);
    }
}
