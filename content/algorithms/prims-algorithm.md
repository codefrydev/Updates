---
title: "Prim's algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Greedy Minimum Spanning Tree (MST) algorithm growing from a start vertex with a min-priority queue, with C# implementation."
tags: ["Algorithms", "Graphs", "Greedy"]
keywords: ["Prim's algorithm", "Minimum spanning tree", "MST", "PriorityQueue", "C#"]
cover:
    image: "algorithms/covers/prims-algorithm.png"
    alt: "Prim's algorithm algorithm thumbnail"
---

**Prim's algorithm** (Vojtěch Jarník 1930; Robert C. Prim 1957; Edsger Dijkstra 1959) is a greedy algorithm that finds a **Minimum Spanning Tree (MST)** for a weighted, connected, undirected graph.

## How It Works

{{< algo-sim algo="prims-algorithm" family="graph" gif="../../algorithms/gifs/prims-algorithm.gif" alt="Step-by-step visualization of Prim's Algorithm" >}}

1. Start with an arbitrary root vertex $s$ in the visited set.
2. Push all edges incident to $s$ into a min-priority queue keyed by edge weight.
3. Pop the minimum-weight edge $(u, v)$ leading to an unvisited vertex $v$.
4. Add $(u, v)$ to the MST, mark $v$ visited, and enqueue all edges from $v$ to unvisited neighbors.
5. Repeat until $\lvert V \rvert - 1$ edges are added (or the queue empties).

## Complexity

- **Binary heap (`.NET PriorityQueue`)**: $O(\lvert E \rvert \log \lvert V \rvert)$ time, $O(\lvert V \rvert + \lvert E \rvert)$ space.
- **Dense graph (adjacency matrix)**: $O(\lvert V \rvert^2)$ time.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public static class PrimsMst
{
    public sealed record Edge(int To, int Weight);
    public sealed record MstEdge(int From, int To, int Weight);

    public static (long TotalWeight, List<MstEdge> Edges) Compute(
        int vertexCount,
        IReadOnlyDictionary<int, List<Edge>> graph,
        int start = 0)
    {
        var visited = new bool[vertexCount];
        var mst = new List<MstEdge>(vertexCount - 1);
        var pq = new PriorityQueue<(int From, int To, int Weight), int>();
        long total = 0;

        void Visit(int u)
        {
            visited[u] = true;
            if (!graph.TryGetValue(u, out var edges)) return;
            foreach (var e in edges)
            {
                if (!visited[e.To])
                    pq.Enqueue((u, e.To, e.Weight), e.Weight);
            }
        }

        Visit(start);

        while (pq.TryDequeue(out var edge, out int w) && mst.Count < vertexCount - 1)
        {
            if (visited[edge.To]) continue;
            mst.Add(new MstEdge(edge.From, edge.To, w));
            total += w;
            Visit(edge.To);
        }

        return (total, mst);
    }
}
```

## Related Guide

- [Graph Algorithms]({{< relref "graph-and-pathfinding" >}})
