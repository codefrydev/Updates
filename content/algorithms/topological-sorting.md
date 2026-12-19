---
title: "Topological sorting"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Linear ordering of Directed Acyclic Graphs (DAGs): Kahn's in-degree algorithm, cycle detection, and C# implementation."
tags: ["Algorithms", "Graphs"]
keywords: ["Topological sorting", "DAG", "Kahn's algorithm", "Cycle detection", "C#"]
cover:
    image: "algorithms/covers/topological-sorting.png"
    alt: "Topological sorting algorithm thumbnail"
---

A **topological sort** of a Directed Acyclic Graph (DAG) is a linear ordering of its vertices such that for every directed edge $u \to v$, vertex $u$ appears before $v$. A graph has a topological ordering if and only if it is a **DAG** (contains no directed cycles).

{{< algo-sim algo="topological-sorting" family="graph" gif="../../algorithms/gifs/topological-sorting.gif" alt="Step-by-step visualization of Topological Sorting" >}}

## Common Uses & Complexity

- **Applications**: Build systems, package/task dependency resolution, course prerequisite scheduling, and spreadsheet formula evaluation.
- **Time / Space**: $O(\lvert V \rvert + \lvert E \rvert)$ using Kahn's in-degree queue or DFS post-order reversal.

## C# Implementation (Kahn's Algorithm with Cycle Detection)

```csharp
using System;
using System.Collections.Generic;

public static class TopologicalSort
{
    public static List<int> SortKahn(int vertexCount, IReadOnlyList<(int From, int To)> edges)
    {
        var adj = new List<int>[vertexCount];
        var inDegree = new int[vertexCount];
        for (int i = 0; i < vertexCount; i++) adj[i] = new List<int>();

        foreach (var (u, v) in edges)
        {
            adj[u].Add(v);
            inDegree[v]++;
        }

        var queue = new Queue<int>();
        for (int i = 0; i < vertexCount; i++)
            if (inDegree[i] == 0) queue.Enqueue(i);

        var order = new List<int>(vertexCount);
        while (queue.TryDequeue(out int u))
        {
            order.Add(u);
            foreach (int v in adj[u])
            {
                if (--inDegree[v] == 0)
                    queue.Enqueue(v);
            }
        }

        if (order.Count != vertexCount)
            throw new InvalidOperationException("Graph contains a cycle; topological ordering does not exist.");

        return order;
    }
}
```

## Related Guide

- [Graph Algorithms]({{< relref "graph-and-pathfinding" >}})
