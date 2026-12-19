---
title: "Depth-first search"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Graph traversal exploring as deep as possible before backtracking: recursive and iterative C# implementations with cycle detection."
tags: ["Algorithms", "Graphs", "Searching"]
keywords: ["Depth-first search", "DFS", "Cycle detection", "Topological sort", "C#"]
cover:
    image: "algorithms/covers/depth-first-search.png"
    alt: "Depth-first search algorithm thumbnail"
---

**Depth-first search (DFS)** explores a graph or tree by following each branch as far as possible before backtracking.

{{< algo-sim algo="depth-first-search" family="graph" gif="../../algorithms/gifs/depth-first-search.gif" alt="Step-by-step visualization of Depth-First Search (DFS)" >}}

## Properties & Complexity

- **Time complexity**: $O(\lvert V \rvert + \lvert E \rvert)$ using an adjacency list.
- **Space complexity**: $O(\lvert V \rvert)$ for the `visited` set and recursion/explicit stack.
- **Common uses**: Cycle detection (via 3-color marking: unvisited, active, finished), **topological sorting**, **Tarjan's strongly connected components**, and backtracking puzzles.

## C# Implementation (Iterative Traversal & Directed Cycle Detection)

```csharp
using System;
using System.Collections.Generic;

public static class DepthFirstSearch
{
    public static List<int> TraverseIterative(
        IReadOnlyDictionary<int, List<int>> graph,
        int start)
    {
        var order = new List<int>();
        var visited = new HashSet<int>();
        var stack = new Stack<int>();
        stack.Push(start);

        while (stack.TryPop(out int u))
        {
            if (!visited.Add(u))
                continue;

            order.Add(u);

            if (!graph.TryGetValue(u, out var neighbors))
                continue;

            // Push in reverse so neighbors are popped in natural order
            for (int i = neighbors.Count - 1; i >= 0; i--)
            {
                if (!visited.Contains(neighbors[i]))
                    stack.Push(neighbors[i]);
            }
        }

        return order;
    }

    /// <summary>Returns true if the directed graph contains a cycle (3-color DFS).</summary>
    public static bool HasDirectedCycle(IReadOnlyDictionary<int, List<int>> graph)
    {
        // 0 = unvisited, 1 = visiting (on current recursion stack), 2 = visited
        var state = new Dictionary<int, int>();

        bool Dfs(int u)
        {
            state[u] = 1;
            if (graph.TryGetValue(u, out var neighbors))
            {
                foreach (int v in neighbors)
                {
                    int s = state.GetValueOrDefault(v, 0);
                    if (s == 1) return true;
                    if (s == 0 && Dfs(v)) return true;
                }
            }
            state[u] = 2;
            return false;
        }

        foreach (int node in graph.Keys)
        {
            if (state.GetValueOrDefault(node, 0) == 0 && Dfs(node))
                return true;
        }

        return false;
    }
}
```

## Related Guide

- [Graph Algorithms]({{< relref "graph-and-pathfinding" >}})
