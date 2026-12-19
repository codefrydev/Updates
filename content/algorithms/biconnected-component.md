---
title: "Biconnected component"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A biconnected component (block) is a maximal biconnected subgraph of an undirected graph, computable in linear O(V + E) time using Hopcroft–Tarjan depth-first search."
tags: ["Algorithms", "Graphs"]
keywords: ["Biconnected component", "Articulation Points", "Cut Vertex", "Hopcroft-Tarjan", "DFS"]
cover:
    image: "algorithms/covers/biconnected-component.png"
    alt: "Biconnected component algorithm thumbnail"
---

In an undirected graph $G = (V, E)$, a **biconnected component** (or **block**) is a maximal subgraph that remains connected after removing any single vertex. Equivalently, biconnected components partition the **edges** of $G$ into equivalence classes where two edges belong to the same class if and only if they lie on a common simple cycle (or are a single bridge edge).

Two blocks can share at most one vertex—an **articulation point** (or **cut vertex**), whose removal disconnects the graph. Together, the blocks and articulation points of a connected graph form a tree known as the **block-cut tree**.

## Hopcroft–Tarjan DFS Algorithm

{{< algo-sim algo="biconnected-component" family="graph" gif="../../algorithms/gifs/biconnected-component.gif" alt="Step-by-step visualization of Biconnected component" >}}

John Hopcroft and Robert Tarjan (1973) showed how to find all biconnected components and articulation points in a single depth-first search (DFS) pass by tracking two integer values per vertex $u$:

- **Discovery time** $\mathrm{tin}[u]$: the step counter when $u$ is first visited.
- **Low-link value** $\mathrm{low}[u]$: the smallest discovery time reachable from $u$'s DFS subtree using at most one back-edge:
  $$\mathrm{low}[u] = \min\Bigl(\mathrm{tin}[u],\; \min_{(u, w)\text{ back-edge}} \mathrm{tin}[w],\; \min_{(u, v)\text{ tree-edge}} \mathrm{low}[v]\Bigr)$$

### Identifying Blocks and Cut Vertices

Maintain an explicit stack of visited edges as DFS descends:

1. When traversing an unvisited tree edge $(u, v)$, push $(u, v)$ onto the edge stack and recurse on $v$.
2. When encountering a back-edge $(u, w)$ to an ancestor $w \ne \text{parent}(u)$ with $\mathrm{tin}[w] < \mathrm{tin}[u]$, push $(u, w)$ onto the edge stack and update $\mathrm{low}[u] \leftarrow \min(\mathrm{low}[u], \mathrm{tin}[w])$.
3. Upon returning from child $v$ to $u$:
   - Update $\mathrm{low}[u] \leftarrow \min(\mathrm{low}[u], \mathrm{low}[v])$.
   - **Block boundary check**: If $\mathrm{low}[v] \ge \mathrm{tin}[u]$, no vertex in $v$'s subtree can reach above $u$ without passing through $u$. Pop edges from the stack up to and including $(u, v)$—these edges form one complete **biconnected component**.
   - **Articulation point check**: $u$ is an articulation point if either:
     - $u$ is not the DFS root and $\mathrm{low}[v] \ge \mathrm{tin}[u]$ for some child $v$, or
     - $u$ is the DFS root and has at least two children in the DFS tree.

## Complexity and Applications

| Metric | Bound | Notes |
| --- | --- | --- |
| Time complexity | $O(V + E)$ | Single DFS pass; each edge is pushed and popped once |
| Space complexity | $O(V + E)$ | Recursion/DFS arrays ($O(V)$) plus edge stack ($O(E)$) |

- **Network reliability**: Identifies single points of failure (cut vertices and bridges) in communication, power, and transportation networks.
- **Planarity testing & graph drawing**: Decomposing a graph into biconnected components allows testing planarity and embedding each block independently.
- **2-connectivity queries**: The block-cut tree answers whether two vertices remain connected after removing any third vertex in $O(1)$ time (with LCA preprocessing).

## C# Implementation

The following C# implementation computes all biconnected components (as edge lists) and all articulation points of an undirected graph in $O(V + E)$ time.

```csharp
using System;
using System.Collections.Generic;

public sealed class BiconnectedComponents
{
    public static (List<List<(int U, int V)>> Blocks, HashSet<int> ArticulationPoints) Find(
        int vertexCount,
        IReadOnlyList<int>[] adj)
    {
        int[] tin = new int[vertexCount];
        int[] low = new int[vertexCount];
        Array.Fill(tin, -1);

        var edgeStack = new Stack<(int U, int V)>();
        var blocks = new List<List<(int U, int V)>>();
        var articulationPoints = new HashSet<int>();
        int timer = 0;

        void Dfs(int u, int parent)
        {
            tin[u] = low[u] = timer++;
            int children = 0;

            foreach (int v in adj[u])
            {
                if (v == parent) continue;

                if (tin[v] == -1)
                {
                    children++;
                    edgeStack.Push((u, v));
                    Dfs(v, u);

                    low[u] = Math.Min(low[u], low[v]);

                    if (low[v] >= tin[u])
                    {
                        if (parent != -1)
                            articulationPoints.Add(u);

                        var block = new List<(int, int)>();
                        while (true)
                        {
                            var edge = edgeStack.Pop();
                            block.Add(edge);
                            if (edge == (u, v)) break;
                        }
                        blocks.Add(block);
                    }
                }
                else if (tin[v] < tin[u])
                {
                    // Back-edge to an ancestor
                    edgeStack.Push((u, v));
                    low[u] = Math.Min(low[u], tin[v]);
                }
            }

            if (parent == -1 && children > 1)
                articulationPoints.Add(u);
        }

        for (int i = 0; i < vertexCount; i++)
        {
            if (tin[i] == -1)
                Dfs(i, -1);
        }

        return (blocks, articulationPoints);
    }

    public static void Main()
    {
        int n = 7;
        var adj = new List<int>[n];
        for (int i = 0; i < n; i++) adj[i] = new List<int>();

        void AddEdge(int u, int v)
        {
            adj[u].Add(v);
            adj[v].Add(u);
        }

        // Triangle (0,1,2) connected via cut vertex 2 to cycle (2,3,4,5) and bridge (4,6)
        AddEdge(0, 1); AddEdge(1, 2); AddEdge(2, 0);
        AddEdge(2, 3); AddEdge(3, 4); AddEdge(4, 5); AddEdge(5, 2);
        AddEdge(4, 6);

        var (blocks, cutVertices) = Find(n, adj);
        Console.WriteLine($"Articulation points: [{string.Join(", ", cutVertices)}]");
        for (int i = 0; i < blocks.Count; i++)
            Console.WriteLine($"Block {i + 1}: {string.Join(", ", blocks[i])}");
    }
}
```

## Related Guide

- [Graphs Algorithms]({{< relref "graph-and-pathfinding" >}})
