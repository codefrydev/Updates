---
title: "Strongly connected component"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A strongly connected component (SCC) of a directed graph is a maximal subgraph in which every vertex is reachable from every other vertex."
tags: ["Algorithms", "Graphs"]
keywords: ["Strongly connected component", "Algorithms", "Graphs"]
cover:
    image: "algorithms/covers/strongly-connected-component.png"
    alt: "Strongly connected component algorithm thumbnail"
---

In a directed graph $G = (V, E)$, two vertices $u$ and $v$ are **strongly connected** if there is a directed path from $u$ to $v$ and a directed path from $v$ to $u$. Strong connectivity is an equivalence relation on $V$, and its equivalence classes induce maximal strongly connected subgraphs called **strongly connected components (SCCs)**.

A directed graph is itself **strongly connected** if it consists of a single SCC. Every vertex in $G$ belongs to exactly one SCC.

## Condensation Graph

{{< algo-sim algo="strongly-connected-component" family="graph" gif="../../algorithms/gifs/strongly-connected-component.gif" alt="Step-by-step visualization of Strongly connected component" >}}

Contracting each SCC $C_i$ into a single super-vertex yields the **condensation graph** $G^{\text{SCC}}$, which is always a **directed acyclic graph (DAG)**. Any directed cycle in $G$ must lie entirely within a single SCC; conversely, $G$ is a DAG if and only if every SCC is trivial (a single vertex with no self-loop).

## Algorithms for Finding SCCs

| Algorithm | Passes / Method | Time | Space | Key Property |
| :--- | :--- | :--- | :--- | :--- |
| **Tarjan's Algorithm** | 1 DFS pass (low-link + stack) | $\Theta(\lvert V \rvert + \lvert E \rvert)$ | $O(\lvert V \rvert)$ | Outputs SCCs in reverse topological order |
| **Kosaraju's Algorithm** | 2 DFS passes ($G$ then $G^T$) | $\Theta(\lvert V \rvert + \lvert E \rvert)$ | $O(\lvert V \rvert)$ | Conceptually simple; requires graph transpose |
| **Path-Based (Gabow/Dijkstra)** | 1 DFS pass (2 stacks) | $\Theta(\lvert V \rvert + \lvert E \rvert)$ | $O(\lvert V \rvert)$ | Avoids explicit low-link integers |
| **Fleischer et al. (Reachability)** | Divide & conquer BFS/DFS | $O(\lvert V \rvert \log \lvert V \rvert)$ expected | $O(\lvert V \rvert)$ | Parallelizable on low-diameter graphs |

## Applications

- **2-Satisfiability (2-SAT):** A 2-CNF Boolean formula is satisfiable if and only if no variable $x$ and its negation $\neg x$ lie in the same SCC of the implication graph.
- **Compiler Optimization & Dead-Code Elimination:** Call graphs and control-flow graphs use SCCs to identify mutually recursive functions and natural loops.
- **Graph Decomposition:** The **Dulmage–Mendelsohn decomposition** partitions bipartite graph edges by matching participation using SCCs.
- **Model Checking:** Detecting accepting cycles in Büchi automata (e.g., LTL verification) relies on identifying non-trivial SCCs.

## C# Implementation

The following C# implementation uses **Kosaraju's two-pass algorithm** to partition a directed graph into its strongly connected components in $O(V + E)$ time and build the resulting condensation DAG edges.

```csharp
using System;
using System.Collections.Generic;

public static class StronglyConnectedComponents
{
    public static List<List<int>> FindSccsKosaraju(int vertexCount, IReadOnlyList<int>[] adjacency)
    {
        var visited = new bool[vertexCount];
        var finishOrder = new Stack<int>(vertexCount);

        // Pass 1: DFS on original graph to record finish order
        for (int v = 0; v < vertexCount; v++)
        {
            if (!visited[v])
            {
                DfsOrder(v, adjacency, visited, finishOrder);
            }
        }

        // Build transpose graph G^T
        var transpose = new List<int>[vertexCount];
        for (int v = 0; v < vertexCount; v++)
        {
            transpose[v] = [];
        }
        for (int u = 0; u < vertexCount; u++)
        {
            foreach (int v in adjacency[u])
            {
                transpose[v].Add(u);
            }
        }

        // Pass 2: DFS on G^T in decreasing finish-time order
        Array.Fill(visited, false);
        var components = new List<List<int>>();

        while (finishOrder.Count > 0)
        {
            int start = finishOrder.Pop();
            if (!visited[start])
            {
                var component = new List<int>();
                DfsCollect(start, transpose, visited, component);
                components.Add(component);
            }
        }

        return components;
    }

    private static void DfsOrder(
        int u,
        IReadOnlyList<int>[] adjacency,
        bool[] visited,
        Stack<int> finishOrder)
    {
        visited[u] = true;
        foreach (int v in adjacency[u])
        {
            if (!visited[v])
            {
                DfsOrder(v, adjacency, visited, finishOrder);
            }
        }
        finishOrder.Push(u);
    }

    private static void DfsCollect(
        int u,
        List<int>[] transpose,
        bool[] visited,
        List<int> component)
    {
        visited[u] = true;
        component.Add(u);
        foreach (int v in transpose[u])
        {
            if (!visited[v])
            {
                DfsCollect(v, transpose, visited, component);
            }
        }
    }

    public static void Main()
    {
        int n = 8;
        var graph = new List<int>[n];
        for (int i = 0; i < n; i++) graph[i] = [];

        (int u, int v)[] edges =
        [
            (0, 1), (1, 2), (2, 0),
            (2, 3), (3, 4), (4, 5), (5, 3),
            (5, 6), (6, 7)
        ];

        foreach (var (u, v) in edges)
        {
            graph[u].Add(v);
        }

        List<List<int>> sccs = FindSccsKosaraju(n, graph);
        Console.WriteLine($"Found {sccs.Count} SCCs:");
        foreach (var scc in sccs)
        {
            Console.WriteLine($"  [{string.Join(", ", scc)}]");
        }
    }
}
```

## Related Guide

- [Graphs Algorithms]({{< relref "graph-and-pathfinding" >}})
