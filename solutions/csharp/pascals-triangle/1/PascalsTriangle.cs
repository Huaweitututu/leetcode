using System;
using System.Collections.Generic;

public static class PascalsTriangle
{
    public static IEnumerable<IEnumerable<int>> Calculate(int rows)
    {
        var triangle = new List<int[]>(rows);

        for (int rowIndex = 0; rowIndex < rows; rowIndex++)
        {
            int[] currentRow = new int[rowIndex + 1];
            currentRow[0] = 1;
            currentRow[rowIndex] = 1;

            for (int col = 1; col < rowIndex; col++)
            {
                int[] previousRow = triangle[rowIndex - 1];
                currentRow[col] = previousRow[col - 1] + previousRow[col];
            }

            triangle.Add(currentRow);
        }

        return triangle;
    }
}