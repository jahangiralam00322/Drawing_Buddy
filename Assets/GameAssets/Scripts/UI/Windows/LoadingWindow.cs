using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;

public class LoadingWindow : BaseWindow
{
    public TextMeshProUGUI loadingText;
    public float animationSpeed = 0.1f;
    
    const string BASE_TEXT = "Loading";
    int dotCount = 3;
    StringBuilder stringBuilder;

    public override void Show()
    {
        base.Show();
        stringBuilder = new StringBuilder(BASE_TEXT, BASE_TEXT.Length + 3);
        StartCoroutine(AnimateDots());
        AuthManager.FirebaseAuthEvent += ShowSignin;
    }

    public override void Hide()
    {
        base.Hide();
        //print("Unsubscribing to fb");
        AuthManager.FirebaseAuthEvent -= ShowSignin;
    }

    IEnumerator AnimateDots()
    {
        while (true)
        {
            stringBuilder.Clear();
            stringBuilder.Append(BASE_TEXT);
            for (int i = 0; i < dotCount; i++)
            {
                stringBuilder.Append('.');
            }
            loadingText.text = stringBuilder.ToString();
            yield return new WaitForSeconds(animationSpeed);
        }
    }

    void ShowSignin()
    {
        print("Showing signin");
        WindowsManager.Get().Show<SignInWindow>();
    }
}
