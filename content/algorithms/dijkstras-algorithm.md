---
title: "Dijkstra's algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Single-source shortest paths for graphs with non-negative edge weights: relaxation invariant, complexity bounds, and C# PriorityQueue implementation."
tags: ["Algorithms", "Graphs", "Pathfinding"]
keywords: ["Dijkstra's algorithm", "Shortest path", "PriorityQueue", "Graph", "C#"]
cover:
    image: "algorithms/covers/dijkstras-algorithm.png"
    alt: "Dijkstra's algorithm algorithm thumbnail"
---

**Dijkstra's algorithm** (Edsger W. Dijkstra, 1956) finds the shortest paths from a single source vertex $s$ to all other vertices in a weighted graph with **non-negative edge weights** ($w(u, v) \ge 0$). It is used in network routing protocols (OSPF, IS-IS), navigation systems, and as a subroutine in Johnson's algorithm.

## How It Works

{{< algo-sim algo="dijkstras-algorithm" family="graph" gif="../../algorithms/gifs/dijkstras-algorithm.gif" alt="Step-by-step visualization of Dijkstra's algorithm" >}}

The algorithm maintains a tentative distance `dist[v]` for each vertex (initialized to $0$ for `source` and $\infty$ elsewhere) and a min-priority queue of candidate vertices:

1. Pop the vertex `u` with the smallest tentative distance `d`. If `d > dist[u]`, skip it as a stale queue entry.
2. For every outgoing edge `(u, v)` with weight `w >= 0`, **relax** the edge: if `dist[u] + w < dist[v]`, update `dist[v] = dist[u] + w`, set `prev[v] = u`, and enqueue `(v, dist[v])`.
3. Repeat until the queue is empty (or `u == target` when only a single destination is needed).

Because all edge weights are non-negative, once a vertex `u` is popped with the minimum distance, no future path can reach `u` with a smaller total weight.

## Complexity

Let $|V|$ be the number of vertices and $|E|$ the number of edges. Using a priority queue with `decrease-key` complexity $T_{\mathrm{dk}}$ and `extract-min` complexity $T_{\mathrm{em}}$:

$$
O\big(|E| \cdot T_{\mathrm{dk}} + |V| \cdot T_{\mathrm{em}}\big)
$$

| Priority Queue | Time Complexity | Space |
| --- | --- | --- |
| Unsorted array / linear scan | $O(\lvert V \rvert^2)$ | $O(\lvert V \rvert)$ |
| Binary heap (`.NET PriorityQueue`) | $O((\lvert V \rvert + \lvert E \rvert) \log \lvert V \rvert)$ | $O(\lvert V \rvert + \lvert E \rvert)$ |
| Fibonacci heap | $O(\lvert E \rvert + \lvert V \rvert \log \lvert V \rvert)$ | $O(\lvert V \rvert)$ |

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public static class DijkstraShortestPath
{
    public sealed record Edge(int To, int Weight);

    public static (Dictionary<int, int> Distances, Dictionary<int, int> Previous) Compute(
        IReadOnlyDictionary<int, List<Edge>> graph,
        int source,
        int? target = null)
    {
        var dist = new Dictionary<int, int> { [source] = 0 };
        var prev = new Dictionary<int, int>();
        var pq = new PriorityQueue<int, int>();
        pq.Enqueue(source, 0);

        while (pq.TryDequeue(out int u, out int d))
        {
            if (d > dist[u])
                continue;

            if (target.HasValue && u == target.Value)
                break;

            if (!graph.TryGetValue(u, out var edges))
                continue;

            foreach (var edge in edges)
            {
                if (edge.Weight < 0)
                    throw new InvalidOperationException("Dijkstra's algorithm requires non-negative edge weights.");

                int alt = d + edge.Weight;
                if (alt < dist.GetValueOrDefault(edge.To, int.MaxValue))
                {
                    dist[edge.To] = alt;
                    prev[edge.To] = u;
                    pq.Enqueue(edge.To, alt);
                }
            }
        }

        return (dist, prev);
    }

    public static List<int> ReconstructPath(
        IReadOnlyDictionary<int, int> prev,
        int source,
        int target)
    {
        var path = new List<int>();
        if (source != target && !prev.ContainsKey(target))
            return path;

        for (int curr = target; ; curr = prev[curr])
        {
            path.Add(curr);
            if (curr == source)
                break;
        }

        path.Reverse();
        return path;
    }
}
```

## Limitations & Alternatives

- **Negative edge weights**: Use the **Bellman–Ford algorithm** ($O(|V||E|)$), which also detects negative-weight cycles.
- **All-pairs shortest paths**: Use **Floyd–Warshall** ($O(|V|^3)$) for dense graphs or **Johnson's algorithm** for sparse graphs.
- **Single-target spatial search**: Use **A\*** with an admissible heuristic to prune nodes away from the goal.

## Related Guide

- [Graph Algorithms]({{< relref "graph-and-pathfinding" >}})
