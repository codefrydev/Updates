---
title: "Independent set"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "An independent set (stable set) in a graph is a set of pairwise non-adjacent vertices. Covers maximal vs. maximum independent sets, dualities, complexity, and C# solvers."
tags: ["Algorithms", "Graphs"]
keywords: ["Independent set", "Algorithms", "Graphs"]
cover:
    image: "algorithms/covers/independent-set.png"
    alt: "Independent set algorithm thumbnail"
---

In graph theory, an **independent set** (also called a **stable set**, **coclique**, or **anticlique**) of an undirected graph $G = (V, E)$ is a subset of vertices $S \subseteq V$ such that no two vertices in $S$ share an edge:

$$\forall u, v \in S, \quad \{u, v\} \notin E$$

- A **maximal independent set** cannot be extended by adding any other vertex (it is also a dominating set). By the Moon–Moser theorem, any $n$-vertex graph has at most $3^{n/3}$ maximal independent sets.
- A **maximum independent set (MIS)** has the largest possible size, called the **independence number** $\alpha(G)$. Every maximum independent set is maximal, but not every maximal independent set is maximum.

## Fundamental Dualities

{{< algo-sim algo="independent-set" family="graph" gif="../../algorithms/gifs/independent-set.gif" alt="Step-by-step visualization of Independent set" >}}

Independent sets are closely tied to other classic graph parameters:

- **Clique in the complement**: $S$ is an independent set in $G$ if and only if $S$ is a clique in the complement graph $\overline{G}$.
- **Vertex cover (Gallai's identity)**: $S$ is an independent set if and only if $V \setminus S$ is a vertex cover. Consequently, $\alpha(G) + \tau(G) = \lvert V \rvert$, where $\tau(G)$ is the minimum vertex cover size.
- **Chromatic number**: Each color class in a proper vertex coloring is an independent set, giving $\chi(G) \ge \lvert V \rvert / \alpha(G)$.
- **Bipartite graphs (Kőnig's theorem)**: In any bipartite graph, $\tau(G)$ equals the maximum matching size $\nu(G)$, so $\alpha(G) = \lvert V \rvert - \nu(G)$ can be computed in polynomial time.

## Complexity and Algorithms

- **General Graphs**: The decision problem (*does $G$ have an independent set of size $\ge k$?*) is **NP-complete**, and MIS is **NP-hard** and **Poly-APX-complete**—no polynomial-time algorithm can approximate $\alpha(G)$ within $n^{1 - \varepsilon}$ for any $\varepsilon > 0$ unless $\text{P} = \text{NP}$.
- **Exact Exponential Algorithms**: Naive enumeration takes $O(n^2 2^n)$. Branch-and-reduce algorithms exploit degree-0/degree-1 reductions and branching on a vertex $v$ (either include $v$ and delete its closed neighborhood $N[v]$, or exclude $v$ and delete $v$). Modern exact solvers reach $O(1.1996^n)$ in polynomial space.
- **Tractable Graph Classes**: MIS is solvable in polynomial time on **bipartite graphs** (max-flow/matching), **interval graphs** (greedy earliest-deadline-first), **trees** (linear-time dynamic programming), and **chordal graphs**.
- **Bounded-Degree Approximation**: Repeatedly picking a vertex of **minimum degree**, adding it to $S$, and removing $N[v]$ produces a maximal independent set achieving an approximation ratio of $(\Delta + 2) / 3$ on graphs with maximum degree $\Delta$.

## C# Implementation

The following C# implementation provides both an **exact bitmask branch-and-reduce solver** (for graphs with $n \le 64$ vertices) and a **greedy minimum-degree heuristic** for larger graphs:

```csharp
using System;
using System.Collections.Generic;
using System.Numerics;

public static class IndependentSetSolver
{
    /// <summary>
    /// Exact Maximum Independent Set for n <= 64 using branch-and-reduce on bitmasks.
    /// adjMask[u] has bit v set if edge (u, v) exists.
    /// </summary>
    public static List<int> FindMaximumExact(int n, ulong[] adjMask)
    {
        if (n > 64)
        {
            throw new ArgumentOutOfRangeException(nameof(n), "Bitmask solver supports up to 64 vertices.");
        }

        ulong fullMask = n == 64 ? ulong.MaxValue : (1UL << n) - 1UL;
        ulong bestMask = SolveBranch(fullMask, adjMask);

        var result = new List<int>();
        for (int i = 0; i < n; i++)
        {
            if ((bestMask & (1UL << i)) != 0)
            {
                result.Add(i);
            }
        }
        return result;
    }

    private static ulong SolveBranch(ulong active, ulong[] adjMask)
    {
        if (active == 0) return 0;

        ulong forced = 0;

        // Reduction: degree-0 and degree-1 vertices can always be included safely
        while (active != 0)
        {
            int picked = -1;
            ulong temp = active;
            while (temp != 0)
            {
                int v = BitOperations.TrailingZeroCount(temp);
                temp &= temp - 1;
                int deg = BitOperations.PopCount(adjMask[v] & active);
                if (deg <= 1)
                {
                    picked = v;
                    break;
                }
            }

            if (picked == -1) break;

            forced |= 1UL << picked;
            active &= ~((1UL << picked) | adjMask[picked]);
        }

        if (active == 0) return forced;

        // Branch on the vertex with maximum degree in the active subgraph
        int branchV = -1;
        int maxDeg = -1;
        ulong scan = active;
        while (scan != 0)
        {
            int v = BitOperations.TrailingZeroCount(scan);
            scan &= scan - 1;
            int deg = BitOperations.PopCount(adjMask[v] & active);
            if (deg > maxDeg)
            {
                maxDeg = deg;
                branchV = v;
            }
        }

        // Branch 1: include branchV
        ulong withV = (1UL << branchV) | SolveBranch(active & ~((1UL << branchV) | adjMask[branchV]), adjMask);

        // Branch 2: exclude branchV
        ulong withoutV = SolveBranch(active & ~(1UL << branchV), adjMask);

        ulong bestSub = BitOperations.PopCount(withV) >= BitOperations.PopCount(withoutV) ? withV : withoutV;
        return forced | bestSub;
    }

    /// <summary>
    /// Greedy minimum-degree maximal independent set heuristic for arbitrary-size graphs.
    /// </summary>
    public static List<int> FindMaximalGreedy(int n, IReadOnlyList<int>[] adj)
    {
        var removed = new bool[n];
        var degree = new int[n];
        var pq = new PriorityQueue<int, int>();

        for (int i = 0; i < n; i++)
        {
            degree[i] = adj[i].Count;
            pq.Enqueue(i, degree[i]);
        }

        var result = new List<int>();
        while (pq.Count > 0)
        {
            int u = pq.Dequeue();
            if (removed[u]) continue;

            result.Add(u);
            removed[u] = true;

            foreach (int v in adj[u])
            {
                if (removed[v]) continue;
                removed[v] = true;

                foreach (int w in adj[v])
                {
                    if (!removed[w])
                    {
                        degree[w]--;
                        pq.Enqueue(w, degree[w]);
                    }
                }
            }
        }

        return result;
    }
}
```

## Related Guide

- [Graphs Algorithms]({{< relref "graph-and-pathfinding" >}})
