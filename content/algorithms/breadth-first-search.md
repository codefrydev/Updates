---
title: "Breadth-first search"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Level-order graph traversal using a FIFO queue: shortest unweighted paths, connected components, and C# implementation."
tags: ["Algorithms", "Graphs", "Searching"]
keywords: ["Breadth-first search", "BFS", "Shortest path", "Queue", "C#"]
cover:
    image: "algorithms/covers/breadth-first-search.png"
    alt: "Breadth-first search algorithm thumbnail"
---

**Breadth-first search (BFS)** explores a graph or tree level by level from a starting vertex, visiting all neighbors at distance $k$ before any vertex at distance $k + 1$.

{{< algo-sim algo="breadth-first-search" family="graph" gif="../../algorithms/gifs/breadth-first-search.gif" alt="Step-by-step visualization of Breadth-First Search" >}}

## Properties & Complexity

- **Shortest path (unweighted)**: The first time BFS visits a vertex, it has found a shortest path (minimum edge count) from the source.
- **Time complexity**: $O(\lvert V \rvert + \lvert E \rvert)$ using an adjacency list.
- **Space complexity**: $O(\lvert V \rvert)$ for the `visited` set and FIFO queue.
- **Common uses**: Unweighted shortest paths, bipartiteness testing, level-order tree traversal, and **Edmonds–Karp** augmenting paths.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public static class BreadthFirstSearch
{
    public static (Dictionary<int, int> Distance, Dictionary<int, int> Parent) Traverse(
        IReadOnlyDictionary<int, List<int>> graph,
        int start)
    {
        var dist = new Dictionary<int, int> { [start] = 0 };
        var parent = new Dictionary<int, int>();
        var queue = new Queue<int>();
        queue.Enqueue(start);

        while (queue.TryDequeue(out int u))
        {
            if (!graph.TryGetValue(u, out var neighbors))
                continue;

            int nextDist = dist[u] + 1;
            foreach (int v in neighbors)
            {
                if (!dist.ContainsKey(v))
                {
                    dist[v] = nextDist;
                    parent[v] = u;
                    queue.Enqueue(v);
                }
            }
        }

        return (dist, parent);
    }
}
```

## Related Guide

- [Graph Algorithms]({{< relref "graph-and-pathfinding" >}})
