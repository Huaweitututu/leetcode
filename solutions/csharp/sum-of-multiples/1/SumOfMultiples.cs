using System;
using System.Collections.Generic;
using System.Linq;

public static class SumOfMultiples
{
    public static int Sum(IEnumerable<int> multiples, int max)
    {
        return Enumerable.Range(1, Math.Max(0, max - 1))
            .Where(number => multiples.Any(item => item > 0 && number % item == 0))
            .Sum();
    }
}