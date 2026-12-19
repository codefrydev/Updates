---
title: "Cuthill–McKee algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The Cuthill–McKee (CM) and Reverse Cuthill–McKee (RCM) algorithms reorder sparse symmetric matrices using a degree-sorted breadth-first search to minimize bandwidth and fill-in."
tags: ["Algorithms", "Graphs"]
keywords: ["Cuthill–McKee algorithm", "Algorithms", "Graphs"]
cover:
    image: "algorithms/covers/cuthill-mckee-algorithm.png"
    alt: "Cuthill–McKee algorithm algorithm thumbnail"
---

The **Cuthill–McKee algorithm (CM)**, proposed by Elizabeth Cuthill and James McKee (1969), is a graph-relabeling algorithm that permutes the rows and columns of a sparse symmetric matrix $A$ to reduce its **bandwidth**—clustering non-zero entries close to the main diagonal.

Its standard variant, **Reverse Cuthill–McKee (RCM)** (George and Liu, 1971), simply reverses the CM permutation. Reversing the ordering preserves the same bandwidth while typically producing significantly less **fill-in** (new non-zero entries) during Cholesky or LU factorization.

## Bandwidth and Level Structures

{{< algo-sim algo="cuthill-mckee-algorithm" family="graph" gif="../../algorithms/gifs/cuthill-mckee-algorithm.gif" alt="Step-by-step visualization of Cuthill–McKee algorithm" >}}

Given an $n \times n$ symmetric matrix $A$, define its adjacency graph $G = (V, E)$ where $(u, v) \in E$ iff $A_{uv} \neq 0$ and $u \neq v$. The **bandwidth** of $A$ under a vertex ordering $\pi$ is:

$$
\beta(A) = \max_{A_{ij} \neq 0} \lvert \pi(i) - \pi(j) \rvert
$$

Minimizing bandwidth is NP-complete in general, so CM/RCM uses a fast greedy breadth-first search (BFS) heuristic to construct a narrow **level structure**.

## How the Algorithm Works

For each connected component of $G$:

1. **Choose a Starting Vertex:** Pick an unvisited vertex $s$ of minimum degree (ideally a **pseudo-peripheral** vertex found by running a preliminary BFS to locate a vertex of maximum eccentricity and minimum degree).
2. **Breadth-First Traversal with Degree Ordering:** Initialize the result list $R = [s]$ and mark $s$ visited. While iterating through $R$ with a queue pointer:
   - Collect all unvisited neighbors of the current vertex $u$.
   - Sort these neighbors in ascending order of their **degree** $\deg(v)$.
   - Append them to $R$ and mark them visited.
3. **Reverse (for RCM):** Reverse the final permutation $R \leftarrow \text{reverse}(R)$.

Sorting neighbors by minimum degree keeps low-degree boundary nodes at the edges of each level and prevents high-degree hubs from prematurely widening the wavefront.

## Complexity and Properties

- **Time Complexity:** $O(\lvert V \rvert + \lvert E \rvert \log \Delta)$, where $\Delta$ is the maximum vertex degree (dominated by sorting each vertex's adjacency list; if degrees are bounded or bucket-sorted, $O(\lvert V \rvert + \lvert E \rvert)$).
- **Space Complexity:** $O(\lvert V \rvert + \lvert E \rvert)$ for the graph and visited array.
- **Disconnected Graphs:** Repeating the procedure for every unvisited component handles disconnected sparse matrices seamlessly.

## C# Implementation

The following C# implementation computes both the Cuthill–McKee and Reverse Cuthill–McKee permutations for an undirected graph (symmetric sparse matrix sparsity pattern), including a pseudo-peripheral start-node heuristic.

```csharp
using System;
using System.Collections.Generic;

public static class CuthillMckee
{
    /// <summary>
    /// Computes the Reverse Cuthill–McKee (RCM) permutation of an undirected graph.
    /// Returns an array perm where perm[newIndex] = oldIndex.
    /// </summary>
    public static int[] ReverseCuthillMckee(IReadOnlyList<int>[] adjacency)
    {
        int[] cm = CuthillMckeeOrder(adjacency);
        Array.Reverse(cm);
        return cm;
    }

    /// <summary>
    /// Computes the Cuthill–McKee (CM) permutation of an undirected graph.
    /// </summary>
    public static int[] CuthillMckeeOrder(IReadOnlyList<int>[] adjacency)
    {
        int n = adjacency.Length;
        var visited = new bool[n];
        var order = new List<int>(n);

        for (int i = 0; i < n; i++)
        {
            if (visited[i]) continue;

            int start = FindPseudoPeripheral(adjacency, i, visited);
            BfsComponent(adjacency, start, visited, order);
        }

        return order.ToArray();
    }

    private static int FindPseudoPeripheral(IReadOnlyList<int>[] adj, int seed, bool[] globalVisited)
    {
        int n = adj.Length;
        int current = seed;
        int prevDepth = -1;

        while (true)
        {
            var dist = new int[n];
            Array.Fill(dist, -1);
            var queue = new Queue<int>();
            queue.Enqueue(current);
            dist[current] = 0;

            int maxDist = 0;
            var lastLevel = new List<int>();

            while (queue.Count > 0)
            {
                int u = queue.Dequeue();
                if (dist[u] > maxDist)
                {
                    maxDist = dist[u];
                    lastLevel.Clear();
                }
                lastLevel.Add(u);

                foreach (int v in adj[u])
                {
                    if (!globalVisited[v] && dist[v] == -1)
                    {
                        dist[v] = dist[u] + 1;
                        queue.Enqueue(v);
                    }
                }
            }

            if (maxDist <= prevDepth)
                return current;

            prevDepth = maxDist;
            // Pick minimum-degree vertex in the deepest level
            int best = lastLevel[0];
            foreach (int v in lastLevel)
                if (adj[v].Count < adj[best].Count)
                    best = v;

            current = best;
        }
    }

    private static void BfsComponent(
        IReadOnlyList<int>[] adj,
        int start,
        bool[] visited,
        List<int> order)
    {
        var queue = new Queue<int>();
        var neighbors = new List<int>();

        visited[start] = true;
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            int u = queue.Dequeue();
            order.Add(u);

            neighbors.Clear();
            foreach (int v in adj[u])
            {
                if (!visited[v])
                {
                    visited[v] = true;
                    neighbors.Add(v);
                }
            }

            neighbors.Sort((a, b) => adj[a].Count.CompareTo(adj[b].Count));
            foreach (int v in neighbors)
                queue.Enqueue(v);
        }
    }
}
```

## Applications

- **Finite Element Analysis (FEA) & CFD:** Reordering stiffness and Laplacian matrices before banded Cholesky or ILU preconditioners.
- **Cache Locality:** Grouping connected mesh vertices together in memory improves spatial locality during sparse matrix-vector multiplication (SpMV).

## Related Guide

- [Graphs Algorithms]({{< relref "graph-and-pathfinding" >}})
