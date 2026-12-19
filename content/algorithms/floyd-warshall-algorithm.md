---
title: "Floyd–Warshall algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "All-pairs shortest paths via dynamic programming in O(|V|^3) time, supporting negative edges and transitive closure, with C# implementation."
tags: ["Algorithms", "Graphs", "Dynamic Programming"]
keywords: ["Floyd-Warshall", "All-pairs shortest paths", "Dynamic programming", "C#"]
cover:
    image: "algorithms/covers/floyd-warshall-algorithm.png"
    alt: "Floyd–Warshall algorithm algorithm thumbnail"
---

The **Floyd–Warshall algorithm** computes shortest paths between **all pairs** of vertices in a weighted directed graph in $O(\lvert V \rvert^3)$ time, handling positive or negative edge weights (provided there are no negative-weight cycles).

{{< algo-sim algo="floyd-warshall-algorithm" family="graph" gif="../../algorithms/gifs/floyd-warshall-algorithm.gif" alt="Step-by-step visualization of Floyd-Warshall Algorithm" >}}

## Dynamic Programming Recurrence

Let $d^{(k)}[i, j]$ be the shortest path from $i$ to $j$ using only intermediate vertices from $\{0, \dots, k - 1\}$:

$$
d^{(k)}[i, j] = \min\Big(d^{(k-1)}[i, j],\; d^{(k-1)}[i, k] + d^{(k-1)}[k, j]\Big)
$$

## Complexity

- **Time complexity**: $O(\lvert V \rvert^3)$.
- **Space complexity**: $O(\lvert V \rvert^2)$.
- **Negative cycle check**: If any diagonal entry $d[i, i] < 0$ after completion, the graph contains a negative cycle.

## C# Implementation

```csharp
using System;

public static class FloydWarshall
{
    public const long Inf = long.MaxValue / 4;

    public static (long[,] Distances, bool HasNegativeCycle) ComputeAllPairs(long[,] adjMatrix)
    {
        int n = adjMatrix.GetLength(0);
        var dist = (long[,])adjMatrix.Clone();

        for (int k = 0; k < n; k++)
        {
            for (int i = 0; i < n; i++)
            {
                if (dist[i, k] >= Inf) continue;
                for (int j = 0; j < n; j++)
                {
                    if (dist[k, j] >= Inf) continue;
                    long alt = dist[i, k] + dist[k, j];
                    if (alt < dist[i, j])
                        dist[i, j] = alt;
                }
            }
        }

        for (int i = 0; i < n; i++)
            if (dist[i, i] < 0) return (dist, true);

        return (dist, false);
    }
}
```

## Related Guide

- [Graph Algorithms]({{< relref "graph-and-pathfinding" >}})
