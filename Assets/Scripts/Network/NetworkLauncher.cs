using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI;
using PhotonPlayer = Photon.Realtime.Player;

public class NetworkLauncher : MonoBehaviourPunCallbacks
{
    [SerializeField] string gameVersion = "0.1";
    [SerializeField] byte maxPlayers = 2;
    [SerializeField] string region = "us";
    [SerializeField] ConnectionMenuView menu;
    [SerializeField] GameController gameController;
    [SerializeField] NetworkGameManager gameManager;
    [SerializeField] Button leaveButton;

    bool isOnline;

    public override void OnEnable()
    {
        base.OnEnable();
        menu.SearchClicked += SearchMatch;
        menu.CancelClicked += LeaveToMenu;
        leaveButton.onClick.AddListener(LeaveToMenu);
        gameManager.SessionStarted += OnSessionStarted;
    }

    public override void OnDisable()
    {
        base.OnDisable();
        menu.SearchClicked -= SearchMatch;
        menu.CancelClicked -= LeaveToMenu;
        leaveButton.onClick.RemoveListener(LeaveToMenu);
        gameManager.SessionStarted -= OnSessionStarted;
    }

    void Start()
    {
        menu.ShowIdle(string.Empty);
    }

    public void SearchMatch()
    {
        if (string.IsNullOrEmpty(PhotonNetwork.PhotonServerSettings.AppSettings.AppIdRealtime))
        {
            menu.ShowIdle(GameTexts.MissingAppId);
            return;
        }
        isOnline = true;
        menu.ShowSearching(GameTexts.Connecting);
        if (PhotonNetwork.IsConnectedAndReady && !PhotonNetwork.InRoom)
        {
            JoinRoom();
        }
        else if (!PhotonNetwork.IsConnected)
        {
            Connect();
        }
    }

    public void LeaveToMenu()
    {
        ReturnToMenu(string.Empty);
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log($"Conectado (región: {PhotonNetwork.CloudRegion}). Buscando sala...");
        if (isOnline)
        {
            JoinRoom();
        }
    }

    public override void OnJoinedRoom()
    {
        if (!isOnline)
        {
            LeaveRoom();
            return;
        }
        Debug.Log($"Entré a la sala '{PhotonNetwork.CurrentRoom.Name}'. Jugadores: {PhotonNetwork.CurrentRoom.PlayerCount}");
        menu.ShowSearching(GameTexts.WaitingRival);
        TryStartMatch();
    }

    public override void OnPlayerEnteredRoom(PhotonPlayer newPlayer)
    {
        TryStartMatch();
    }

    public override void OnPlayerLeftRoom(PhotonPlayer otherPlayer)
    {
        if (isOnline)
        {
            ReturnToMenu(GameTexts.RivalLeft);
        }
    }

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        ReturnToMenu(GameTexts.JoinFailed(message));
    }

    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        ReturnToMenu(GameTexts.JoinFailed(message));
    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        Debug.LogWarning($"Desconectado de Photon: {cause}");
        if (isOnline)
        {
            ReturnToMenu(GameTexts.Disconnected(cause.ToString()));
        }
    }

    void Connect()
    {
        PhotonNetwork.PhotonServerSettings.AppSettings.FixedRegion = region;
        if (!PhotonNetwork.ConnectUsingSettings())
        {
            ReturnToMenu(GameTexts.ConnectionFailed);
            return;
        }
        PhotonNetwork.GameVersion = gameVersion;
    }

    void JoinRoom()
    {
        PhotonNetwork.JoinRandomOrCreateRoom(roomOptions: new RoomOptions { MaxPlayers = maxPlayers });
    }

    void TryStartMatch()
    {
        if (!isOnline || !PhotonNetwork.IsMasterClient || PhotonNetwork.CurrentRoom.PlayerCount != maxPlayers)
        {
            return;
        }
        PhotonNetwork.CurrentRoom.IsOpen = false;
        gameManager.StartMatch(PhotonNetwork.PlayerListOthers[0], gameController.TargetScore);
    }

    void OnSessionStarted(IGameSession session)
    {
        menu.Hide();
        gameController.BeginSession(session);
    }

    void ReturnToMenu(string message)
    {
        isOnline = false;
        gameManager.StopMatch();
        LeaveRoom();
        gameController.EndSession();
        menu.ShowIdle(message);
    }

    static void LeaveRoom()
    {
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
        }
    }
}
