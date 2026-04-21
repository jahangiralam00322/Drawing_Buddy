using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LobbyWindow : BaseWindow
{
    public TMP_InputField createInput;
    public TMP_InputField joinInput;

    public void CreateRoom()
    {
        NetworkManager.CreateWithName?.Invoke(createInput.text);
    }

    public void JoinRoom()
    {
        NetworkManager.JoinWithName?.Invoke(joinInput.text);
    }
}
