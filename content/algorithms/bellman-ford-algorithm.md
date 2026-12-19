---
title: "Bellman–Ford algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Single-source shortest paths supporting negative edge weights and negative-cycle detection in O(|V||E|) time, with C# implementation."
tags: ["Algorithms", "Graphs", "Pathfinding"]
keywords: ["Bellman-Ford", "Shortest path", "Negative cycle", "Graph", "C#"]
cover:
    image: "algorithms/covers/bellman-ford-algorithm.png"
    alt: "Bellman–Ford algorithm algorithm thumbnail"
---

The **Bellman–Ford algorithm** computes shortest paths from a single source vertex to all other vertices in a weighted directed graph, **supporting negative edge weights** and detecting reachable negative-weight cycles.

## How It Works

{{< algo-sim algo="bellman-ford-algorithm" family="graph" gif="../../algorithms/gifs/bellman-ford-algorithm.gif" alt="Step-by-step visualization of Bellman-Ford Algorithm" >}}

1. Initialize `dist[source] = 0` and `dist[v] = ∞` for all other vertices.
2. Perform $\lvert V \rvert - 1$ passes over all edges $(u, v, w)$: if `dist[u] + w < dist[v]`, update `dist[v] = dist[u] + w`. (Any simple shortest path has at most $\lvert V \rvert - 1$ edges.)
3. Run one extra pass over all edges: if any edge can still be relaxed, a **negative-weight cycle** is reachable from `source`.

## Complexity

- **Time complexity**: $O(\lvert V \rvert \lvert E \rvert)$ (with an early-exit flag when a pass makes no updates).
- **Space complexity**: $O(\lvert V \rvert)$.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public static class BellmanFordShortestPath
{
    public sealed record Edge(int From, int To, long Weight);

    public static (long[] Distances, int[] Previous, bool HasNegativeCycle) Compute(
        int vertexCount,
        IReadOnlyList<Edge> edges,
        int source)
    {
        var dist = new long[vertexCount];
        var prev = new int[vertexCount];
        Array.Fill(dist, long.MaxValue);
        Array.Fill(prev, -1);
        dist[source] = 0;

        for (int i = 0; i < vertexCount - 1; i++)
        {
            bool updated = false;
            foreach (var e in edges)
            {
                if (dist[e.From] == long.MaxValue) continue;
                long alt = dist[e.From] + e.Weight;
                if (alt < dist[e.To])
                {
                    dist[e.To] = alt;
                    prev[e.To] = e.From;
                    updated = true;
                }
            }
            if (!updated) break;
        }

        // Check for reachable negative-weight cycle
        foreach (var e in edges)
        {
            if (dist[e.From] != long.MaxValue && dist[e.From] + e.Weight < dist[e.To])
                return (dist, prev, true);
        }

        return (dist, prev, false);
    }
}
```

## Related Guide

- [Graph Algorithms]({{< relref "graph-and-pathfinding" >}})
