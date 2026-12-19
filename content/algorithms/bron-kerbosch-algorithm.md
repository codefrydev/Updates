---
title: "Bron–Kerbosch algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A recursive backtracking algorithm for enumerating all maximal cliques in an undirected graph, with pivoting and degeneracy-ordering optimizations."
tags: ["Algorithms", "Graphs"]
keywords: ["Bron–Kerbosch algorithm", "Maximal cliques", "Graph algorithms", "Algorithms", "Graphs"]
cover:
    image: "algorithms/covers/bron-kerbosch-algorithm.png"
    alt: "Bron–Kerbosch algorithm algorithm thumbnail"
---

The **Bron–Kerbosch algorithm** (published by Coenraad Bron and Joep Kerbosch in 1973) is a recursive backtracking algorithm for enumerating all **maximal cliques** in an undirected graph $G = (V, E)$. A clique is a subset of pairwise adjacent vertices, and it is *maximal* if no other vertex in $V$ can be added to it without breaking pairwise adjacency.

## How It Works

{{< algo-sim algo="bron-kerbosch-algorithm" family="graph" gif="../../algorithms/gifs/bron-kerbosch-algorithm.gif" alt="Step-by-step visualization of Bron–Kerbosch algorithm" >}}

The algorithm maintains three disjoint vertex sets at each recursive call:
- $R$: vertices in the current growing clique.
- $P$: candidate vertices adjacent to every vertex in $R$ (not yet explored).
- $X$: excluded vertices adjacent to every vertex in $R$ (already explored in earlier branches).

When $P = \emptyset$ and $X = \emptyset$, no vertex can extend $R$, so $R$ is reported as a maximal clique.

### 1. Basic Form (No Pivoting)
For each vertex $v \in P$:
1. Recurse with $(R \cup \{v\},\; P \cap N(v),\; X \cap N(v))$, where $N(v)$ is the neighbor set of $v$.
2. Move $v$ from $P$ to $X$: $P \leftarrow P \setminus \{v\}$, $X \leftarrow X \cup \{v\}$.

### 2. Pivoting Optimization
Any maximal clique containing $R$ must include either a chosen **pivot** $u \in P \cup X$ or at least one vertex in $P \setminus N(u)$ (otherwise $u$ could be added to the clique, contradicting maximality). By branching only on $v \in P \setminus N(u)$ and choosing $u$ to maximize $\lvert P \cap N(u) \rvert$, the algorithm eliminates redundant recursive calls on non-maximal cliques.

### 3. Degeneracy Ordering (Tomita / Eppstein et al.)
For large sparse graphs of degeneracy $d$ (every subgraph has a vertex of degree $\le d$), the outermost loop iterates over vertices in a **degeneracy ordering** $v_1, \dots, v_n$ and invokes pivoted Bron–Kerbosch on $(\{v_i\},\; P \cap N(v_i),\; X \cap N(v_i))$. This bounds $\lvert P \rvert \le d$ in every top-level call.

## Complexity & Properties

| Variant | Worst-Case Time | Notes |
| --- | --- | --- |
| Pivoted Bron–Kerbosch | $O(3^{n/3})$ | Matches the Moon–Moser upper bound on the maximum number of maximal cliques in an $n$-vertex graph |
| Degeneracy-ordered + Pivoting | $O(d n 3^{d/3})$ | Near-linear in $n$ when graph degeneracy $d$ is small (e.g., social or biological networks) |
| Auxiliary space | $O(n + m)$ | Recursion depth at most $n$ |

## C# Implementation (With Pivoting)

```csharp
using System;
using System.Collections.Generic;

public static class BronKerbosch
{
    public static List<HashSet<int>> FindMaximalCliques(Dictionary<int, HashSet<int>> graph)
    {
        ArgumentNullException.ThrowIfNull(graph);
        var cliques = new List<HashSet<int>>();
        var r = new HashSet<int>();
        var p = new HashSet<int>(graph.Keys);
        var x = new HashSet<int>();

        Search(graph, r, p, x, cliques);
        return cliques;
    }

    private static void Search(
        Dictionary<int, HashSet<int>> graph,
        HashSet<int> r,
        HashSet<int> p,
        HashSet<int> x,
        List<HashSet<int>> cliques)
    {
        if (p.Count == 0 && x.Count == 0)
        {
            cliques.Add(new HashSet<int>(r));
            return;
        }

        // Choose pivot u in P U X maximizing |P intersect N(u)|
        int pivot = -1;
        int maxOverlap = -1;
        foreach (int u in p)
        {
            int overlap = CountIntersection(p, graph[u]);
            if (overlap > maxOverlap) { maxOverlap = overlap; pivot = u; }
        }
        foreach (int u in x)
        {
            int overlap = CountIntersection(p, graph[u]);
            if (overlap > maxOverlap) { maxOverlap = overlap; pivot = u; }
        }

        var pivotNeighbors = graph[pivot];
        var candidates = new List<int>();
        foreach (int v in p)
        {
            if (!pivotNeighbors.Contains(v))
                candidates.Add(v);
        }

        foreach (int v in candidates)
        {
            var neighbors = graph[v];
            var nextR = new HashSet<int>(r) { v };
            var nextP = Intersect(p, neighbors);
            var nextX = Intersect(x, neighbors);

            Search(graph, nextR, nextP, nextX, cliques);

            p.Remove(v);
            x.Add(v);
        }
    }

    private static int CountIntersection(HashSet<int> a, HashSet<int> b)
    {
        int count = 0;
        foreach (int item in a)
            if (b.Contains(item)) count++;
        return count;
    }

    private static HashSet<int> Intersect(HashSet<int> a, HashSet<int> b)
    {
        var result = new HashSet<int>();
        foreach (int item in a)
            if (b.Contains(item)) result.Add(item);
        return result;
    }

    public static void Main()
    {
        var graph = new Dictionary<int, HashSet<int>>
        {
            [1] = new() { 2, 5 },
            [2] = new() { 1, 3, 5 },
            [3] = new() { 2, 4 },
            [4] = new() { 3, 5, 6 },
            [5] = new() { 1, 2, 4 },
            [6] = new() { 4 }
        };

        foreach (var clique in FindMaximalCliques(graph))
            Console.WriteLine($"{{{string.Join(", ", clique)}}}");
    }
}
```

## Related Guide

- [Graphs Algorithms]({{< relref "graph-and-pathfinding" >}})
