---
title: "Johnson's algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Johnson's algorithm finds all-pairs shortest paths in sparse directed graphs with negative edge weights (and no negative cycles) by combining Bellman-Ford reweighting with Dijkstra's algorithm."
tags: ["Algorithms", "Graphs"]
keywords: ["Johnson's algorithm", "Algorithms", "Graphs"]
cover:
    image: "algorithms/covers/johnsons-algorithm.png"
    alt: "Johnson's algorithm algorithm thumbnail"
---

**Johnson's algorithm** (Donald B. Johnson, 1977) computes shortest paths between **all pairs of vertices** in an edge-weighted directed graph $G = (V, E)$. It supports negative edge weights—provided no negative-weight cycles exist—and is asymptotically faster than the Floyd–Warshall algorithm on sparse graphs.

## How It Works

{{< algo-sim algo="johnsons-algorithm" family="graph" gif="../../algorithms/gifs/johnsons-algorithm.gif" alt="Step-by-step visualization of Johnson's algorithm" >}}

Dijkstra's algorithm is fast on sparse graphs but requires non-negative edge weights. Johnson's algorithm uses **Bellman–Ford** once to compute vertex potentials $h(v)$ that reweight all edges to be non-negative while preserving shortest paths:

1. **Augment the graph**: Add a temporary source vertex $q$ with a $0$-weight directed edge $(q, v)$ to every vertex $v \in V$.
2. **Compute potentials**: Run the **Bellman–Ford algorithm** from $q$ to find the shortest-path distance $h(v) = \delta(q, v)$ for every $v \in V$. If Bellman–Ford detects a negative-weight cycle, terminate.
3. **Reweight edges**: Replace each edge weight $w(u, v)$ with:
   $$w'(u, v) = w(u, v) + h(u) - h(v)$$
   By the triangle inequality, $h(v) \le h(u) + w(u, v)$, so $w'(u, v) \ge 0$ for every edge. Furthermore, for any path $p = (v_0, v_1, \dots, v_k)$, the intermediate potentials telescope:
   $$w'(p) = w(p) + h(v_0) - h(v_k)$$
   Because $h(v_0) - h(v_k)$ depends only on the endpoints, a path is shortest under $w'$ if and only if it is shortest under $w$.
4. **Run Dijkstra**: Remove $q$ and run **Dijkstra's algorithm** from each vertex $s \in V$ on the non-negative graph $(V, E, w')$ to obtain $d'(s, t)$.
5. **Restore original distances**: Recover the true shortest-path distances via:
   $$d(s, t) = d'(s, t) - h(s) + h(t)$$

## Complexity

| Step | Time Complexity |
| :--- | :--- |
| **Bellman–Ford (from $q$)** | $O(\lvert V \rvert \lvert E \rvert)$ |
| **$\lvert V \rvert$ runs of Dijkstra (Fibonacci heap)** | $O(\lvert V \rvert^2 \log \lvert V \rvert + \lvert V \rvert \lvert E \rvert)$ |
| **$\lvert V \rvert$ runs of Dijkstra (Binary heap)** | $O(\lvert V \rvert \lvert E \rvert \log \lvert V \rvert)$ |

- **Space complexity**: $O(\lvert V \rvert^2)$ to store the all-pairs distance matrix (or $O(\lvert V \rvert + \lvert E \rvert)$ if streaming rows).
- **Comparison with Floyd–Warshall**: Floyd–Warshall takes $\Theta(\lvert V \rvert^3)$ time regardless of edge density, so Johnson's algorithm is preferable whenever $\lvert E \rvert = o(\lvert V \rvert^2 / \log \lvert V \rvert)$.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public static class JohnsonsAlgorithm
{
    public readonly record struct Edge(int To, long Weight);

    public static long[,]? AllPairsShortestPaths(int vertexCount, IReadOnlyList<(int From, int To, long Weight)> edges)
    {
        // Step 1 & 2: Bellman-Ford from virtual vertex (index vertexCount) to compute potentials h[]
        var h = new long[vertexCount]; // Initialized to 0, equivalent to 0-weight edges from virtual source q
        for (int i = 0; i < vertexCount - 1; i++)
        {
            bool updated = false;
            foreach (var (u, v, w) in edges)
            {
                if (h[u] + w < h[v])
                {
                    h[v] = h[u] + w;
                    updated = true;
                }
            }
            if (!updated) break;
        }

        // Check for negative-weight cycles
        foreach (var (u, v, w) in edges)
        {
            if (h[u] + w < h[v])
            {
                return null; // Negative cycle detected
            }
        }

        // Step 3: Build reweighted adjacency list
        var adj = new List<Edge>[vertexCount];
        for (int i = 0; i < vertexCount; i++) adj[i] = new List<Edge>();
        foreach (var (u, v, w) in edges)
        {
            long reweighted = w + h[u] - h[v];
            adj[u].Add(new Edge(v, reweighted));
        }

        // Step 4 & 5: Run Dijkstra from every vertex and restore original distances
        var distMatrix = new long[vertexCount, vertexCount];
        var pq = new PriorityQueue<int, long>();

        for (int s = 0; s < vertexCount; s++)
        {
            var dist = new long[vertexCount];
            Array.Fill(dist, long.MaxValue);
            dist[s] = 0;
            pq.Enqueue(s, 0);

            while (pq.TryDequeue(out int u, out long d))
            {
                if (d > dist[u]) continue;

                foreach (var edge in adj[u])
                {
                    long nextDist = d + edge.Weight;
                    if (nextDist < dist[edge.To])
                    {
                        dist[edge.To] = nextDist;
                        pq.Enqueue(edge.To, nextDist);
                    }
                }
            }

            for (int t = 0; t < vertexCount; t++)
            {
                distMatrix[s, t] = dist[t] == long.MaxValue
                    ? long.MaxValue
                    : dist[t] - h[s] + h[t];
            }
        }

        return distMatrix;
    }
}
```

## Related Guide

- [Graphs Algorithms]({{< relref "graph-and-pathfinding" >}})
