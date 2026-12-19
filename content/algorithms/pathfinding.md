---
title: "Pathfinding"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Pathfinding algorithms search weighted or unweighted graphs to find a feasible or shortest route between a start vertex and a target vertex."
tags: ["Algorithms", "Graphs"]
keywords: ["Pathfinding", "Algorithms", "Graphs"]
cover:
    image: "algorithms/covers/pathfinding.png"
    alt: "Pathfinding algorithm thumbnail"
---

Pathfinding is the problem of finding a valid—and usually minimum-cost—route between two vertices in a graph $G = (V, E)$. It underpins road navigation, robotics motion planning, network routing, and AI movement in video games.

## Core Algorithms

{{< algo-sim algo="pathfinding" family="graph" gif="../../algorithms/gifs/pathfinding.gif" alt="Step-by-step visualization of Pathfinding" >}}

Different pathfinding algorithms trade off optimality, preprocessing cost, and support for negative weights or dynamic graphs:

| Algorithm | Edge Weights | Optimal? | Time Complexity |
| :--- | :--- | :--- | :--- |
| **BFS** | Unweighted | Yes (fewest hops) | $O(\lvert V \rvert + \lvert E \rvert)$ |
| **Dijkstra's Algorithm** | Non-negative ($w \ge 0$) | Yes | $O((\lvert V \rvert + \lvert E \rvert) \log \lvert V \rvert)$ |
| **A\* Search** | Non-negative ($w \ge 0$) | Yes (if $h$ admissible) | $O((\lvert V \rvert + \lvert E \rvert) \log \lvert V \rvert)$ worst case |
| **Bellman–Ford** | Arbitrary (detects negative cycles) | Yes | $O(\lvert V \rvert \cdot \lvert E \rvert)$ |

### Dijkstra's Algorithm and A\*

Dijkstra's algorithm expands vertices in increasing order of their known distance $g(u)$ from the start vertex $s$, using a min-priority queue. Once a vertex is popped from the queue, its shortest distance is finalized—which fails if negative-weight edges exist.

**A\*** guides Dijkstra's search toward the goal $t$ by prioritizing vertices using:

$$f(u) = g(u) + h(u)$$

where $g(u)$ is the exact cost from $s$ to $u$, and $h(u)$ is a heuristic estimate of the remaining cost from $u$ to $t$:
- If $h(u) = 0$, A\* reduces to Dijkstra's algorithm.
- If $h$ is **admissible** ($0 \le h(u) \le d^*(u, t)$), A\* is guaranteed to find an optimal shortest path.
- If $h$ is also **consistent** ($h(u) \le w(u, v) + h(v)$ for every edge $(u, v)$), each vertex is expanded at most once.

### Large-Scale & Dynamic Variants

- **Hierarchical Pathfinding (HPA\*)**: Partitions a large grid into clusters, precomputes intra-cluster paths between portal nodes, and plans on the coarse cluster graph before refining locally.
- **Incremental Replanning (D\*, D\* Lite)**: Reuses prior search trees when edge weights change dynamically (e.g., an autonomous robot discovering obstacles).
- **Contraction Hierarchies**: Preprocesses static road networks by adding shortcut edges so point-to-point queries run in microseconds.
- **Multi-Agent Pathfinding (MAPF)**: Coordinates paths for multiple agents simultaneously without vertex or edge collisions.

## C# Implementation

Below is an idiomatic C# implementation of **A\* pathfinding** on a 2D weighted grid using .NET's `PriorityQueue<TElement, TPriority>` and Manhattan distance as an admissible heuristic.

```csharp
using System;
using System.Collections.Generic;

public static class GridPathfinder
{
    public readonly record struct Point(int Row, int Col);

    private static readonly (int dRow, int dCol)[] Directions =
    {
        (-1, 0), (1, 0), (0, -1), (0, 1)
    };

    private static int Manhattan(Point a, Point b) =>
        Math.Abs(a.Row - b.Row) + Math.Abs(a.Col - b.Col);

    public static List<Point>? FindPath(int[,] grid, Point start, Point goal)
    {
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);

        if (grid[start.Row, start.Col] < 0 || grid[goal.Row, goal.Col] < 0)
            return null;

        var open = new PriorityQueue<Point, int>();
        var gScore = new Dictionary<Point, int> { [start] = 0 };
        var cameFrom = new Dictionary<Point, Point>();
        var closed = new HashSet<Point>();

        open.Enqueue(start, Manhattan(start, goal));

        while (open.Count > 0)
        {
            Point current = open.Dequeue();
            if (!closed.Add(current))
                continue;

            if (current == goal)
                return ReconstructPath(cameFrom, current);

            int currentG = gScore[current];
            foreach (var (dr, dc) in Directions)
            {
                int nr = current.Row + dr;
                int nc = current.Col + dc;
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols)
                    continue;
                if (grid[nr, nc] < 0) // -1 represents an obstacle
                    continue;

                var neighbor = new Point(nr, nc);
                if (closed.Contains(neighbor))
                    continue;

                int stepCost = grid[nr, nc] == 0 ? 1 : grid[nr, nc];
                int tentativeG = currentG + stepCost;

                if (!gScore.TryGetValue(neighbor, out int existingG) || tentativeG < existingG)
                {
                    gScore[neighbor] = tentativeG;
                    cameFrom[neighbor] = current;
                    open.Enqueue(neighbor, tentativeG + Manhattan(neighbor, goal));
                }
            }
        }

        return null;
    }

    private static List<Point> ReconstructPath(Dictionary<Point, Point> cameFrom, Point current)
    {
        var path = new List<Point> { current };
        while (cameFrom.TryGetValue(current, out Point prev))
        {
            current = prev;
            path.Add(current);
        }
        path.Reverse();
        return path;
    }

    public static void Main()
    {
        int[,] grid =
        {
            { 1,  1, -1,  1,  1 },
            { 1, -1, -1,  1,  1 },
            { 1,  1,  1,  1,  1 },
            { 1, -1,  1, -1,  1 },
            { 1,  1,  1,  1,  1 }
        };

        var path = FindPath(grid, new Point(0, 0), new Point(4, 4));
        Console.WriteLine(path is null
            ? "No path found."
            : $"Path ({path.Count} steps): {string.Join(" -> ", path)}");
    }
}
```

## Related Guide

- [Graphs Algorithms]({{< relref "graph-and-pathfinding" >}})
