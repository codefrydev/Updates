---
title: "Ford–Fulkerson algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A greedy method for computing the maximum flow in a flow network by repeatedly finding augmenting paths in the residual graph."
tags: ["Algorithms", "Graphs"]
keywords: ["Ford–Fulkerson algorithm", "Algorithms", "Graphs"]
cover:
    image: "algorithms/covers/ford-fulkerson-algorithm.png"
    alt: "Ford–Fulkerson algorithm algorithm thumbnail"
---

The **Ford–Fulkerson method** (published by L. R. Ford Jr. and D. R. Fulkerson in 1956) computes the maximum flow from a source vertex $s$ to a sink vertex $t$ in a directed flow network. It is called a *method* rather than a single fixed algorithm because it leaves the choice of path-finding strategy (such as DFS or BFS) unspecified. When breadth-first search is used to select the shortest augmenting path, the specialization is known as the **Edmonds–Karp algorithm**.

## Flow Networks and Residual Graphs

{{< algo-sim algo="ford-fulkerson-algorithm" family="graph" gif="../../algorithms/gifs/ford-fulkerson-algorithm.gif" alt="Step-by-step visualization of Ford–Fulkerson algorithm" >}}

Given a directed graph $G = (V, E)$ with source $s$, sink $t$, and non-negative edge capacities $c(u, v) \ge 0$, a valid flow $f: V \times V \to \mathbb{R}$ must satisfy:

1. **Capacity constraint:** $0 \le f(u, v) \le c(u, v)$ for all $(u, v) \in E$.
2. **Flow conservation:** For every vertex $u \in V \setminus \{s, t\}$, total incoming flow equals total outgoing flow:
   $$\sum_{v \in V} f(v, u) = \sum_{v \in V} f(u, v)$$

The **residual capacity** of an edge $(u, v)$ with respect to flow $f$ is:

$$c_f(u, v) = c(u, v) - f(u, v) + f(v, u)$$

Or, when represented explicitly with forward and backward edges:
- Forward edge $(u, v)$ has residual capacity $c(u, v) - f(u, v)$.
- Backward (reverse) edge $(v, u)$ has residual capacity $f(u, v)$, allowing previously sent flow to be "pushed back" and rerouted.

The **residual network** $G_f = (V, E_f)$ consists of all edges with $c_f(u, v) > 0$. An **augmenting path** is any simple path from $s$ to $t$ in $G_f$.

## How the Algorithm Works

1. Initialize $f(u, v) = 0$ for all edges.
2. While there exists an augmenting path $P$ from $s$ to $t$ in $G_f$:
   - Compute the bottleneck capacity $\Delta = \min_{(u, v) \in P} c_f(u, v)$.
   - For each edge $(u, v) \in P$, increase $f(u, v)$ by $\Delta$ and decrease $f(v, u)$ by $\Delta$.
3. Return the total flow leaving $s$, which equals $\sum_{v \in V} f(s, v)$.

By the **Max-Flow Min-Cut Theorem**, when no augmenting path remains in $G_f$, the set of vertices $S$ reachable from $s$ in $G_f$ defines a minimum $s$-$t$ cut $(S, V \setminus S)$, proving that the flow is maximal.

## Complexity and Termination

- **Integer capacities:** Each augmenting path increases the flow by at least $1$, and finding a path takes $O(\lvert E \rvert)$ time. Thus, the total running time is $O(\lvert E \rvert \cdot f^*)$, where $f^*$ is the maximum flow value.
- **Irrational capacities:** With arbitrary real (irrational) capacities and poor path choices (such as DFS), Ford–Fulkerson may fail to terminate and can even converge to a value strictly less than the true maximum flow.
- **Edmonds–Karp (BFS):** Always choosing the shortest augmenting path (fewest edges) guarantees termination even for real-valued capacities and runs in $O(\lvert V \rvert \lvert E \rvert^2)$ time.

## Trade-offs and Applications

| Variant / Method | Time Complexity | Notes |
| --- | --- | --- |
| Ford–Fulkerson (DFS) | $O(\lvert E \rvert \cdot f^*)$ | Fast in practice for small capacities; sensitive to large capacities |
| Edmonds–Karp (BFS) | $O(\lvert V \rvert \lvert E \rvert^2)$ | Strongly polynomial; independent of capacity magnitudes |
| Dinic's Algorithm | $O(\lvert V \rvert^2 \lvert E \rvert)$ | Uses level graphs and blocking flows; $O(\lvert E \rvert \sqrt{\lvert V \rvert})$ on unit networks |

Common applications include bipartite matching, network routing, image segmentation (min-cut), and project selection.

## C# Implementation

Below is a complete implementation of the Ford–Fulkerson method using BFS (Edmonds–Karp) on an adjacency-list residual graph.

```csharp
using System;
using System.Collections.Generic;

public class FlowNetwork
{
    private sealed class Edge
    {
        public int To { get; }
        public int ReverseIndex { get; }
        public int Capacity { get; set; }

        public Edge(int to, int reverseIndex, int capacity)
        {
            To = to;
            ReverseIndex = reverseIndex;
            Capacity = capacity;
        }
    }

    private readonly List<Edge>[] _graph;

    public FlowNetwork(int vertexCount)
    {
        _graph = new List<Edge>[vertexCount];
        for (int i = 0; i < vertexCount; i++)
            _graph[i] = new List<Edge>();
    }

    public void AddEdge(int from, int to, int capacity)
    {
        var forward = new Edge(to, _graph[to].Count, capacity);
        var backward = new Edge(from, _graph[from].Count, 0);
        _graph[from].Add(forward);
        _graph[to].Add(backward);
    }

    public int MaxFlow(int source, int sink)
    {
        int totalFlow = 0;
        int n = _graph.Length;
        var parentVertex = new int[n];
        var parentEdge = new int[n];

        while (FindAugmentingPath(source, sink, parentVertex, parentEdge))
        {
            int bottleneck = int.MaxValue;
            for (int v = sink; v != source; v = parentVertex[v])
            {
                int u = parentVertex[v];
                bottleneck = Math.Min(bottleneck, _graph[u][parentEdge[v]].Capacity);
            }

            for (int v = sink; v != source; v = parentVertex[v])
            {
                int u = parentVertex[v];
                Edge forward = _graph[u][parentEdge[v]];
                Edge backward = _graph[v][forward.ReverseIndex];
                forward.Capacity -= bottleneck;
                backward.Capacity += bottleneck;
            }

            totalFlow += bottleneck;
        }

        return totalFlow;
    }

    private bool FindAugmentingPath(int source, int sink, int[] parentVertex, int[] parentEdge)
    {
        Array.Fill(parentVertex, -1);
        parentVertex[source] = source;

        var queue = new Queue<int>();
        queue.Enqueue(source);

        while (queue.Count > 0)
        {
            int u = queue.Dequeue();
            for (int i = 0; i < _graph[u].Count; i++)
            {
                Edge edge = _graph[u][i];
                if (parentVertex[edge.To] == -1 && edge.Capacity > 0)
                {
                    parentVertex[edge.To] = u;
                    parentEdge[edge.To] = i;
                    if (edge.To == sink)
                        return true;
                    queue.Enqueue(edge.To);
                }
            }
        }

        return false;
    }
}

public static class Program
{
    public static void Main()
    {
        var network = new FlowNetwork(6);
        network.AddEdge(0, 1, 16);
        network.AddEdge(0, 2, 13);
        network.AddEdge(1, 2, 10);
        network.AddEdge(1, 3, 12);
        network.AddEdge(2, 1, 4);
        network.AddEdge(2, 4, 14);
        network.AddEdge(3, 2, 9);
        network.AddEdge(3, 5, 20);
        network.AddEdge(4, 3, 7);
        network.AddEdge(4, 5, 4);

        Console.WriteLine($"Maximum flow: {network.MaxFlow(0, 5)}"); // Output: 23
    }
}
```

## Related Guide

- [Graphs Algorithms]({{< relref "graph-and-pathfinding" >}})
