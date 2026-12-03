using System;
using System.Collections.Generic;
using System.Linq;

public static class Dominoes
{
    public static bool CanChain(IEnumerable<(int, int)> dominoes)
    {
        var list = dominoes.ToList();
        if (list.Count == 0)
            return true;

        var degrees = new Dictionary<int, int>();
        var adjacency = new Dictionary<int, List<int>>();

        foreach (var (a, b) in list)
        {
            degrees[a] = degrees.GetValueOrDefault(a) + 1;
            degrees[b] = degrees.GetValueOrDefault(b) + 1;

            if (!adjacency.ContainsKey(a))
                adjacency[a] = new List<int>();
            if (!adjacency.ContainsKey(b))
                adjacency[b] = new List<int>();

            adjacency[a].Add(b);
            adjacency[b].Add(a);
        }

        if (degrees.Values.Any(d => d % 2 != 0))
            return false;

        var visited = new HashSet<int>();
        var queue = new Queue<int>();
        int start = degrees.Keys.First();

        visited.Add(start);
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();
            foreach (int neighbor in adjacency[current])
            {
                if (visited.Add(neighbor))
                    queue.Enqueue(neighbor);
            }
        }

        return visited.Count == degrees.Count;
    }
}