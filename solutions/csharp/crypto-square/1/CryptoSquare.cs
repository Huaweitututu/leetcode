using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public static class CryptoSquare
{
    public static string Ciphertext(string plaintext)
    {
        string normalized = new string(plaintext
            .Where(char.IsLetterOrDigit)
            .Select(char.ToLowerInvariant)
            .ToArray());

        if (normalized.Length == 0)
            return string.Empty;

        int c = (int)Math.Ceiling(Math.Sqrt(normalized.Length));
        int r = (int)Math.Floor(Math.Sqrt(normalized.Length));
        if (r * c < normalized.Length)
            r = c;

        var chunks = new List<string>(c);

        for (int col = 0; col < c; col++)
        {
            var chunk = new StringBuilder(r);
            for (int row = 0; row < r; row++)
            {
                int index = row * c + col;
                chunk.Append(index < normalized.Length ? normalized[index] : ' ');
            }
            chunks.Add(chunk.ToString());
        }

        return string.Join(" ", chunks);
    }
}