---
title: "Bidirectional search"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Bidirectional search runs two simultaneous searches—forward from the start and backward from the goal—to reduce shortest-path search complexity from O(b^d) to O(b^(d/2))."
tags: ["Algorithms", "Graphs"]
keywords: ["Bidirectional search", "Shortest Path", "Graph Search", "Breadth-First Search", "Meet in the Middle"]
cover:
    image: "algorithms/covers/bidirectional-search.png"
    alt: "Bidirectional search algorithm thumbnail"
---

**Bidirectional search** is a graph search strategy that finds a shortest path from a start vertex $s$ to a goal vertex $t$ by running two simultaneous searches: a **forward search** from $s$ along outgoing edges, and a **backward search** from $t$ along incoming edges (reversed arcs in a directed graph). When the two search frontiers meet, the shortest path is reconstructed by joining the forward prefix and the backward suffix.

## Why It Works

{{< algo-sim algo="bidirectional-search" family="graph" gif="../../algorithms/gifs/bidirectional-search.gif" alt="Step-by-step visualization of Bidirectional search" >}}

In a graph with uniform branching factor $b$ and shortest-path distance $d$ between $s$ and $t$:

- A unidirectional breadth-first search explores roughly $O(b^d)$ vertices.
- Two simultaneous searches each explore to depth $d/2$, visiting $O(b^{d/2} + b^{d/2}) = O(b^{d/2})$ vertices.

For example, when $b = 10$ and $d = 6$, unidirectional search visits on the order of $10^6$ nodes, whereas bidirectional search visits roughly $2 \times 10^3$ nodes—a 500× reduction in both time and memory.

## Termination Conditions

Stopping correctly depends on whether the graph is unweighted or weighted:

1. **Unweighted graphs (Bidirectional BFS)**:
   - Alternate expanding one full layer (or one node from the smaller frontier) at a time.
   - As soon as a vertex $v$ visited by one search is encountered by the other, a shortest path of length $\mathrm{dist}_f[v] + \mathrm{dist}_b[v]$ is guaranteed when expanding layer-by-layer.
2. **Weighted graphs (Bidirectional Dijkstra / A\*)**:
   - **Important**: The first vertex $v$ settled by both searches does *not* necessarily yield the shortest path. Instead, maintain the best path length $\mu$ seen across any edge $(u, w)$ or meeting vertex $v$ where $\mu = \min(\mu, \mathrm{dist}_f[v] + \mathrm{dist}_b[v])$.
   - The search can safely terminate only when the sum of the minimum priority keys in the forward and backward open queues reaches or exceeds $\mu$:
     $$\min_{u \in \text{OPEN}_f} k_f(u) + \min_{w \in \text{OPEN}_b} k_b(w) \ge \mu$$

## Heuristic Variants

- **Front-to-Back**: Estimates $h_f(n)$ toward the opposite root $t$ and $h_b(n)$ toward $s$ (e.g., Bidirectional A\*). Care must be taken with consistency so the stopping condition remains valid.
- **Front-to-Front** (e.g., BHFFA): Estimates $h_f(n) = \min_{o \in \text{OPEN}_b} H(n, o)$ toward the *closest* node on the opposing frontier. This produces tighter paths in the middle, at the cost of $O(\lvert \text{OPEN}_b \rvert)$ heuristic evaluations per insertion.

## Complexity and Trade-offs

| Metric | Bound | Notes |
| --- | --- | --- |
| Time complexity | $O(b^{d/2})$ | Assumes constant branching factor $b$ and explicit goal $t$ |
| Space complexity | $O(b^{d/2})$ | Must keep both frontiers and visited maps in memory |

- **Requirements**: The goal state $t$ must be explicitly known in advance, and predecessor (reverse) edges must be efficiently computable. It cannot be used directly when the goal is specified only as a predicate without known target states.

## C# Implementation

The following C# implementation performs **Bidirectional BFS** on an unweighted directed graph, always expanding the smaller frontier to minimize branching and reconstructing the exact shortest path when the frontiers meet.

```csharp
using System;
using System.Collections.Generic;

public static class BidirectionalSearch
{
    public static List<int>? FindShortestPath(
        int vertexCount,
        IReadOnlyList<int>[] forwardAdj,
        IReadOnlyList<int>[] backwardAdj,
        int start,
        int goal)
    {
        if (start == goal)
            return new List<int> { start };

        var fQueue = new Queue<int>();
        var bQueue = new Queue<int>();
        var fParent = new Dictionary<int, int> { [start] = -1 };
        var bParent = new Dictionary<int, int> { [goal] = -1 };

        fQueue.Enqueue(start);
        bQueue.Enqueue(goal);

        while (fQueue.Count > 0 && bQueue.Count > 0)
        {
            // Expand the smaller frontier for better average performance
            int meeting = fQueue.Count <= bQueue.Count
                ? ExpandLayer(fQueue, forwardAdj, fParent, bParent)
                : ExpandLayer(bQueue, backwardAdj, bParent, fParent);

            if (meeting != -1)
                return BuildPath(meeting, fParent, bParent);
        }

        return null;
    }

    private static int ExpandLayer(
        Queue<int> queue,
        IReadOnlyList<int>[] adj,
        Dictionary<int, int> ownParent,
        Dictionary<int, int> otherParent)
    {
        int layerSize = queue.Count;
        for (int i = 0; i < layerSize; i++)
        {
            int u = queue.Dequeue();
            foreach (int v in adj[u])
            {
                if (ownParent.ContainsKey(v))
                    continue;

                ownParent[v] = u;
                if (otherParent.ContainsKey(v))
                    return v;

                queue.Enqueue(v);
            }
        }
        return -1;
    }

    private static List<int> BuildPath(
        int meeting,
        Dictionary<int, int> fParent,
        Dictionary<int, int> bParent)
    {
        var path = new List<int>();

        // Trace start -> meeting
        int cur = meeting;
        while (cur != -1)
        {
            path.Add(cur);
            cur = fParent[cur];
        }
        path.Reverse();

        // Trace meeting -> goal
        cur = bParent[meeting];
        while (cur != -1)
        {
            path.Add(cur);
            cur = bParent[cur];
        }

        return path;
    }

    public static void Main()
    {
        int n = 6;
        var fwd = new List<int>[n];
        var bwd = new List<int>[n];
        for (int i = 0; i < n; i++)
        {
            fwd[i] = new List<int>();
            bwd[i] = new List<int>();
        }

        void AddDirectedEdge(int u, int v)
        {
            fwd[u].Add(v);
            bwd[v].Add(u);
        }

        AddDirectedEdge(0, 1);
        AddDirectedEdge(0, 2);
        AddDirectedEdge(1, 3);
        AddDirectedEdge(2, 3);
        AddDirectedEdge(3, 4);
        AddDirectedEdge(4, 5);

        var path = FindShortestPath(n, fwd, bwd, 0, 5);
        if (path != null)
            Console.WriteLine($"Shortest path: {string.Join(" -> ", path)}");
    }
}
```

## Related Guide

- [Graphs Algorithms]({{< relref "graph-and-pathfinding" >}})
