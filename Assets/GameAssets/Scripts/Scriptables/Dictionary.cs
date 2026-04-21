using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="Dictionary", menuName ="Dataset/Dictionary", order =-1)]
public class Dictionary : ScriptableObject
{
    public List<string> allWords = new();

    public string GetRandomWord()
    {
        if (allWords.Count == 0) return "word";
        int index = Random.Range(0, allWords.Count);
        return allWords[index];
    }
    public string GenerateMaskedWord(string word)
    {
        char[] mask = new char[word.Length];

        for (int i = 0; i < word.Length; i++)
        {
            if (word[i] == ' ')
                mask[i] = ' ';
            else
                mask[i] = '_';
        }

        return new string(mask);
    }

}
