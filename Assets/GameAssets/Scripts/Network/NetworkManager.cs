using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.Events;

public class NetworkManager : MonoBehaviourPunCallbacks
{
    public static UnityAction<string> CreateWithName;
    public static UnityAction<string> JoinWithName;
    [SerializeField] private string gameVersion = "0.1";
    public byte maxPlayers = 2;
    const string GAMESCENE_NAME = "Game";

    public override void OnEnable()
    {
        base.OnEnable();
        CreateWithName += CreateRoom;
        JoinWithName += JoinRoom;
        AuthManager.LoginSuccessful += LoginSuccessful;
    }

    public override void OnDisable()
    {
        base.OnDisable();
        CreateWithName -= CreateRoom;
        JoinWithName -= JoinRoom;
        AuthManager.LoginSuccessful -= LoginSuccessful;
    }

    private void Start()
    {
        PhotonNetwork.AutomaticallySyncScene = true;
    }

    public void LoginSuccessful()
    {
        ConnectToPhoton();
    }

    private void ConnectToPhoton()
    {
        if (!PhotonNetwork.IsConnected)
        {
            PhotonNetwork.GameVersion = gameVersion;
            PhotonNetwork.ConnectUsingSettings();
        }
        else
        {
            WindowsManager.Get().GetWindow<LobbyWindow>().Show();
        }
    }

    #region Photon Callbacks
    public override void OnConnectedToMaster()
    {
        Debug.Log("Connected to Master");
        WindowsManager.Get().Show<LobbyWindow>();
        PhotonNetwork.JoinLobby();
    }
    public override void OnDisconnected(DisconnectCause cause)
    {
        Debug.LogWarning("Disconnected: " + cause);
        WindowsManager.Get().Show<LoadingWindow>();
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("[NetworkManager] Joined Room: " + PhotonNetwork.CurrentRoom.Name);
        if (PhotonNetwork.IsMasterClient)
        {
            PhotonNetwork.IsMessageQueueRunning = false;
            PhotonNetwork.LoadLevel(GAMESCENE_NAME);
        }
    }
    #endregion


    #region Public API for UI
    public void CreateRoom(string roomName)
    {
        if (!PhotonNetwork.IsConnected)
        {
            Debug.LogWarning("Cannot create room – not connected to Photon.");
            return;
        }

        if (string.IsNullOrEmpty(roomName))
        {
            roomName = "Room_" + Random.Range(1000, 9999);
        }

        RoomOptions roomOptions = new RoomOptions
        {
            MaxPlayers = maxPlayers
        };

        Debug.Log("Creating room: " + roomName);
        PhotonNetwork.CreateRoom(roomName, roomOptions);
    }
    public void JoinRoom(string roomName)
    {
        if (!PhotonNetwork.IsConnected)
        {
            Debug.LogWarning("Cannot join room – not connected to Photon.");
            return;
        }

        if (string.IsNullOrEmpty(roomName))
        {
            Debug.LogWarning("JoinRoom called with empty room name.");
            return;
        }

        Debug.Log("[NetworkManager] Joining room: " + roomName);
        PhotonNetwork.JoinRoom(roomName);
    }

    #endregion

}
