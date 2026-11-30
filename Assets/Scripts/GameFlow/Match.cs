using System;
using System.Collections.Generic;

public class Match
{
    public const int PlayerCount = 2;
    const int PassesToBlock = 2;

    readonly Random random = new Random();
    readonly Player[] players = { new Player(), new Player() };
    readonly List<Tile> pool = new List<Tile>();
    MatchState state = new BetweenRoundsState();
    int startingPlayerIndex;
    int blockedPasses;

    public IRuleSet Rules { get; }
    public Board Board { get; private set; } = new Board();
    public int PoolCount => pool.Count;
    public int CurrentPlayerIndex { get; private set; }
    public int RoundNumber { get; private set; }
    public bool IsRoundActive => state.IsRoundActive;
    public bool IsOver => state.IsMatchOver;
    public bool CanMeditate => state.CanMeditate(this);
    public bool CanPass => state.CanPass(this);

    public event Action<int> TurnStarted;
    public event Action<int> TilePlayed;
    public event Action<int> TileDrawn;
    public event Action<int> TurnPassed;
    public event Action<MoveResult> MoveRejected;
    public event Action<RoundResult> RoundEnded;

    public Match(IRuleSet rules)
    {
        Rules = rules;
    }

    public Player GetPlayer(int playerIndex)
    {
        return players[playerIndex];
    }

    public MoveResult StartRound()
    {
        return state.StartRound(this);
    }

    public MoveResult Execute(IGameCommand command)
    {
        bool isOtherPlayersTurn = IsRoundActive && command.PlayerIndex != CurrentPlayerIndex;
        MoveResult result = isOtherPlayersTurn ? MoveResult.Fail(MoveError.NotYourTurn) : command.Execute(this);
        if (!result.IsSuccess)
        {
            MoveRejected?.Invoke(result);
        }
        return result;
    }

    internal MoveResult Play(int tileId, BoardEnd end, bool flipped)
    {
        return state.Play(this, tileId, end, flipped);
    }

    internal MoveResult Meditate()
    {
        return state.Meditate(this);
    }

    internal MoveResult Pass()
    {
        return state.Pass(this);
    }

    internal void ChangeState(MatchState newState)
    {
        state = newState;
    }

    internal void DealRound()
    {
        Board = new Board();
        ShufflePool();
        DealHands();
        RoundNumber++;
        blockedPasses = 0;
        StartTurn(startingPlayerIndex);
    }

    internal MoveResult PlaceTile(int tileId, BoardEnd end, bool flipped)
    {
        Player player = players[CurrentPlayerIndex];
        Tile tile = player.FindTile(tileId);
        if (tile == null)
        {
            return MoveResult.Fail(MoveError.TileNotInHand);
        }
        MoveResult result = CheckConnection(tile, end, flipped);
        if (result.IsSuccess)
        {
            CommitTile(player, tile, end, flipped);
        }
        return result;
    }

    internal void DrawTile()
    {
        players[CurrentPlayerIndex].Hand.Add(TakeFromPool());
        TileDrawn?.Invoke(CurrentPlayerIndex);
    }

    internal void PassTurn()
    {
        blockedPasses = PoolCount == 0 ? blockedPasses + 1 : 0;
        TurnPassed?.Invoke(CurrentPlayerIndex);
        if (blockedPasses == PassesToBlock)
        {
            FinishRound(GetBlockedWinner(), true);
            return;
        }
        StartTurn(GetOpponent(CurrentPlayerIndex));
    }

    void ShufflePool()
    {
        pool.Clear();
        pool.AddRange(Rules.CreateTiles());
        for (int i = pool.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            Tile temp = pool[i];
            pool[i] = pool[j];
            pool[j] = temp;
        }
    }

    void DealHands()
    {
        foreach (Player player in players)
        {
            player.Hand.Clear();
            for (int i = 0; i < Rules.HandSize; i++)
            {
                player.Hand.Add(TakeFromPool());
            }
        }
    }

    Tile TakeFromPool()
    {
        Tile tile = pool[pool.Count - 1];
        pool.RemoveAt(pool.Count - 1);
        return tile;
    }

    void StartTurn(int playerIndex)
    {
        CurrentPlayerIndex = playerIndex;
        ChangeState(new TurnStartState());
        TurnStarted?.Invoke(playerIndex);
    }

    MoveResult CheckConnection(Tile tile, BoardEnd end, bool flipped)
    {
        if (Board.IsEmpty)
        {
            return MoveResult.Success;
        }
        Domain attacking = tile.GetConnectingSide(flipped);
        Domain exposed = Board.GetExposedDomain(end);
        return Rules.Beats(attacking, exposed)
            ? MoveResult.Success
            : MoveResult.DoesNotBeat(attacking, exposed);
    }

    void CommitTile(Player player, Tile tile, BoardEnd end, bool flipped)
    {
        player.Hand.Remove(tile);
        Board.Place(tile, end, flipped);
        blockedPasses = 0;
        TilePlayed?.Invoke(CurrentPlayerIndex);
        if (player.Hand.Count == 0)
        {
            FinishRound(CurrentPlayerIndex, false);
            return;
        }
        StartTurn(GetOpponent(CurrentPlayerIndex));
    }

    int GetBlockedWinner()
    {
        int difference = players[0].Hand.Count - players[1].Hand.Count;
        if (difference == 0)
        {
            return RoundResult.NoWinner;
        }
        return difference < 0 ? 0 : 1;
    }

    void FinishRound(int winnerIndex, bool isBlocked)
    {
        RoundResult result = ScoreRound(winnerIndex, isBlocked);
        bool isMatchWon = !result.IsDraw && players[winnerIndex].Score >= Rules.TargetScore;
        startingPlayerIndex = result.IsDraw ? GetOpponent(startingPlayerIndex) : winnerIndex;
        ChangeState(isMatchWon ? new MatchOverState() : new BetweenRoundsState());
        RoundEnded?.Invoke(result);
    }

    RoundResult ScoreRound(int winnerIndex, bool isBlocked)
    {
        if (winnerIndex == RoundResult.NoWinner)
        {
            return new RoundResult(winnerIndex, 0, isBlocked);
        }
        int points = players[GetOpponent(winnerIndex)].Hand.Count - players[winnerIndex].Hand.Count;
        players[winnerIndex].AddPoints(points);
        return new RoundResult(winnerIndex, points, isBlocked);
    }

    static int GetOpponent(int playerIndex)
    {
        return PlayerCount - 1 - playerIndex;
    }
}
