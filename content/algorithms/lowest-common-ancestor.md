---
title: "Lowest common ancestor"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Algorithms for finding the deepest shared ancestor of two nodes in a tree or directed acyclic graph."
tags: ["Algorithms", "Graphs"]
keywords: ["Lowest common ancestor", "LCA", "Binary lifting", "RMQ", "Algorithms", "Graphs"]
cover:
    image: "algorithms/covers/lowest-common-ancestor.png"
    alt: "Lowest common ancestor algorithm thumbnail"
---

In graph theory, the **lowest common ancestor (LCA)** of two nodes $u$ and $v$ in a rooted tree $T$ is the deepest node $w$ that has both $u$ and $v$ as descendants (where every node is considered a descendant of itself).

A primary application of LCA is computing the shortest-path distance between any two nodes in a tree in constant or logarithmic time:

$$\operatorname{dist}(u, v) = \operatorname{depth}(u) + \operatorname{depth}(v) - 2 \cdot \operatorname{depth}(\operatorname{LCA}(u, v))$$

## Algorithmic Approaches

{{< algo-sim algo="lowest-common-ancestor" family="graph" gif="../../algorithms/gifs/lowest-common-ancestor.gif" alt="Step-by-step visualization of Lowest common ancestor" >}}

| Method | Preprocessing | Query Time | Space | Notes |
| :--- | :--- | :--- | :--- | :--- |
| Parent-pointer climb | $O(n)$ | $O(h)$ | $O(n)$ | Simple; $h$ is tree height |
| Binary lifting | $O(n \log n)$ | $O(\log n)$ | $O(n \log n)$ | Practical standard for online queries |
| Euler tour + $\pm 1$-RMQ | $O(n)$ | $O(1)$ | $O(n)$ | Optimal static bounds (Bender–Farach-Colton) |
| Tarjan's off-line LCA | $O(n)$ | $O(\alpha(n))$ amortized | $O(n + q)$ | Uses Disjoint Set Union for batch queries |
| Link–Cut Tree (dynamic) | $O(n)$ | $O(\log n)$ | $O(n)$ | Supports edge insertions and deletions |

### Binary Lifting

Binary lifting precomputes a table `up[u][k]` storing the $2^k$-th ancestor of node $u$ for $0 \le k \le \lfloor \log_2 n \rfloor$, using the recurrence:

$$\text{up}[u][k] = \begin{cases} \text{parent}[u] & \text{if } k = 0 \cr \text{up}[\text{up}[u][k - 1]][k - 1] & \text{if } k > 0 \end{cases}$$

To answer $\operatorname{LCA}(u, v)$:
1. Lift the deeper node up by $\lvert \operatorname{depth}(u) - \operatorname{depth}(v) \rvert$ steps using the binary representation of the depth difference so both nodes sit at the same depth.
2. If $u = v$, return $u$.
3. Otherwise, iterate $k$ from $\lfloor \log_2 n \rfloor$ down to $0$; whenever `up[u][k] != up[v][k]`, advance both `u = up[u][k]` and `v = up[v][k]`.
4. Return `up[u][0]`.

### Euler Tour + RMQ ($O(1)$ Query)

By recording an Euler tour of length $2n - 1$ (visiting each node when entering and returning from each child) along with node depths, $\operatorname{LCA}(u, v)$ reduces to finding the node with minimum depth between the first occurrences of $u$ and $v$ in the tour. Because consecutive tour depths differ by $\pm 1$, the resulting Range Minimum Query (RMQ) can be answered in $O(1)$ time with $O(n)$ space by partitioning the tour into blocks of size $b = \frac{1}{2}\log_2 n$ and precomputing normalized block patterns.

### Extension to Directed Acyclic Graphs

In a general DAG $G = (V, E)$, a pair of nodes $(u, v)$ need not have a unique LCA—there can be up to $n - 2$ minimal common ancestors (nodes of out-degree $0$ in the subgraph induced by all common ancestors of $u$ and $v$). Finding LCAs in DAGs typically relies on reachability preprocessing or $O(\lvert V \rvert \lvert E \rvert)$ ancestor-intersection algorithms.

## C# Implementation

The following C# implementation uses **binary lifting** to preprocess a tree in $O(n \log n)$ time and answer both `Query` and `Distance` in $O(\log n)$ time.

```csharp
using System;
using System.Collections.Generic;

public sealed class BinaryLiftingLca
{
    private readonly int _log;
    private readonly int[] _depth;
    private readonly int[,] _up;

    public BinaryLiftingLca(IReadOnlyList<int>[] adjacency, int root = 0)
    {
        int n = adjacency.Length;
        _log = Math.Max(1, (int)Math.Ceiling(Math.Log2(n + 1)));
        _depth = new int[n];
        _up = new int[n, _log + 1];

        Build(adjacency, root);
    }

    private void Build(IReadOnlyList<int>[] adjacency, int root)
    {
        var stack = new Stack<(int Node, int Parent)>();
        stack.Push((root, root));
        _depth[root] = 0;

        var order = new List<int>(adjacency.Length);

        while (stack.Count > 0)
        {
            var (u, p) = stack.Pop();
            order.Add(u);
            _up[u, 0] = p;

            foreach (int v in adjacency[u])
            {
                if (v == p)
                {
                    continue;
                }
                _depth[v] = _depth[u] + 1;
                stack.Push((v, u));
            }
        }

        for (int k = 1; k <= _log; k++)
        {
            foreach (int u in order)
            {
                _up[u, k] = _up[_up[u, k - 1], k - 1];
            }
        }
    }

    public int Query(int u, int v)
    {
        if (_depth[u] < _depth[v])
        {
            (u, v) = (v, u);
        }

        int diff = _depth[u] - _depth[v];
        for (int k = 0; k <= _log; k++)
        {
            if (((diff >> k) & 1) != 0)
            {
                u = _up[u, k];
            }
        }

        if (u == v)
        {
            return u;
        }

        for (int k = _log; k >= 0; k--)
        {
            if (_up[u, k] != _up[v, k])
            {
                u = _up[u, k];
                v = _up[v, k];
            }
        }

        return _up[u, 0];
    }

    public int Distance(int u, int v)
    {
        int lca = Query(u, v);
        return _depth[u] + _depth[v] - 2 * _depth[lca];
    }
}
```

## Related Guide

- [Graphs Algorithms]({{< relref "graph-and-pathfinding" >}})
