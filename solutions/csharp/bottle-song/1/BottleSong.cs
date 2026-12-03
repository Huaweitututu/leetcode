using System;
using System.Collections.Generic;

public static class BottleSong
{
    private static readonly string[] Numbers =
    {
        "no", "one", "two", "three", "four", "five",
        "six", "seven", "eight", "nine", "ten"
    };

    public static IEnumerable<string> Recite(int startBottles, int takeDown)
    {
        var lines = new List<string>();

        for (int i = 0; i < takeDown; i++)
        {
            if (i > 0)
            {
                lines.Add(string.Empty);
            }

            int current = startBottles - i;
            lines.AddRange(BuildVerse(current));
        }

        return lines;
    }

    private static IEnumerable<string> BuildVerse(int count)
    {
        string currentWord = Capitalize(Numbers[count]);
        string currentBottle = count == 1 ? "bottle" : "bottles";

        int nextCount = count - 1;
        string nextWord = Numbers[nextCount];
        string nextBottle = nextCount == 1 ? "bottle" : "bottles";

        return new[]
        {
            $"{currentWord} green {currentBottle} hanging on the wall,",
            $"{currentWord} green {currentBottle} hanging on the wall,",
            "And if one green bottle should accidentally fall,",
            $"There'll be {nextWord} green {nextBottle} hanging on the wall."
        };
    }

    private static string Capitalize(string word) =>
        char.ToUpperInvariant(word[0]) + word.Substring(1);
}