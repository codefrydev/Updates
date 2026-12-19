---
title: "Maximum flow problem"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The maximum flow problem seeks the greatest feasible flow from a source to a sink in a capacitated directed network, dual to the minimum s-t cut."
tags: ["Algorithms", "Graphs"]
keywords: ["Maximum flow problem", "Algorithms", "Graphs"]
cover:
    image: "algorithms/covers/maximum-flow-problem.png"
    alt: "Maximum flow problem algorithm thumbnail"
---

In combinatorial optimization and graph theory, the **maximum flow problem** asks for the largest possible flow rate that can be routed from a designated **source** vertex $s$ to a **sink** vertex $t$ through a capacitated directed network without exceeding any edge capacity.

By the **max-flow min-cut theorem**, the maximum value of an $s$-$t$ flow equals the minimum total capacity of an $s$-$t$ cut (a partition of vertices separating $s$ from $t$).

## Formal Definition

{{< algo-sim algo="maximum-flow-problem" family="graph" gif="../../algorithms/gifs/maximum-flow-problem.gif" alt="Step-by-step visualization of Maximum flow problem" >}}

Let $N = (V, E)$ be a directed flow network with source $s \in V$, sink $t \in V$, and edge capacities $c: E \to \mathbb{R}_{\ge 0}$. A **feasible flow** is a function $f: V \times V \to \mathbb{R}$ satisfying:

1. **Capacity constraint:** $f(u, v) \le c(u, v)$ for all $(u, v) \in E$.
2. **Skew symmetry:** $f(u, v) = -f(v, u)$ for all $u, v \in V$.
3. **Flow conservation:** For every intermediate vertex $v \in V \setminus \{s, t\}$, net flow is zero:

$$\sum_{u \in V} f(u, v) = 0$$

The **value** of the flow $f$ is the net flow leaving the source (equivalently, entering the sink):

$$\lvert f \rvert = \sum_{v \in V} f(s, v) = \sum_{u \in V} f(u, t)$$

The objective is to find a feasible flow $f^*$ maximizing $\lvert f \rvert$.

### Residual Network and Augmenting Paths

Given a flow $f$, the **residual capacity** of a pair $(u, v)$ is $c_f(u, v) = c(u, v) - f(u, v)$. Edges with $c_f(u, v) > 0$ form the **residual network** $N_f$. An **augmenting path** is a simple $s$-$t$ path in $N_f$; pushing flow along such a path increases $\lvert f \rvert$ while preserving feasibility (including canceling previously routed flow via backward residual edges).

### Integral Flow Theorem

If every edge capacity $c(u, v)$ is an integer, then there exists an optimal flow $f^*$ in which $f^*(u, v) \in \mathbb{Z}$ for every edge. This property is essential when max-flow is used to solve discrete combinatorial problems such as bipartite matching.

## Algorithm Complexity Comparison

Here $V = \lvert V \rvert$, $E = \lvert E \rvert$, $F = \lvert f^* \rvert$ is the maximum flow value, and $U = \max_{(u,v) \in E} c(u, v)$ is the largest integer capacity.

| Algorithm | Time Complexity | Approach |
| :--- | :--- | :--- |
| Ford–Fulkerson | $O(E \cdot F)$ | Arbitrary augmenting paths in $N_f$ |
| Edmonds–Karp | $O(V E^2)$ | Shortest augmenting paths (BFS) |
| Dinic's Algorithm | $O(V^2 E)$ | Level graph + blocking flows |
| Dinic (unit capacities) | $O(E \min(V^{2/3}, E^{1/2}))$ | Level graph + blocking flows |
| Push–Relabel (FIFO) | $O(V^3)$ | Preflow + height labels |
| Push–Relabel (Highest Label) | $O(V^2 \sqrt{E})$ | Preflow + highest active vertex |
| Orlin's Algorithm | $O(V E)$ | Strongly polynomial compaction |
| Chen et al. (2022/2023) | $O(E^{1+o(1)})$ | Interior-point + dynamic data structures |

In practice, **Dinic's algorithm** and **Highest-Label Push–Relabel** (with gap heuristic and global relabeling) are the most widely used general-purpose solvers.

## Common Reductions and Applications

- **Multi-source / Multi-sink:** Connect a supersource $S$ to all sources and all sinks to a supersink $T$ with $\infty$ capacity.
- **Vertex Capacities:** Split each vertex $v$ into $v_{\text{in}}$ and $v_{\text{out}}$ joined by an edge of capacity $c(v)$.
- **Maximum Bipartite Matching:** Direct edges from part $X$ to $Y$ with capacity $1$, add $s \to X$ and $Y \to t$ with capacity $1$.
- **Minimum Path Cover in a DAG:** Reduces to maximum bipartite matching over split vertices $(u_{\text{out}}, v_{\text{in}})$.
- **Image Segmentation (Graph Cuts):** Models foreground/background pixel likelihoods as $s$- and $t$-edges and boundary penalties as pairwise edges; a minimum $s$-$t$ cut yields the optimal segmentation.
- **Circulation with Demands:** Connect supply nodes to $s$ and demand nodes to $t$; a feasible circulation exists iff the max flow saturates all demand edges.

## C# Implementation (Dinic's Algorithm)

```csharp
using System;
using System.Collections.Generic;

namespace Algorithms.Graphs;

public sealed class DinicMaxFlow
{
    private sealed class Edge(int to, int rev, long capacity)
    {
        public int To { get; } = to;
        public int Rev { get; } = rev;
        public long Capacity { get; set; } = capacity;
    }

    private readonly List<Edge>[] _graph;
    private readonly int[] _level;
    private readonly int[] _ptr;

    public DinicMaxFlow(int vertexCount)
    {
        _graph = new List<Edge>[vertexCount];
        for (int i = 0; i < vertexCount; i++)
            _graph[i] = new List<Edge>();

        _level = new int[vertexCount];
        _ptr = new int[vertexCount];
    }

    public void AddEdge(int from, int to, long capacity)
    {
        var forward = new Edge(to, _graph[to].Count, capacity);
        var backward = new Edge(from, _graph[from].Count, 0);
        _graph[from].Add(forward);
        _graph[to].Add(backward);
    }

    public long MaxFlow(int source, int sink)
    {
        long totalFlow = 0;

        while (BuildLevelGraph(source, sink))
        {
            Array.Clear(_ptr);
            long pushed;
            while ((pushed = SendBlockingFlow(source, sink, long.MaxValue)) > 0)
            {
                totalFlow += pushed;
            }
        }

        return totalFlow;
    }

    private bool BuildLevelGraph(int source, int sink)
    {
        Array.Fill(_level, -1);
        var queue = new Queue<int>();
        _level[source] = 0;
        queue.Enqueue(source);

        while (queue.Count > 0)
        {
            int u = queue.Dequeue();
            foreach (var edge in _graph[u])
            {
                if (edge.Capacity > 0 && _level[edge.To] < 0)
                {
                    _level[edge.To] = _level[u] + 1;
                    queue.Enqueue(edge.To);
                }
            }
        }

        return _level[sink] >= 0;
    }

    private long SendBlockingFlow(int u, int sink, long pushed)
    {
        if (pushed == 0 || u == sink)
            return pushed;

        for (; _ptr[u] < _graph[u].Count; _ptr[u]++)
        {
            var edge = _graph[u][_ptr[u]];
            if (edge.Capacity <= 0 || _level[edge.To] != _level[u] + 1)
                continue;

            long tr = SendBlockingFlow(edge.To, sink, Math.Min(pushed, edge.Capacity));
            if (tr <= 0)
                continue;

            edge.Capacity -= tr;
            _graph[edge.To][edge.Rev].Capacity += tr;
            return tr;
        }

        return 0;
    }
}
```

## Related Guide

- [Graphs Algorithms]({{< relref "graph-and-pathfinding" >}})
