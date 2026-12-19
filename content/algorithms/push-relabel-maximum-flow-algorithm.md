---
title: "Push–relabel maximum flow algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Maximum flow algorithm that maintains a preflow and height labels to push excess flow locally toward the sink."
tags: ["Algorithms", "Graphs"]
keywords: ["Push–relabel maximum flow algorithm", "Algorithms", "Graphs"]
cover:
    image: "algorithms/covers/push-relabel-maximum-flow-algorithm.png"
    alt: "Push–relabel maximum flow algorithm algorithm thumbnail"
---

The **push–relabel algorithm** (also called the **preflow–push algorithm**) computes the maximum flow from a source $s$ to a sink $t$ in a directed capacitated network $G = (V, E)$ with capacity function $c : V \times V \to \mathbb{R}_{\ge 0}$. Unlike augmenting-path methods (such as Ford–Fulkerson or Edmonds–Karp) that send flow along global $s$–$t$ paths, push–relabel operates **locally**: it relaxes flow conservation during execution by maintaining a **preflow** and pushes excess flow downhill according to integer vertex heights.

## Definitions and Invariants

{{< algo-sim algo="push-relabel-maximum-flow-algorithm" family="graph" gif="../../algorithms/gifs/push-relabel-maximum-flow-algorithm.gif" alt="Step-by-step visualization of Push–relabel maximum flow algorithm" >}}

For a preflow $f : V \times V \to \mathbb{R}$:

- **Capacity and skew symmetry:** $f(u, v) \le c(u, v)$ and $f(u, v) = -f(v, u)$.
- **Excess:** $e(u) = \sum_{v \in V} f(v, u) \ge 0$ for all $u \in V \setminus \{s\}$. A vertex $u \notin \{s, t\}$ with $e(u) > 0$ is **active**.
- **Residual capacity:** $c_f(u, v) = c(u, v) - f(u, v)$. The residual network $G_f = (V, E_f)$ consists of edges with $c_f(u, v) > 0$.
- **Valid height labeling:** A function $h : V \to \mathbb{Z}_{\ge 0}$ is valid if:

$$\begin{aligned}
h(s) &= \lvert V \rvert, \qquad h(t) = 0, \cr
h(u) &\le h(v) + 1 \quad \text{for every } (u, v) \in E_f.
\end{aligned}$$

Because $h(u)$ lower-bounds the unweighted shortest-path distance from $u$ to $t$ in $G_f$, and $h(s) = \lvert V \rvert$ while any simple path has at most $\lvert V \rvert - 1$ edges, a valid labeling guarantees **no $s$–$t$ augmenting path exists** in $G_f$.

## Operations

1. **Initialize:** Set $h(s) = \lvert V \rvert$ and $h(v) = 0$ for $v \neq s$. Saturate every outgoing edge $(s, v)$ from the source by sending $c(s, v)$ units of flow, creating initial excess at $s$'s neighbors.
2. **Push $(u, v)$:** Applicable when $u$ is active, $c_f(u, v) > 0$, and $(u, v)$ is **admissible** ($h(u) = h(v) + 1$). Push $\Delta = \min(e(u), c_f(u, v))$ units of flow from $u$ to $v$. A push is *saturating* if $\Delta = c_f(u, v)$ and *non-saturating* if $\Delta = e(u)$.
3. **Relabel $(u)$:** Applicable when $u$ is active and has no admissible outgoing residual edges. Increase $h(u)$ to:

$$h(u) = 1 + \min\{\, h(v) : (u, v) \in E_f \,\}.$$

When no active vertices remain, $e(u) = 0$ for all $u \notin \{s, t\}$, so the preflow is a valid flow. Combined with the valid labeling invariant (no $s$–$t$ path in $G_f$), the max-flow min-cut theorem implies the resulting flow is maximum.

## Complexity

| Variant | Time Complexity | Notes |
| :--- | :--- | :--- |
| **Generic push–relabel** | $O(\lvert V \rvert^2 \lvert E \rvert)$ | Arbitrary selection of active vertices |
| **FIFO / Relabel-to-front** | $O(\lvert V \rvert^3)$ | Processes active vertices in a queue or topological list |
| **Highest-label selection** | $O(\lvert V \rvert^2 \sqrt{\lvert E \rvert})$ | Always discharges an active vertex of maximum height |
| **Dynamic trees (Sleator–Tarjan)** | $O\bigl(\lvert V \rvert \lvert E \rvert \log(\lvert V \rvert^2 / \lvert E \rvert)\bigr)$ | Theoretical improvement; higher constant factor |

In practice, highest-label push–relabel paired with **gap heuristic** and **global relabeling** is among the fastest known maximum-flow solvers, especially on dense graphs.

## C# Implementation

Below is a FIFO push–relabel implementation using adjacency lists and current-arc pointers (`nextEdge`) for $O(\lvert V \rvert^3)$ worst-case time:

```csharp
using System;
using System.Collections.Generic;

public sealed class PushRelabelMaxFlow
{
    private sealed class Edge
    {
        public int To { get; }
        public int Rev { get; }
        public long Capacity { get; }
        public long Flow { get; set; }

        public Edge(int to, int rev, long capacity)
        {
            To = to;
            Rev = rev;
            Capacity = capacity;
        }

        public long Residual => Capacity - Flow;
    }

    private readonly List<Edge>[] _graph;

    public PushRelabelMaxFlow(int vertexCount)
    {
        _graph = new List<Edge>[vertexCount];
        for (int i = 0; i < vertexCount; i++)
        {
            _graph[i] = new List<Edge>();
        }
    }

    public void AddEdge(int from, int to, long capacity)
    {
        var forward = new Edge(to, _graph[to].Count, capacity);
        var backward = new Edge(from, _graph[from].Count, 0);
        _graph[from].Add(forward);
        _graph[to].Add(backward);
    }

    public long ComputeMaxFlow(int source, int sink)
    {
        int n = _graph.Length;
        var height = new int[n];
        var excess = new long[n];
        var nextEdge = new int[n];
        var inQueue = new bool[n];
        var queue = new Queue<int>();

        height[source] = n;
        inQueue[source] = true;
        inQueue[sink] = true;

        foreach (Edge e in _graph[source])
        {
            if (e.Capacity > 0)
            {
                e.Flow = e.Capacity;
                _graph[e.To][e.Rev].Flow = -e.Capacity;
                excess[e.To] += e.Capacity;
                excess[source] -= e.Capacity;

                if (!inQueue[e.To])
                {
                    queue.Enqueue(e.To);
                    inQueue[e.To] = true;
                }
            }
        }

        while (queue.Count > 0)
        {
            int u = queue.Dequeue();
            inQueue[u] = false;

            while (excess[u] > 0)
            {
                if (nextEdge[u] < _graph[u].Count)
                {
                    Edge e = _graph[u][nextEdge[u]];
                    if (e.Residual > 0 && height[u] == height[e.To] + 1)
                    {
                        long delta = Math.Min(excess[u], e.Residual);
                        e.Flow += delta;
                        _graph[e.To][e.Rev].Flow -= delta;
                        excess[u] -= delta;
                        excess[e.To] += delta;

                        if (!inQueue[e.To] && excess[e.To] > 0)
                        {
                            queue.Enqueue(e.To);
                            inQueue[e.To] = true;
                        }
                    }
                    else
                    {
                        nextEdge[u]++;
                    }
                }
                else
                {
                    int minHeight = int.MaxValue;
                    foreach (Edge e in _graph[u])
                    {
                        if (e.Residual > 0)
                        {
                            minHeight = Math.Min(minHeight, height[e.To]);
                        }
                    }

                    height[u] = minHeight + 1;
                    nextEdge[u] = 0;
                }
            }
        }

        return excess[sink];
    }

    public static void Main()
    {
        var solver = new PushRelabelMaxFlow(6);
        solver.AddEdge(0, 1, 16);
        solver.AddEdge(0, 2, 13);
        solver.AddEdge(1, 2, 10);
        solver.AddEdge(1, 3, 12);
        solver.AddEdge(2, 1, 4);
        solver.AddEdge(2, 4, 14);
        solver.AddEdge(3, 2, 9);
        solver.AddEdge(3, 5, 20);
        solver.AddEdge(4, 3, 7);
        solver.AddEdge(4, 5, 4);

        Console.WriteLine($"Max flow: {solver.ComputeMaxFlow(0, 5)}"); // 23
    }
}
```

## Related Guide

- [Graphs Algorithms]({{< relref "graph-and-pathfinding" >}})
