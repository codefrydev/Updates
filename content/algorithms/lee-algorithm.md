---
title: "Lee algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A breadth-first search grid-routing algorithm that guarantees the shortest path between two cells, widely used in maze routing and VLSI wire routing."
tags: ["Algorithms", "Graphs"]
keywords: ["Lee algorithm", "Maze routing", "BFS", "Grid pathfinding", "Algorithms"]
cover:
    image: "algorithms/covers/lee-algorithm.png"
    alt: "Lee algorithm algorithm thumbnail"
---

The **Lee algorithm** (published by C. Y. Lee in 1961) is a breadth-first search (BFS) algorithm for grid-based maze and wire routing. When a path exists between a source cell and a target cell on a uniform-cost grid, it is guaranteed to find a shortest path.

## How It Works

{{< algo-sim algo="lee-algorithm" family="graph" gif="../../algorithms/gifs/lee-algorithm.gif" alt="Step-by-step visualization of Lee algorithm" >}}

Given an $R \times C$ grid where cells are either traversable or blocked (obstacles/existing wires), the algorithm proceeds in three phases:

1. **Wave Expansion (BFS):**
   - Mark the start cell $S$ with distance $0$ and enqueue it.
   - Repeatedly dequeue a cell at distance $d$ and label each unvisited, unblocked orthogonal neighbor with $d + 1$, enqueueing it.
   - Stop as soon as the target cell $T$ is reached or the queue becomes empty (no path exists).
2. **Backtrace:**
   - Starting at $T$ with distance $D$, repeatedly move to an adjacent cell labeled $D - 1, D - 2, \dots, 0$ until $S$ is reached.
   - In circuit/VLSI routing, if multiple valid predecessors exist, continuing in the same direction is preferred to minimize bends (vias/segmentation).
3. **Clearance:**
   - Discard the temporary distance labels and mark the recovered path cells as blocked for subsequent routing passes.

## Complexity and Trade-offs

| Metric | Complexity | Notes |
| :--- | :--- | :--- |
| Time | $O(R \cdot C)$ | Each cell is visited at most once during wave expansion |
| Space | $O(R \cdot C)$ | Stores distance grid and BFS queue |
| Optimality | Guaranteed | Always finds minimum-hop path on unweighted grids |

**Trade-offs:** Unlike A* search, Lee's algorithm explores uniformly in all directions without a heuristic, which makes it slower and more memory-intensive on large grids. However, its simplicity and optimality make it a classic baseline for PCB and VLSI routing.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public readonly record struct GridPoint(int Row, int Col);

public static class LeeRouter
{
    private static readonly (int dRow, int dCol)[] Directions =
    {
        (-1, 0), (1, 0), (0, -1), (0, 1)
    };

    public static List<GridPoint>? FindShortestPath(bool[,] blocked, GridPoint start, GridPoint target)
    {
        int rows = blocked.GetLength(0);
        int cols = blocked.GetLength(1);

        if (blocked[start.Row, start.Col] || blocked[target.Row, target.Col])
            return null;

        var dist = new int[rows, cols];
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                dist[r, c] = -1;

        var queue = new Queue<GridPoint>();
        dist[start.Row, start.Col] = 0;
        queue.Enqueue(start);

        bool found = false;
        while (queue.Count > 0 && !found)
        {
            var cur = queue.Dequeue();
            int nextDist = dist[cur.Row, cur.Col] + 1;

            foreach (var (dr, dc) in Directions)
            {
                int nr = cur.Row + dr;
                int nc = cur.Col + dc;
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                if (blocked[nr, nc] || dist[nr, nc] != -1) continue;

                dist[nr, nc] = nextDist;
                if (nr == target.Row && nc == target.Col)
                {
                    found = true;
                    break;
                }
                queue.Enqueue(new GridPoint(nr, nc));
            }
        }

        if (dist[target.Row, target.Col] == -1)
            return null;

        // Backtrace from target to start.
        var path = new List<GridPoint>();
        var current = target;
        path.Add(current);

        while (current != start)
        {
            int targetDist = dist[current.Row, current.Col] - 1;
            foreach (var (dr, dc) in Directions)
            {
                int nr = current.Row + dr;
                int nc = current.Col + dc;
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && dist[nr, nc] == targetDist)
                {
                    current = new GridPoint(nr, nc);
                    path.Add(current);
                    break;
                }
            }
        }

        path.Reverse();
        return path;
    }
}

public static class Program
{
    public static void Main()
    {
        bool[,] grid =
        {
            { false, false, true,  false, false },
            { false, true,  true,  false, false },
            { false, false, false, false, true  },
            { true,  true,  false, true,  false },
            { false, false, false, false, false }
        };

        var path = LeeRouter.FindShortestPath(grid, new GridPoint(0, 0), new GridPoint(4, 4));
        if (path is null)
        {
            Console.WriteLine("No path found.");
            return;
        }

        Console.WriteLine($"Path length: {path.Count - 1}");
        Console.WriteLine(string.Join(" -> ", path));
    }
}
```

## Related Guide

- [Graphs Algorithms]({{< relref "graph-and-pathfinding" >}})
