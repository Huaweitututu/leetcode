using System;
using System.Collections.Generic;
using System.Linq;

public static class SaddlePoints
{
    public static IEnumerable<(int, int)> Calculate(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);

        if (rows == 0 || cols == 0)
            yield break;

        int[] rowMax = new int[rows];
        int[] colMin = Enumerable.Repeat(int.MaxValue, cols).ToArray();

        for (int r = 0; r < rows; r++)
        {
            rowMax[r] = int.MinValue;
            for (int c = 0; c < cols; c++)
            {
                int value = matrix[r, c];
                if (value > rowMax[r])
                    rowMax[r] = value;
                if (value < colMin[c])
                    colMin[c] = value;
            }
        }

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (matrix[r, c] == rowMax[r] && matrix[r, c] == colMin[c])
                {
                    yield return (r + 1, c + 1);
                }
            }
        }
    }
}