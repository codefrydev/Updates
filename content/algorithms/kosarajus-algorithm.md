---
title: "Kosaraju's algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Kosaraju's algorithm finds all strongly connected components of a directed graph in linear time using two depth-first searches."
tags: ["Algorithms", "Graphs"]
keywords: ["Kosaraju's algorithm", "Algorithms", "Graphs"]
cover:
    image: "algorithms/covers/kosarajus-algorithm.png"
    alt: "Kosaraju's algorithm algorithm thumbnail"
---

**Kosaraju's algorithm** (also known as **Kosaraju–Sharir's algorithm**, 1978/1981) finds all **strongly connected components (SCCs)** of a directed graph $G = (V, E)$ in linear time. Two vertices $u$ and $v$ belong to the same SCC if and only if $u$ is reachable from $v$ and $v$ is reachable from $u$.

## How It Works

{{< algo-sim algo="kosarajus-algorithm" family="graph" gif="../../algorithms/gifs/kosarajus-algorithm.gif" alt="Step-by-step visualization of Kosaraju's algorithm" >}}

The algorithm exploits the fact that the **transpose graph** $G^T$ (obtained by reversing the direction of every edge in $G$) has the exact same strongly connected components as $G$:

1. **First DFS (Post-order finishing stack)**: Perform a depth-first search on $G$. Whenever a vertex finishes exploring all of its outgoing neighbors, push it onto a stack $L$.
2. **Transpose**: Construct $G^T$ by reversing every edge $(u, v) \in E$ to $(v, u)$.
3. **Second DFS (Component extraction)**: Pop vertices from $L$ one by one. If a popped vertex $u$ has not yet been assigned to a component, run a DFS from $u$ in $G^T$; every vertex reached in this traversal forms a single SCC.

### Why It Works

If there is a path from component $C_1$ to component $C_2$ in the condensation DAG of $G$, the first DFS guarantees that at least one vertex of $C_1$ finishes *after* all vertices of $C_2$, so $C_1$ appears above $C_2$ on the stack $L$. In $G^T$, all edges between components are reversed, so starting a DFS from the top of $L$ in $C_1$ cannot escape into any unvisited component—it visits $C_1$ and nothing else.

## Complexity and Trade-Offs

| Representation | Time Complexity | Auxiliary Space |
| :--- | :--- | :--- |
| **Adjacency List** | $\Theta(\lvert V \rvert + \lvert E \rvert)$ | $\Theta(\lvert V \rvert + \lvert E \rvert)$ |
| **Adjacency Matrix** | $\Theta(\lvert V \rvert^2)$ | $\Theta(\lvert V \rvert^2)$ |

- **Simplicity vs. Constant Factors**: Kosaraju's algorithm is conceptually simpler than **Tarjan's algorithm** or the **path-based SCC algorithm**, but it performs two full graph traversals and requires access to $G^T$ (or constructing it).
- **Topological ordering bonus**: The SCCs are discovered in **topological order** of the condensation DAG.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public static class KosarajuScc
{
    public static List<List<int>> FindStronglyConnectedComponents(
        int vertexCount,
        IReadOnlyList<(int From, int To)> edges)
    {
        var graph = new List<int>[vertexCount];
        var transpose = new List<int>[vertexCount];
        for (int i = 0; i < vertexCount; i++)
        {
            graph[i] = new List<int>();
            transpose[i] = new List<int>();
        }

        foreach (var (u, v) in edges)
        {
            graph[u].Add(v);
            transpose[v].Add(u);
        }

        // Pass 1: Record vertices in post-order finish sequence
        var visited = new bool[vertexCount];
        var finishOrder = new Stack<int>(vertexCount);

        for (int i = 0; i < vertexCount; i++)
        {
            if (!visited[i])
            {
                DfsForward(i, graph, visited, finishOrder);
            }
        }

        // Pass 2: Traverse transpose graph in reverse finish order
        Array.Fill(visited, false);
        var components = new List<List<int>>();

        while (finishOrder.Count > 0)
        {
            int root = finishOrder.Pop();
            if (!visited[root])
            {
                var component = new List<int>();
                DfsTranspose(root, transpose, visited, component);
                components.Add(component);
            }
        }

        return components;
    }

    private static void DfsForward(int u, List<int>[] graph, bool[] visited, Stack<int> finishOrder)
    {
        visited[u] = true;
        foreach (int v in graph[u])
        {
            if (!visited[v])
            {
                DfsForward(v, graph, visited, finishOrder);
            }
        }
        finishOrder.Push(u);
    }

    private static void DfsTranspose(int u, List<int>[] transpose, bool[] visited, List<int> component)
    {
        visited[u] = true;
        component.Add(u);
        foreach (int v in transpose[u])
        {
            if (!visited[v])
            {
                DfsTranspose(v, transpose, visited, component);
            }
        }
    }
}
```

## Related Guide

- [Graphs Algorithms]({{< relref "graph-and-pathfinding" >}})
