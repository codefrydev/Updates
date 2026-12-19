---
title: "Edmonds–Karp algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "An implementation of the Ford–Fulkerson method that uses Breadth-First Search to find shortest augmenting paths in O(|V||E|²) time."
tags: ["Algorithms", "Graphs"]
keywords: ["Edmonds–Karp algorithm", "Algorithms", "Graphs"]
cover:
    image: "algorithms/covers/edmonds-karp-algorithm.png"
    alt: "Edmonds–Karp algorithm algorithm thumbnail"
---

The **Edmonds–Karp algorithm** is a concrete specialization of the Ford–Fulkerson method for computing the **maximum flow** in a directed flow network $G = (V, E)$ with source $s$, sink $t$, and edge capacities $c(u, v) \ge 0$. By always choosing the **shortest** augmenting path (in number of edges) via Breadth-First Search (BFS), it guarantees polynomial running time independent of edge capacities.

## How It Works

{{< algo-sim algo="edmonds-karp-algorithm" family="graph" gif="../../algorithms/gifs/edmonds-karp-algorithm.gif" alt="Step-by-step visualization of Edmonds–Karp algorithm" >}}

Given a flow network, the algorithm maintains a **residual network** $G_f$ where each edge $(u, v)$ has residual capacity:

$$c_f(u, v) = c(u, v) - f(u, v)$$

and a corresponding reverse edge $(v, u)$ with residual capacity $f(u, v)$ to allow "pushing back" previously sent flow.

1. Initialize flow $f(u, v) = 0$ on all edges.
2. Run **BFS** from $s$ to $t$ in $G_f$, traversing only edges with $c_f(u, v) > 0$.
3. If $t$ is unreachable, terminate; by the **Max-Flow Min-Cut Theorem**, the current flow is maximum.
4. Otherwise, find the bottleneck capacity along the discovered shortest path $P$:
   $$\Delta = \min_{(u, v) \in P} c_f(u, v)$$
5. Augment $f$ by $\Delta$ along every edge in $P$ (and subtract $\Delta$ from the reverse edges), then repeat from step 2.

## Complexity & Properties

- **Time Complexity**: $O(\lvert V \rvert \lvert E \rvert^2)$.
  - Each BFS takes $O(\lvert E \rvert)$ time.
  - Because shortest-path distances $\delta_f(s, v)$ in the residual graph never decrease after an augmentation, each edge can become the bottleneck (critical edge) at most $\lvert V \rvert / 2$ times. Across $\lvert E \rvert$ edges, there are at most $O(\lvert V \rvert \lvert E \rvert)$ augmentations.
- **Space Complexity**: $O(\lvert V \rvert + \lvert E \rvert)$ for the adjacency list, BFS queue, and parent pointers.
- **Trade-offs**:
  - Unlike generic Ford–Fulkerson (which can take $O(\lvert E \rvert \cdot f^*)$ time or even fail to terminate on irrational capacities), Edmonds–Karp is strongly polynomial.
  - For dense graphs or large networks, **Dinic's algorithm** ($O(\lvert V \rvert^2 \lvert E \rvert)$) or **Push-Relabel** algorithms are faster in practice because they batch multiple augmenting paths per level graph.

## C# Implementation

Below is a complete, idiomatic C# implementation using an adjacency list with explicit reverse-edge references.

```csharp
using System;
using System.Collections.Generic;

public sealed class EdmondsKarpMaxFlow
{
    private sealed class Edge
    {
        public int To { get; }
        public long Capacity { get; }
        public long Flow { get; set; }
        public Edge Reverse { get; set; } = null!;

        public Edge(int to, long capacity)
        {
            To = to;
            Capacity = capacity;
        }

        public long ResidualCapacity => Capacity - Flow;
    }

    private readonly List<Edge>[] _adj;

    public EdmondsKarpMaxFlow(int vertexCount)
    {
        _adj = new List<Edge>[vertexCount];
        for (int i = 0; i < vertexCount; i++)
        {
            _adj[i] = new List<Edge>();
        }
    }

    public void AddEdge(int from, int to, long capacity)
    {
        var forward = new Edge(to, capacity);
        var backward = new Edge(from, 0) { Reverse = forward };
        forward.Reverse = backward;

        _adj[from].Add(forward);
        _adj[to].Add(backward);
    }

    public long ComputeMaxFlow(int source, int sink)
    {
        long totalFlow = 0;
        var parentEdge = new Edge?[_adj.Length];
        var queue = new Queue<int>();

        while (true)
        {
            Array.Fill(parentEdge, null);
            queue.Clear();
            queue.Enqueue(source);

            while (queue.Count > 0 && parentEdge[sink] is null)
            {
                int u = queue.Dequeue();
                foreach (Edge edge in _adj[u])
                {
                    if (parentEdge[edge.To] is null && edge.To != source && edge.ResidualCapacity > 0)
                    {
                        parentEdge[edge.To] = edge;
                        queue.Enqueue(edge.To);
                    }
                }
            }

            if (parentEdge[sink] is null)
            {
                break; // No augmenting path remains.
            }

            // Find bottleneck capacity along the shortest augmenting path.
            long bottleneck = long.MaxValue;
            for (int v = sink; v != source; v = parentEdge[v]!.Reverse.To)
            {
                bottleneck = Math.Min(bottleneck, parentEdge[v]!.ResidualCapacity);
            }

            // Update residual capacities.
            for (int v = sink; v != source; v = parentEdge[v]!.Reverse.To)
            {
                Edge e = parentEdge[v]!;
                e.Flow += bottleneck;
                e.Reverse.Flow -= bottleneck;
            }

            totalFlow += bottleneck;
        }

        return totalFlow;
    }
}
```

## Related Guide

- [Graphs Algorithms]({{< relref "graph-and-pathfinding" >}})
