using System;
using System.Linq;

public static class PigLatin
{
    private static readonly char[] Vowels = { 'a', 'e', 'i', 'o', 'u' };

    public static string Translate(string word)
    {
        return string.Join(" ", word.Split(' ').Select(TranslateWord));
    }

    private static string TranslateWord(string word)
    {
        if (string.IsNullOrEmpty(word))
            return word;

        // Правило 1: починається з голосної або "xr" чи "yt"
        if (IsVowel(word[0]) || word.StartsWith("xr") || word.StartsWith("yt"))
            return word + "ay";

        int splitIndex = 0;

        while (splitIndex < word.Length)
        {
            char current = word[splitIndex];

            // Правило 4: одна або кілька приголосних, після яких іде 'y'
            if (splitIndex > 0 && current == 'y')
                break;

            // Правило 2: досягли першої голосної
            if (IsVowel(current))
                break;

            // Правило 3: нуль або більше приголосних, після яких іде "qu"
            if (current == 'q' && splitIndex + 1 < word.Length && word[splitIndex + 1] == 'u')
            {
                splitIndex += 2;
                break;
            }

            splitIndex++;
        }

        return word.Substring(splitIndex) + word.Substring(0, splitIndex) + "ay";
    }

    private static bool IsVowel(char c) => Vowels.Contains(c);
}