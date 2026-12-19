---
title: "Shortest path problem"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Taxonomy of shortest-path problems (unweighted, non-negative, negative weights, DAG, all-pairs) and C# DAG shortest-path solver."
tags: ["Algorithms", "Graphs", "Pathfinding"]
keywords: ["Shortest path problem", "Dijkstra", "Bellman-Ford", "DAG", "C#"]
cover:
    image: "algorithms/covers/shortest-path-problem.png"
    alt: "Shortest path problem algorithm thumbnail"
---

The **shortest path problem** finds a path between vertices in a graph minimizing the sum of its edge weights.

## Algorithm Selection Guide

{{< algo-sim algo="shortest-path-problem" family="graph" gif="../../algorithms/gifs/shortest-path-problem.gif" alt="Step-by-step visualization of Shortest path problem" >}}

| Graph / Query Type | Best Algorithm | Time Complexity |
| --- | --- | --- |
| Unweighted graph | **Breadth-first search (BFS)** | $O(\lvert V \rvert + \lvert E \rvert)$ |
| Directed Acyclic Graph (DAG) | **Topological sort + relaxation** | $O(\lvert V \rvert + \lvert E \rvert)$ |
| Non-negative weights (single-source) | **Dijkstra's algorithm** | $O((\lvert V \rvert + \lvert E \rvert) \log \lvert V \rvert)$ |
| Negative weights (single-source) | **Bellman–Ford algorithm** | $O(\lvert V \rvert \lvert E \rvert)$ |
| All-pairs (dense) | **Floyd–Warshall algorithm** | $O(\lvert V \rvert^3)$ |
| All-pairs (sparse) | **Johnson's algorithm** | $O(\lvert V \rvert^2 \log \lvert V \rvert + \lvert V \rvert \lvert E \rvert)$ |
| Single-pair with heuristic | **A\* search** | Heuristic-dependent |

## C# Implementation (Linear-Time DAG Shortest Path)

For a DAG (even with negative weights), relaxing edges in topological order solves single-source shortest paths in $O(\lvert V \rvert + \lvert E \rvert)$:

```csharp
using System;
using System.Collections.Generic;

public static class DagShortestPath
{
    public sealed record Edge(int To, long Weight);

    public static long[] Compute(
        int vertexCount,
        IReadOnlyDictionary<int, List<Edge>> dag,
        int source)
    {
        var inDegree = new int[vertexCount];
        foreach (var edges in dag.Values)
            foreach (var e in edges)
                inDegree[e.To]++;

        var queue = new Queue<int>();
        for (int i = 0; i < vertexCount; i++)
            if (inDegree[i] == 0) queue.Enqueue(i);

        var topo = new List<int>(vertexCount);
        while (queue.TryDequeue(out int u))
        {
            topo.Add(u);
            if (!dag.TryGetValue(u, out var edges)) continue;
            foreach (var e in edges)
                if (--inDegree[e.To] == 0) queue.Enqueue(e.To);
        }

        var dist = new long[vertexCount];
        Array.Fill(dist, long.MaxValue);
        dist[source] = 0;

        foreach (int u in topo)
        {
            if (dist[u] == long.MaxValue || !dag.TryGetValue(u, out var edges)) continue;
            foreach (var e in edges)
            {
                long alt = dist[u] + e.Weight;
                if (alt < dist[e.To]) dist[e.To] = alt;
            }
        }

        return dist;
    }
}
```

## Related Guide

- [Graph Algorithms]({{< relref "graph-and-pathfinding" >}})
