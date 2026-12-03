using System;
using System.Collections.Generic;
using System.Linq;

public static class Transpose
{
    public static string String(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        string[] lines = input.Split('\n');
        int maxLength = lines.Max(line => line.Length);
        var transposedLines = new List<string>(maxLength);

        for (int col = 0; col < maxLength; col++)
        {
            int lastRowWithChar = -1;
            for (int row = lines.Length - 1; row >= 0; row--)
            {
                if (col < lines[row].Length)
                {
                    lastRowWithChar = row;
                    break;
                }
            }

            char[] buffer = new char[lastRowWithChar + 1];
            for (int row = 0; row <= lastRowWithChar; row++)
            {
                buffer[row] = col < lines[row].Length ? lines[row][col] : ' ';
            }

            transposedLines.Add(new string(buffer));
        }

        return string.Join("\n", transposedLines);
    }
}