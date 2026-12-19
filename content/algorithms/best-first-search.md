---
title: "Best-first search"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Best-first search is a family of graph search algorithms that always expands the most promising frontier node according to a heuristic evaluation function f(n)."
tags: ["Algorithms", "Graphs"]
keywords: ["Best-first search", "Greedy Best-First Search", "Heuristic Search", "Priority Queue", "Pathfinding"]
cover:
    image: "algorithms/covers/best-first-search.png"
    alt: "Best-first search algorithm thumbnail"
---

**Best-first search** is a general class of graph traversal algorithms that explores a state space by always expanding the most promising node in the frontier according to a specified evaluation function $f(n)$. Using a priority queue ordered by $f(n)$, best-first search generalizes several classic pathfinding algorithms:

- **Greedy Best-First Search (GBFS)**: Uses $f(n) = h(n)$, where $h(n)$ estimates the remaining cost from $n$ to the goal. It aggressively heads toward the goal without accounting for path cost already incurred.
- **Dijkstra's Algorithm**: Uses $f(n) = g(n)$, the exact cost from the start node.
- **A\* Search**: Uses $f(n) = g(n) + h(n)$, balancing actual path cost with the heuristic estimate to guarantee optimality when $h$ is admissible.

## How Greedy Best-First Search Works

{{< algo-sim algo="best-first-search" family="graph" gif="../../algorithms/gifs/best-first-search.gif" alt="Step-by-step visualization of Best-first search" >}}

1. Insert the `start` node into a min-priority queue with priority $h(\text{start})$ and mark it visited.
2. While the priority queue is non-empty:
   - Pop the node $u$ with the smallest $h(u)$.
   - If $u = \text{goal}$, reconstruct and return the path.
   - For each neighbor $v$ of $u$ that has not been visited:
     - Mark $v$ as visited, record `parent[v] = u`, and push $v$ into the queue with priority $h(v)$.
3. If the queue empties without reaching `goal`, no path exists.

## Complexity and Trade-offs

Let $b$ be the branching factor and $d$ the depth of the solution ($m$ maximum depth of the search space):

| Metric | Bound | Notes |
| --- | --- | --- |
| Worst-case time | $O(b^m)$ | Can explore irrelevant branches if $h(n)$ is misleading; $O((V + E)\log V)$ on explicit graphs |
| Space complexity | $O(b^m)$ | Stores all generated frontier and visited nodes in memory |
| Optimality | **Not guaranteed** (GBFS) | Greedy choice ignores $g(n)$, so it may find a suboptimal path |
| Completeness | Yes on finite graphs | Requires cycle checking (`visited` set); incomplete on infinite graphs |

### Trade-offs

- **Speed vs. Optimality**: Greedy best-first search often finds *a* solution much faster than A\* in open or lightly obstructed spaces because it ignores $g(n)$, but it can be trapped in dead-ends or return longer paths around concave obstacles.
- **Memory**: Because it maintains a priority queue of all open nodes, memory consumption can become the bottleneck on large state spaces (motivating memory-bounded variants like IDA\* or SMA\*).

## C# Implementation

The following C# implementation demonstrates Greedy Best-First Search on a 2D grid using Manhattan distance as the heuristic $h(n)$ and .NET's `PriorityQueue<TElement, TPriority>`.

```csharp
using System;
using System.Collections.Generic;

public static class BestFirstSearch
{
    public static List<(int Row, int Col)>? GreedySearch(
        int[,] grid,
        (int Row, int Col) start,
        (int Row, int Col) goal)
    {
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);

        int Heuristic((int Row, int Col) p) =>
            Math.Abs(p.Row - goal.Row) + Math.Abs(p.Col - goal.Col);

        var open = new PriorityQueue<(int Row, int Col), int>();
        var visited = new HashSet<(int Row, int Col)>();
        var parent = new Dictionary<(int Row, int Col), (int Row, int Col)>();

        open.Enqueue(start, Heuristic(start));
        visited.Add(start);

        ReadOnlySpan<(int dr, int dc)> dirs = stackalloc (int, int)[]
        {
            (-1, 0), (1, 0), (0, -1), (0, 1)
        };

        while (open.Count > 0)
        {
            var current = open.Dequeue();
            if (current == goal)
                return ReconstructPath(parent, start, goal);

            foreach (var (dr, dc) in dirs)
            {
                int nr = current.Row + dr;
                int nc = current.Col + dc;
                var next = (nr, nc);

                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols)
                    continue;
                if (grid[nr, nc] == 1 || !visited.Add(next))
                    continue;

                parent[next] = current;
                open.Enqueue(next, Heuristic(next));
            }
        }

        return null;
    }

    private static List<(int Row, int Col)> ReconstructPath(
        Dictionary<(int Row, int Col), (int Row, int Col)> parent,
        (int Row, int Col) start,
        (int Row, int Col) goal)
    {
        var path = new List<(int Row, int Col)>();
        var cur = goal;
        while (cur != start)
        {
            path.Add(cur);
            cur = parent[cur];
        }
        path.Add(start);
        path.Reverse();
        return path;
    }

    public static void Main()
    {
        int[,] grid =
        {
            { 0, 0, 0, 1, 0 },
            { 1, 1, 0, 1, 0 },
            { 0, 0, 0, 0, 0 },
            { 0, 1, 1, 1, 0 },
            { 0, 0, 0, 0, 0 }
        };

        var path = GreedySearch(grid, (0, 0), (4, 4));
        if (path != null)
            Console.WriteLine($"Path length: {path.Count - 1} steps -> {string.Join(" -> ", path)}");
    }
}
```

## Related Guide

- [Graphs Algorithms]({{< relref "graph-and-pathfinding" >}})
