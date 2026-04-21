using Photon.Pun;
using TMPro;
using UnityEngine;

public class RoleUI : MonoBehaviour
{
    [SerializeField] private TMP_Text roleText;
    [SerializeField] private TMP_Text wordText;

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.drawerPlayer == null)
        {
            roleText.text = "Waiting for game...";
            wordText.text = "";
            return;
        }

        bool isDrawer = GameManager.Instance.drawerPlayer == PhotonNetwork.LocalPlayer;

        roleText.text = isDrawer ? "You are DRAWING" : "You are GUESSING";

        if (isDrawer)
        {
            wordText.text = "Word: " + GameManager.Instance.currentWord;
        }
        else
        {
            string w = GameManager.Instance.currentWord;
            string blanks = new string('_', w.Length);
            wordText.text = "Word: " + blanks;
        }
    }
}
