using System;

public static class ResistorColorDuo
{
    private static readonly string[] AllColors =
    {
        "black", "brown", "red", "orange", "yellow",
        "green", "blue", "violet", "grey", "white"
    };

    public static int Value(string[] colors)
    {
        int firstDigit = Array.IndexOf(AllColors, colors[0].ToLowerInvariant());
        int secondDigit = Array.IndexOf(AllColors, colors[1].ToLowerInvariant());
        return firstDigit * 10 + secondDigit;
    }
}