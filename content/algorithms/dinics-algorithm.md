---
title: "Dinic's algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Strongly polynomial maximum-flow algorithm using BFS level graphs and DFS blocking flows with current-arc optimization."
tags: ["Algorithms", "Graphs"]
keywords: ["Dinic's algorithm", "Algorithms", "Graphs"]
cover:
    image: "algorithms/covers/dinics-algorithm.png"
    alt: "Dinic's algorithm algorithm thumbnail"
---

**Dinic's algorithm** (conceived by Yefim Dinitz in 1970) is a strongly polynomial algorithm for computing the maximum $s\text{--}t$ flow in a directed capacitated network $G = (V, E)$. It improves on Edmonds–Karp by augmenting along **blocking flows** in a **level graph** rather than one shortest augmenting path at a time.

## How It Works

{{< algo-sim algo="dinics-algorithm" family="graph" gif="../../algorithms/gifs/dinics-algorithm.gif" alt="Step-by-step visualization of Dinic's algorithm" >}}

Given a flow $f$, define the **residual capacity** $c_f(u, v)$ and **residual graph** $G_f = (V, E_f)$ where $E_f = \{(u, v) : c_f(u, v) > 0\}$. Dinic's algorithm repeats two phases until the sink $t$ is unreachable from the source $s$:

1. **Build the Level Graph ($G_L$) via BFS**:
   Compute the shortest unweighted distance $\text{level}[v]$ from $s$ to every vertex $v$ in $G_f$. Retain only forward-level edges:
   $$E_L = \{(u, v) \in E_f : \text{level}[v] = \text{level}[u] + 1\}$$
   If $t$ is unreachable ($\text{level}[t] = -1$), the current flow is maximum and the algorithm terminates.

2. **Find a Blocking Flow via DFS**:
   Send flow along $s \to t$ paths in $G_L$ using DFS until no unsaturated $s\text{--}t$ path remains in $G_L$ (a *blocking flow*).
   Crucially, maintain a **current-arc pointer** `ptr[u]` for each vertex $u$ so that edges leading to dead ends are skipped in $O(1)$ amortized time for the remainder of the phase.

## Complexity and Special Cases

Because the shortest $s\text{--}t$ distance in $G_f$ strictly increases after every blocking-flow phase, there are at most $\lvert V \rvert - 1$ phases:

- **General networks**: $O(\lvert V \rvert^2 \lvert E \rvert)$ total time (each phase takes $O(\lvert V \rvert \lvert E \rvert)$ with current-arc DFS).
- **Link-Cut tree optimization**: Using dynamic trees to maintain active paths reduces each phase to $O(\lvert E \rvert \log \lvert V \rvert)$, yielding $O(\lvert V \rvert \lvert E \rvert \log \lvert V \rvert)$ overall.
- **Unit-capacity networks**: $O(\min(\lvert V \rvert^{2/3}, \lvert E \rvert^{1/2}) \lvert E \rvert)$.
- **Bipartite matching / unit networks**: $O(\sqrt{\lvert V \rvert} \lvert E \rvert)$, matching the Hopcroft–Karp bound.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public sealed class DinicMaxFlow
{
    private sealed class Edge
    {
        public int To { get; }
        public int Rev { get; }
        public long Capacity { get; set; }

        public Edge(int to, int rev, long capacity)
        {
            To = to;
            Rev = rev;
            Capacity = capacity;
        }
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

    public long ComputeMaxFlow(int source, int sink)
    {
        long totalFlow = 0;

        while (BuildLevelGraph(source, sink))
        {
            Array.Fill(_ptr, 0);
            while (true)
            {
                long pushed = PushFlow(source, sink, long.MaxValue);
                if (pushed == 0) break;
                totalFlow += pushed;
            }
        }

        return totalFlow;
    }

    private bool BuildLevelGraph(int source, int sink)
    {
        Array.Fill(_level, -1);
        _level[source] = 0;

        var queue = new Queue<int>();
        queue.Enqueue(source);

        while (queue.Count > 0)
        {
            int u = queue.Dequeue();
            foreach (Edge edge in _graph[u])
            {
                if (edge.Capacity > 0 && _level[edge.To] == -1)
                {
                    _level[edge.To] = _level[u] + 1;
                    queue.Enqueue(edge.To);
                }
            }
        }

        return _level[sink] != -1;
    }

    private long PushFlow(int u, int sink, long available)
    {
        if (available == 0 || u == sink)
            return available;

        var adj = _graph[u];
        for (; _ptr[u] < adj.Count; _ptr[u]++)
        {
            Edge edge = adj[_ptr[u]];
            if (_level[edge.To] != _level[u] + 1 || edge.Capacity == 0)
                continue;

            long pushed = PushFlow(edge.To, sink, Math.Min(available, edge.Capacity));
            if (pushed > 0)
            {
                edge.Capacity -= pushed;
                _graph[edge.To][edge.Rev].Capacity += pushed;
                return pushed;
            }
        }

        return 0;
    }

    public static void Main()
    {
        var dinic = new DinicMaxFlow(6);
        dinic.AddEdge(0, 1, 16);
        dinic.AddEdge(0, 2, 13);
        dinic.AddEdge(1, 2, 10);
        dinic.AddEdge(1, 3, 12);
        dinic.AddEdge(2, 1, 4);
        dinic.AddEdge(2, 4, 14);
        dinic.AddEdge(3, 2, 9);
        dinic.AddEdge(3, 5, 20);
        dinic.AddEdge(4, 3, 7);
        dinic.AddEdge(4, 5, 4);

        Console.WriteLine($"Maximum flow from 0 to 5: {dinic.ComputeMaxFlow(0, 5)}");
    }
}
```

## Related Guide

- [Graphs Algorithms]({{< relref "graph-and-pathfinding" >}})
