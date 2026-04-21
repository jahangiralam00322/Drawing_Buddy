using UnityEngine;

public class GameplayWindow : BaseWindow
{
    public GameObject waitingForPlayer;

    public void ShowWaitingForPlayer(bool state)
    {
        waitingForPlayer.SetActive(state);
    }
}
