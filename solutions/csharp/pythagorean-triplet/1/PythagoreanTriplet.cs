using System;
using System.Collections.Generic;

public static class PythagoreanTriplet
{
    public static IEnumerable<(int a, int b, int c)> TripletsWithSum(int sum)
    {
        for (int a = 1; a < sum / 3; a++)
        {
            long numerator = (long)sum * (sum - 2 * a);
            long denominator = 2 * (sum - a);

            if (numerator % denominator == 0)
            {
                int b = (int)(numerator / denominator);
                int c = sum - a - b;

                if (a < b && b < c)
                {
                    yield return (a, b, c);
                }
            }
        }
    }
}