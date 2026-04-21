using UnityEngine;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using NaughtyAttributes;

public class GameManager : MonoBehaviourPunCallbacks
{
    public static GameManager Instance;
    public GameConfig gameConfig;
    public Dictionary dictionary;
    [Header("Settings")]
    [SerializeField] private int totalRounds = 4;

    [Header("Runtime")]
    public List<Player> players = new List<Player>();
    public int currentRound = 0;
    public Player drawerPlayer;
    public Player guesserPlayer;
    public string currentWord;
    private bool gameStarted = false;
    
    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        PhotonNetwork.IsMessageQueueRunning = true; 
        PhotonNetwork.AutomaticallySyncScene = true;
        WindowsManager.Get().GetWindow<GameplayWindow>().ShowWaitingForPlayer(true);
        TryStartGame();
        //if (PhotonNetwork.IsMasterClient)
        //{
        //    SetupPlayers();
        //    StartNextRound();
        //}
    }

    private void TryStartGame()
    {
        if (gameStarted) return;

        if (PhotonNetwork.CurrentRoom.PlayerCount < 2)
        {
            Debug.Log("Waiting for second player...");
            return;
        }

        gameStarted = true;
        WindowsManager.Get().GetWindow<GameplayWindow>().ShowWaitingForPlayer(false);
        if (PhotonNetwork.IsMasterClient)
        {
            SetupPlayers();
            StartNextRound();
        }
    }

    private void SetupPlayers()
    {
        players.Clear();
        foreach (KeyValuePair<int, Player> playerKeyValue in PhotonNetwork.CurrentRoom.Players)
        {
            players.Add(playerKeyValue.Value);
        }

        if (players.Count != 2)
        {
            Debug.LogWarning("GameManager: Expected 2 players, but got " + players.Count);
        }
    }

    [Button("Assign Turn")]
    public void AssignTurnRoles()
    {
        if (players.Count < 2)
        {
            Debug.LogError("Cannot assign turns. Not enough players.");
            return;
        }

        if (currentRound % 2 == 1)
        {
            drawerPlayer = players[0];
            guesserPlayer = players[1];
        }
        else
        {
            drawerPlayer = players[1];
            guesserPlayer = players[0];
        }
    }

    [PunRPC]
    void RPC_SetDrawerRoundData(int round, int drawerActorNumber, string realWord)
    {
        currentRound = round;
        currentWord = realWord;
        drawerPlayer = PhotonNetwork.CurrentRoom.GetPlayer(drawerActorNumber);

        //UIManager.Instance.ShowDrawerWord(realWord);
        //UIManager.Instance.ShowDrawingUI(true);
    }

    [PunRPC]
    void RPC_SetGuesserRoundData(int round, int drawerActorNumber, string maskedWord)
    {
        currentRound = round;
        currentWord = "";
        drawerPlayer = PhotonNetwork.CurrentRoom.GetPlayer(drawerActorNumber);

        //UIManager.Instance.ShowMaskedWord(maskedWord);
        //UIManager.Instance.ShowDrawingUI(false);
    }

    [PunRPC]
    void RPC_SetPublicRoundData(int round, int drawerActorNumber)
    {
        currentRound = round;
        drawerPlayer = PhotonNetwork.CurrentRoom.GetPlayer(drawerActorNumber);
        //GameplayWindow.UpdateRoundText?.Invoke(round, drawerActorNumber);
    }

    //[PunRPC]
    //private void RPC_SetRoundData(int roundIndex, int drawerActorNumber, string word)
    //{
    //    currentRound = roundIndex;
    //    currentWord = word;

    //    drawerPlayer = GetPlayerByActorNumber(drawerActorNumber);
    //    guesserPlayer = GetOtherPlayer(drawerPlayer);

    //    Debug.Log($"Round {currentRound} | Drawer: {drawerPlayer.NickName} | Word: {currentWord}");
    //}

    private Player GetPlayerByActorNumber(int actorNumber)
    {
        foreach (Player p in players)
        {
            if (p.ActorNumber == actorNumber) return p;
        }
        return null;
    }

    private Player GetOtherPlayer(Player p)
    {
        return players[0] == p ? players[1] : players[0];
    }

    public void StartNextRound()
    {
        if (!PhotonNetwork.IsMasterClient) return;

        currentRound++;
        if (currentRound > totalRounds)
        {
            EndGame();
            return;
        }


        DrawingController.Instance?.ClearBoardNetworked();
        //Player drawer;
        //Player guesser;
        if (currentRound % 2 == 1)
        {
            drawerPlayer = players[0];
            guesserPlayer = players[1];
        }
        else
        {
            drawerPlayer = players[1];
            guesserPlayer = players[0];
        }

        string word = dictionary.GetRandomWord(); 
        string maskedWord = dictionary.GenerateMaskedWord(word);
        photonView.RPC(nameof(RPC_SetDrawerRoundData),
        drawerPlayer,
        currentRound,
        drawerPlayer.ActorNumber,
        word);

        photonView.RPC(nameof(RPC_SetGuesserRoundData),
            guesserPlayer,
            currentRound,
            drawerPlayer.ActorNumber,
            maskedWord);

        photonView.RPC(nameof(RPC_SetPublicRoundData),
        RpcTarget.All,
        currentRound,
        drawerPlayer.ActorNumber);
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        TryStartGame();
    }

    private void EndGame()
    {
        Debug.Log("Game Over!");
    }
}
