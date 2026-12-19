---
title: "Flow network"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Directed capacitated graphs modeling conservation of flow from source to sink, residual networks, and the max-flow min-cut theorem."
tags: ["Algorithms", "Graphs"]
keywords: ["Flow network", "Max flow", "Min cut", "Residual graph", "Augmenting path", "Algorithms", "Graphs"]
cover:
    image: "algorithms/covers/flow-network.png"
    alt: "Flow network algorithm thumbnail"
---

A **flow network** is a directed graph $G = (V, E)$ with a nonnegative capacity $c(u, v) \ge 0$ on each edge $(u, v) \in E$, a distinguished **source** vertex $s \in V$, and a distinguished **sink** vertex $t \in V$. Flow networks model transportation, routing, bipartite matching, image segmentation, and supply-chain allocation.

## Formal Constraints

{{< algo-sim algo="flow-network" family="graph" gif="../../algorithms/gifs/flow-network.gif" alt="Step-by-step visualization of Flow network" >}}

A feasible $s$–$t$ flow is a function $f : V \times V \to \mathbb{R}$ satisfying three axioms:

1. **Capacity constraint**: $f(u, v) \le c(u, v)$ for all $u, v \in V$.
2. **Skew symmetry**: $f(u, v) = -f(v, u)$ for all $u, v \in V$.
3. **Flow conservation**: For every intermediate vertex $v \in V \setminus \{s, t\}$, net flow is zero:
   $$
   \sum_{w \in V} f(w, v) - \sum_{w \in V} f(v, w) = 0
   $$

The **value** of a flow $f$ is the total net flow leaving the source (equivalently, entering the sink):

$$
\lvert f \rvert = \sum_{v \in V} f(s, v) = \sum_{u \in V} f(u, t)
$$

## Residual Networks and Augmenting Paths

Given a flow $f$, the **residual capacity** of an edge $(u, v)$ is:

$$
c_f(u, v) = c(u, v) - f(u, v)
$$

The **residual network** $G_f = (V, E_f)$ contains all edges with $c_f(u, v) > 0$. Notice that even if $(v, u) \notin E$ originally, positive flow $f(u, v) > 0$ creates a backward residual edge $(v, u) \in E_f$ with capacity $c_f(v, u) = f(u, v)$, allowing algorithms to cancel previously routed flow.

An **augmenting path** is a simple $s \leadsto t$ path in $G_f$. Pushing $\Delta = \min_{(u,v) \in P} c_f(u, v)$ units of flow along $P$ increases $\lvert f \rvert$ by $\Delta$.

### Max-Flow Min-Cut Theorem

An $s$–$t$ cut $(A, B)$ partitions $V$ with $s \in A$ and $t \in B$, with cut capacity $c(A, B) = \sum_{u \in A, v \in B} c(u, v)$. The **Max-Flow Min-Cut Theorem** states that the following three conditions are equivalent:

1. $f$ is a maximum flow in $G$.
2. The residual network $G_f$ contains no augmenting path from $s$ to $t$.
3. $\lvert f \rvert = c(A, B)$ for some $s$–$t$ cut $(A, B)$ (namely, $A$ is the set of vertices reachable from $s$ in $G_f$).

## Flow Problem Variants

| Problem | Objective / Extension | Typical Complexity |
| :--- | :--- | :--- |
| **Maximum Flow** | Maximize $\lvert f \rvert$ from $s$ to $t$ | $O(V E^2)$ (Edmonds–Karp) / $O(V^2 E)$ (Dinic) |
| **Minimum-Cost Flow** | Minimize $\sum_{(u,v)} k(u, v) f(u, v)$ for target flow $F$ | Polynomial (Successive Shortest Path / Cycle Canceling) |
| **Circulation with Demands** | Lower bounds $\ell(u, v) \le f(u, v) \le c(u, v)$ | Reducible to standard Max Flow |
| **Multi-Commodity Flow** | Route multiple $(s_i, t_i)$ commodities sharing capacities | Polynomial via LP (NP-hard if integral) |

## C# Implementation

The following C# implementation models a flow network with explicit residual edges and computes both the maximum flow and the corresponding minimum $s$–$t$ cut using the Edmonds–Karp algorithm.

```csharp
using System;
using System.Collections.Generic;

public sealed class FlowNetwork
{
    public sealed class Edge
    {
        public int To { get; }
        public int ReverseIndex { get; }
        public int Capacity { get; }
        public int Flow { get; set; }
        public int ResidualCapacity => Capacity - Flow;

        public Edge(int to, int reverseIndex, int capacity)
        {
            To = to;
            ReverseIndex = reverseIndex;
            Capacity = capacity;
        }
    }

    private readonly List<Edge>[] _adj;
    public int VertexCount { get; }

    public FlowNetwork(int vertexCount)
    {
        VertexCount = vertexCount;
        _adj = new List<Edge>[vertexCount];
        for (int i = 0; i < vertexCount; i++) _adj[i] = new List<Edge>();
    }

    public void AddEdge(int from, int to, int capacity)
    {
        if (capacity < 0) throw new ArgumentOutOfRangeException(nameof(capacity));
        var forward = new Edge(to, _adj[to].Count, capacity);
        var backward = new Edge(from, _adj[from].Count, 0);
        _adj[from].Add(forward);
        _adj[to].Add(backward);
    }

    public int MaxFlow(int source, int sink)
    {
        int totalFlow = 0;
        var parentVertex = new int[VertexCount];
        var parentEdge = new Edge?[VertexCount];

        while (true)
        {
            Array.Fill(parentVertex, -1);
            parentVertex[source] = source;
            var queue = new Queue<int>();
            queue.Enqueue(source);

            while (queue.Count > 0 && parentVertex[sink] == -1)
            {
                int u = queue.Dequeue();
                foreach (Edge e in _adj[u])
                {
                    if (parentVertex[e.To] == -1 && e.ResidualCapacity > 0)
                    {
                        parentVertex[e.To] = u;
                        parentEdge[e.To] = e;
                        queue.Enqueue(e.To);
                    }
                }
            }

            if (parentVertex[sink] == -1) break; // No augmenting path

            int bottleneck = int.MaxValue;
            for (int v = sink; v != source; v = parentVertex[v])
            {
                bottleneck = Math.Min(bottleneck, parentEdge[v]!.ResidualCapacity);
            }

            for (int v = sink; v != source; v = parentVertex[v])
            {
                Edge forward = parentEdge[v]!;
                Edge backward = _adj[forward.To][forward.ReverseIndex];
                forward.Flow += bottleneck;
                backward.Flow -= bottleneck;
            }

            totalFlow += bottleneck;
        }

        return totalFlow;
    }

    public bool[] MinCutReachableFromSource(int source)
    {
        var visited = new bool[VertexCount];
        var queue = new Queue<int>();
        visited[source] = true;
        queue.Enqueue(source);

        while (queue.Count > 0)
        {
            int u = queue.Dequeue();
            foreach (Edge e in _adj[u])
            {
                if (!visited[e.To] && e.ResidualCapacity > 0)
                {
                    visited[e.To] = true;
                    queue.Enqueue(e.To);
                }
            }
        }
        return visited;
    }

    public static void Main()
    {
        var net = new FlowNetwork(6);
        net.AddEdge(0, 1, 16);
        net.AddEdge(0, 2, 13);
        net.AddEdge(1, 2, 10);
        net.AddEdge(1, 3, 12);
        net.AddEdge(2, 1, 4);
        net.AddEdge(2, 4, 14);
        net.AddEdge(3, 2, 9);
        net.AddEdge(3, 5, 20);
        net.AddEdge(4, 3, 7);
        net.AddEdge(4, 5, 4);

        int maxFlow = net.MaxFlow(0, 5);
        Console.WriteLine($"Max flow: {maxFlow}"); // 23
    }
}
```

## Related Guide

- [Graphs Algorithms]({{< relref "graph-and-pathfinding" >}})
