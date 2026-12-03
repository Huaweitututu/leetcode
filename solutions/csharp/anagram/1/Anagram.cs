using System;
using System.Linq;

public class Anagram
{
    private readonly string _baseWord;
    private readonly string _sortedBaseWord;

    public Anagram(string baseWord)
    {
        _baseWord = baseWord;
        _sortedBaseWord = SortLetters(baseWord);
    }

    public string[] FindAnagrams(string[] potentialMatches)
    {
        return potentialMatches
            .Where(IsAnagram)
            .ToArray();
    }

    private bool IsAnagram(string candidate)
    {
        if (candidate.Length != _baseWord.Length ||
            string.Equals(candidate, _baseWord, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return SortLetters(candidate) == _sortedBaseWord;
    }

    private static string SortLetters(string word)
    {
        return new string(word
            .ToLowerInvariant()
            .OrderBy(c => c)
            .ToArray());
    }
}