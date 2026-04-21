using System;
using System.Collections;
using System.Text;
using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Dataset/GameConfig", order = -1)]
public class GameConfig : ScriptableObject
{

    [Header("Stroke Settings")]
    public float lineSmoothness = 0.01f;
    public float sendRate = 0.03f;

    [Header("Current Game")]
    private int[] playerScores = new int[2];
    private bool roundActive;

    public string GetRandomUsername()
    {
        const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        const string numbers = "0123456789";
        var usernameBuilder = new StringBuilder(6);
        for (int i = 0; i < 3; i++)
        {
            int index = UnityEngine.Random.Range(0, letters.Length);
            usernameBuilder.Append(letters[index]);
        }
        for (int i = 0; i < 3; i++)
        {
            int index = UnityEngine.Random.Range(0, numbers.Length);
            usernameBuilder.Append(numbers[index]);
        }
        return usernameBuilder.ToString();
    }

    public static void ManualDelay(MonoBehaviour mono, float delay, Action action)
    {
        mono.StartCoroutine(ManualDelayOnMono(delay, action));
    }

    static IEnumerator ManualDelayOnMono(float delay, Action action)
    {
        yield return new WaitForSeconds(delay);
        action?.Invoke();
    }
}
