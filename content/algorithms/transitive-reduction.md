---
title: "Transitive reduction"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A transitive reduction of a directed graph is a graph on the same vertices with the fewest possible edges that preserves the exact same reachability relation."
tags: ["Algorithms", "Graphs"]
keywords: ["Transitive reduction", "Algorithms", "Graphs"]
cover:
    image: "algorithms/covers/transitive-reduction.png"
    alt: "Transitive reduction algorithm thumbnail"
---

A **transitive reduction** of a directed graph $D = (V, E)$ is a directed graph $D^- = (V, E^-)$ on the same vertex set with as few edges as possible such that for every pair of vertices $u, v \in V$, a directed path from $u$ to $v$ exists in $D^-$ if and only if one exists in $D$ (i.e., $D$ and $D^-$ have the same **transitive closure**).

Introduced by Aho, Garey, and Ullman (1972), transitive reduction is the inverse operation of transitive closure and produces the **Hasse diagram** (covering relation) when applied to the DAG of a finite partially ordered set.

## Properties by Graph Class

{{< algo-sim algo="transitive-reduction" family="graph" gif="../../algorithms/gifs/transitive-reduction.gif" alt="Step-by-step visualization of Transitive reduction" >}}

### Directed Acyclic Graphs (DAGs)

For a finite DAG $G = (V, E)$:
- The transitive reduction $G^-$ is **unique** and is always a **spanning subgraph** of $G$.
- An edge $(u, v) \in E$ belongs to $G^-$ if and only if $(u, v)$ is the **only** directed path from $u$ to $v$ in $G$ (equivalently, there is no path from $u$ to $v$ of length $\ge 2$).
- Because it is unique and a subgraph, the transitive reduction of a finite DAG coincides with its **minimum equivalent graph**.

### Graphs with Cycles

When $G$ contains directed cycles:
- The transitive reduction is **not necessarily unique**, and may require edges not present in $G$.
- A minimum-edge graph with the same reachability is formed by replacing each strongly connected component (SCC) of size $> 1$ with a single directed cycle, and taking the transitive reduction of the **condensation DAG** of SCCs.
- Finding the smallest **subgraph** of $G$ with the same reachability (the *minimum equivalent graph*) is **NP-hard** (as it requires testing whether each SCC has a Hamiltonian cycle), whereas a transitive reduction can be found in polynomial time.

## Computational Complexity

Aho, Garey, and Ullman proved that for $n$-vertex DAGs, transitive reduction has the same asymptotic complexity as transitive closure and $n \times n$ Boolean matrix multiplication:

| Approach | Time Complexity | Notes |
| --- | --- | --- |
| Matrix multiplication | $O(n^\omega)$ | Edge $(u, v) \in G^-$ iff $A_{uv} = 1$ and $(AB)_{uv} = 0$, where $B$ is the transitive closure |
| Graph traversal (sparse DAGs) | $O(n(n + m))$ or $O(nm)$ | Run DFS/BFS or longest-path from each vertex |
| Output-sensitive (bitsets) | $O(nr / w)$ | Reverse topological order with $w$-bit word-packed reachability sets ($r = \lvert E^- \rvert$) |

## C# Implementation

Below is an $O(n(n + m))$ algorithm for computing the transitive reduction of a finite DAG. For each vertex $u$, it checks which direct neighbors $v$ are also reachable from $u$ via another intermediate neighbor $w$ (path of length $\ge 2$); any edge $(u, v)$ with no such indirect path is retained.

```csharp
using System;
using System.Collections.Generic;

public static class TransitiveReduction
{
    /// <summary>
    /// Computes the transitive reduction of a directed acyclic graph (DAG)
    /// represented as adjacency lists over vertices 0..n-1.
    /// </summary>
    public static List<int>[] ReduceDag(IReadOnlyList<IReadOnlyList<int>> adj)
    {
        int n = adj.Count;
        var reduced = new List<int>[n];
        for (int i = 0; i < n; i++)
            reduced[i] = new List<int>();

        // Precompute reachability from every vertex via DFS
        var reachable = new bool[n, n];
        for (int start = 0; start < n; start++)
        {
            var stack = new Stack<int>();
            stack.Push(start);
            while (stack.Count > 0)
            {
                int u = stack.Pop();
                foreach (int v in adj[u])
                {
                    if (!reachable[start, v])
                    {
                        reachable[start, v] = true;
                        stack.Push(v);
                    }
                }
            }
        }

        // Keep edge (u, v) iff no intermediate neighbor w of u can reach v
        for (int u = 0; u < n; u++)
        {
            foreach (int v in adj[u])
            {
                bool hasIndirectPath = false;
                foreach (int w in adj[u])
                {
                    if (w != v && reachable[w, v])
                    {
                        hasIndirectPath = true;
                        break;
                    }
                }

                if (!hasIndirectPath)
                    reduced[u].Add(v);
            }
        }

        return reduced;
    }
}
```

## Related Guide

- [Graphs Algorithms]({{< relref "graph-and-pathfinding" >}})
