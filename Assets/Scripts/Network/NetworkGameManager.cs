using System;
using Photon.Pun;
using UnityEngine;
using PhotonPlayer = Photon.Realtime.Player;

[RequireComponent(typeof(PhotonView))]
public class NetworkGameManager : MonoBehaviourPun
{
    const int HostIndex = 0;
    const int GuestIndex = 1;

    Match match;
    PlayTileCommand pendingPlay;
    PhotonPlayer guest;
    NetworkSession session;
    int targetScore;

    public event Action<IGameSession> SessionStarted;

    bool IsNetworked => PhotonNetwork.InRoom && photonView.ViewID != 0;
    bool IsHost => IsNetworked && PhotonNetwork.IsMasterClient;

    public void StartMatch(PhotonPlayer rival, int matchTargetScore)
    {
        if (!IsHost)
        {
            return;
        }
        guest = rival;
        targetScore = matchTargetScore;
        photonView.RPC(nameof(RpcStartMatch), RpcTarget.All, targetScore);
        CreateMatch();
        StartRound();
    }

    public void StopMatch()
    {
        match = null;
        guest = null;
        session = null;
    }

    public void RequestPlay(int tileId, BoardEnd end, bool flipped)
    {
        if (IsNetworked)
        {
            photonView.RPC(nameof(RpcRequestPlay), RpcTarget.MasterClient, tileId, (int)end, flipped);
        }
    }

    public void RequestMeditate()
    {
        if (IsNetworked)
        {
            photonView.RPC(nameof(RpcRequestMeditate), RpcTarget.MasterClient);
        }
    }

    public void RequestPass()
    {
        if (IsNetworked)
        {
            photonView.RPC(nameof(RpcRequestPass), RpcTarget.MasterClient);
        }
    }

    public void RequestNextRound()
    {
        if (IsNetworked)
        {
            photonView.RPC(nameof(RpcRequestNextRound), RpcTarget.MasterClient);
        }
    }

    [PunRPC]
    void RpcRequestPlay(int tileId, int end, bool flipped, PhotonMessageInfo info)
    {
        if (TryGetPlayerIndex(info.Sender, out int playerIndex))
        {
            pendingPlay = new PlayTileCommand(playerIndex, tileId, (BoardEnd)end, flipped);
            Execute(pendingPlay, info.Sender);
        }
    }

    [PunRPC]
    void RpcRequestMeditate(PhotonMessageInfo info)
    {
        if (TryGetPlayerIndex(info.Sender, out int playerIndex))
        {
            Execute(new MeditateCommand(playerIndex), info.Sender);
        }
    }

    [PunRPC]
    void RpcRequestPass(PhotonMessageInfo info)
    {
        if (TryGetPlayerIndex(info.Sender, out int playerIndex))
        {
            Execute(new PassCommand(playerIndex), info.Sender);
        }
    }

    [PunRPC]
    void RpcRequestNextRound(PhotonMessageInfo info)
    {
        if (!TryGetPlayerIndex(info.Sender, out _) || match.IsRoundActive)
        {
            return;
        }
        if (match.IsOver)
        {
            CreateMatch();
        }
        StartRound();
    }

    [PunRPC]
    void RpcStartMatch(int matchTargetScore)
    {
        int localIndex = PhotonNetwork.IsMasterClient ? HostIndex : GuestIndex;
        session = new NetworkSession(this, new DominomancyRules(matchTargetScore), localIndex);
        SessionStarted?.Invoke(session);
    }

    [PunRPC]
    void RpcRoundStarted(int roundNumber)
    {
        session?.ApplyRoundStarted(roundNumber);
    }

    [PunRPC]
    void RpcReceiveHand(int[] tileIds)
    {
        session?.ApplyHand(tileIds);
    }

    [PunRPC]
    void RpcPublicState(int currentPlayerIndex, int poolCount, int[] handCounts, int[] scores)
    {
        session?.ApplyState(currentPlayerIndex, poolCount, handCounts, scores);
    }

    [PunRPC]
    void RpcTurnPermissions(bool canMeditate, bool canPass, bool isOver)
    {
        session?.ApplyPermissions(canMeditate, canPass, isOver);
    }

    [PunRPC]
    void RpcTilePlayed(int playerIndex, int tileId, int end, bool flipped)
    {
        session?.ApplyTilePlayed(playerIndex, tileId, (BoardEnd)end, flipped);
    }

    [PunRPC]
    void RpcTurnStarted(int playerIndex)
    {
        session?.NotifyTurnStarted(playerIndex);
    }

    [PunRPC]
    void RpcTileDrawn(int playerIndex)
    {
        session?.NotifyTileDrawn(playerIndex);
    }

    [PunRPC]
    void RpcTurnPassed(int playerIndex)
    {
        session?.NotifyTurnPassed(playerIndex);
    }

    [PunRPC]
    void RpcMoveRejected(int error, int attackingDomain, int exposedDomain)
    {
        MoveResult result = (MoveError)error == MoveError.DoesNotBeat
            ? MoveResult.DoesNotBeat((Domain)attackingDomain, (Domain)exposedDomain)
            : MoveResult.Fail((MoveError)error);
        session?.NotifyMoveRejected(result);
    }

    [PunRPC]
    void RpcRoundEnded(int winnerIndex, int points, bool isBlocked)
    {
        session?.NotifyRoundEnded(new RoundResult(winnerIndex, points, isBlocked));
    }

    bool TryGetPlayerIndex(PhotonPlayer sender, out int playerIndex)
    {
        playerIndex = sender.IsMasterClient ? HostIndex : GuestIndex;
        return IsHost && match != null && (sender.IsMasterClient || sender.ActorNumber == guest.ActorNumber);
    }

    void Execute(IGameCommand command, PhotonPlayer requester)
    {
        MoveResult result = match.Execute(command);
        if (!result.IsSuccess)
        {
            photonView.RPC(nameof(RpcMoveRejected), requester,
                (int)result.Error, (int)result.AttackingDomain, (int)result.ExposedDomain);
        }
    }

    void CreateMatch()
    {
        match = new Match(new DominomancyRules(targetScore));
        match.TurnStarted += OnTurnStarted;
        match.TilePlayed += OnTilePlayed;
        match.TileDrawn += OnTileDrawn;
        match.TurnPassed += OnTurnPassed;
        match.RoundEnded += OnRoundEnded;
    }

    void StartRound()
    {
        photonView.RPC(nameof(RpcRoundStarted), RpcTarget.All, match.RoundNumber + 1);
        match.StartRound();
    }

    void OnTurnStarted(int playerIndex)
    {
        SendState();
        photonView.RPC(nameof(RpcTurnStarted), RpcTarget.All, playerIndex);
    }

    void OnTilePlayed(int playerIndex)
    {
        photonView.RPC(nameof(RpcTilePlayed), RpcTarget.All,
            playerIndex, pendingPlay.TileId, (int)pendingPlay.End, pendingPlay.Flipped);
    }

    void OnTileDrawn(int playerIndex)
    {
        SendState();
        photonView.RPC(nameof(RpcTileDrawn), RpcTarget.All, playerIndex);
    }

    void OnTurnPassed(int playerIndex)
    {
        photonView.RPC(nameof(RpcTurnPassed), RpcTarget.All, playerIndex);
    }

    void OnRoundEnded(RoundResult result)
    {
        SendState();
        photonView.RPC(nameof(RpcRoundEnded), RpcTarget.All, result.WinnerIndex, result.Points, result.IsBlocked);
    }

    void SendState()
    {
        Player host = match.GetPlayer(HostIndex);
        Player rival = match.GetPlayer(GuestIndex);
        SendHand(host, PhotonNetwork.LocalPlayer);
        SendHand(rival, guest);
        photonView.RPC(nameof(RpcPublicState), RpcTarget.All, match.CurrentPlayerIndex, match.PoolCount,
            new[] { host.Hand.Count, rival.Hand.Count }, new[] { host.Score, rival.Score });
        photonView.RPC(nameof(RpcTurnPermissions), RpcTarget.All, match.CanMeditate, match.CanPass, match.IsOver);
    }

    void SendHand(Player player, PhotonPlayer owner)
    {
        int[] tileIds = new int[player.Hand.Count];
        for (int i = 0; i < tileIds.Length; i++)
        {
            tileIds[i] = player.Hand[i].Id;
        }
        photonView.RPC(nameof(RpcReceiveHand), owner, tileIds);
    }
}
