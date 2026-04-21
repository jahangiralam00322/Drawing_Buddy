using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class SignInWindow : BaseWindow
{
    public static UnityAction<string, string> LoginRequest;
    public static UnityAction<string, string> RegisterRequest;
    public static UnityAction<bool, string> ShowMessage;
    public TMP_InputField emailField;
    public TMP_InputField passwordField;
    public TextMeshProUGUI message;

    [Header("Buttons")]
    public Button loginBtn;
    public Button registerBtn;

    public override void Show()
    {
        base.Show();
        print("Showing SignIn");
        ShowMessage += ShowLoginMessage;
    }

    public override void Hide()
    {
        base.Hide();
        ShowMessage -= ShowLoginMessage;
    }

    public void Test()
    {
        Debug.Log("Test");
    }

    public void TryLogin()
    {
        string email = emailField.text;
        string password = passwordField.text;
        loginBtn.interactable = false;
        registerBtn.interactable = false;
        LoginRequest?.Invoke(email, password);
    }

    public void TryRegister()
    {
        string email = emailField.text;
        string password = passwordField.text;
        loginBtn.interactable = false;
        registerBtn.interactable = false;
        RegisterRequest?.Invoke(email, password);
    }

    void ShowLoginMessage(bool error, string msg)
    {
        message.text = msg;
        if (error)
        {
            loginBtn.interactable = true;
            registerBtn.interactable = true;
        }
    }
}
