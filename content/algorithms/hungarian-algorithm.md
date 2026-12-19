---
title: "Hungarian algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The Hungarian algorithm (Kuhn–Munkres) solves the minimum-cost bipartite assignment problem in O(n³) time using primal-dual vertex potentials and augmenting paths."
tags: ["Algorithms", "Graphs"]
keywords: ["Hungarian algorithm", "Algorithms", "Graphs"]
cover:
    image: "algorithms/covers/hungarian-algorithm.png"
    alt: "Hungarian algorithm algorithm thumbnail"
---

The **Hungarian algorithm** (also known as the **Kuhn–Munkres algorithm**) is a combinatorial optimization algorithm that solves the **minimum-cost assignment problem** in strongly polynomial time. Given $n$ workers and $m$ jobs ($n \le m$) with an $n \times m$ cost matrix $C = [c_{ij}]$, it finds an injective assignment $\pi: \{1, \dots, n\} \to \{1, \dots, m\}$ minimizing the total cost:

$$\min_{\pi} \sum_{i=1}^{n} c_{i, \pi(i)}$$

To solve a **maximum-weight** assignment problem, negate the cost matrix (or replace $c_{ij}$ with $\max C - c_{ij}$).

## Primal–Dual Formulation

{{< algo-sim algo="hungarian-algorithm" family="graph" gif="../../algorithms/gifs/hungarian-algorithm.gif" alt="Step-by-step visualization of Hungarian algorithm" >}}

In bipartite graph terms, we have a complete bipartite graph $G = (S, T; E)$ with $\lvert S \rvert = n$, $\lvert T \rvert = m$, and edge weights $c_{ij}$. The algorithm maintains **vertex potentials** $u_i$ ($i \in S$) and $v_j$ ($j \in T$) satisfying **dual feasibility**:

$$u_i + v_j \le c_{ij} \quad \forall i \in S, \; j \in T$$

By weak duality, the total potential $\sum_{i \in S} u_i + \sum_{j \in T} v_j$ is always a lower bound on the cost of any matching. An edge $(i, j)$ is called **tight** when $u_i + v_j = c_{ij}$. If we find a matching $M$ covering all of $S$ using *only* tight edges, then by complementary slackness:

$$\sum_{(i, j) \in M} c_{ij} = \sum_{(i, j) \in M} (u_i + v_j) = \sum_{i \in S} u_i + \sum_{j \in T} v_j$$

which certifies that $M$ is globally optimal.

## How the $O(n^3)$ Algorithm Works

While Kuhn's original formulation ran in $O(n^4)$ time, the shortest-augmenting-path variant (Edmonds–Karp / Tomizawa / Jonker–Volgenant) achieves $O(n^2 m)$ time ($O(n^3)$ for $n \times n$ matrices):

1. **Incremental Matching**: Add rows $i = 1, \dots, n$ one by one into the matching.
2. **Dijkstra-like Potential Search**: Starting from the newly added unmatched row $i$, grow an alternating tree of tight edges using a `minv[j]` array that tracks the minimum reduced cost $c_{i', j} - u_{i'} - v_j$ from any visited row $i'$ to each unvisited column $j$.
3. **Dual Update**: Pick the unvisited column $j_1$ with the smallest `minv[j_1] = Δ`. Shift potentials by adding $\Delta$ to $u_{i'}$ for all visited rows $i'$ and subtracting $\Delta$ from $v_j$ for all visited columns $j$ (and subtracting $\Delta$ from `minv[j]` for unvisited columns). This keeps all existing matched edges tight while making at least one new edge tight.
4. **Augment**: Repeat step 3 until an unmatched column $j_0$ is reached, then flip the edges along the alternating path (`way`) to increase the matching size by 1.

## Complexity and Trade-offs

- **Time Complexity**: $O(n^2 m)$ overall, or $O(n^3)$ for square $n \times n$ matrices. Each of the $n$ phases visits at most $n$ columns, scanning $m$ entries per step.
- **Space Complexity**: $O(n + m)$ auxiliary arrays beyond the $n \times m$ cost matrix.
- **Trade-offs**: Guarantees exact global optimality without the overhead of a general simplex or interior-point LP solver, making it the standard choice for multi-object tracking, task allocation, and bipartite matching up to several thousand nodes.

## C# Implementation

The following C# implementation solves the rectangular minimum-cost assignment problem ($n \le m$) in $O(n^2 m)$ time using 1-indexed potential arrays:

```csharp
using System;

public static class HungarianAlgorithm
{
    /// <summary>
    /// Finds a minimum-cost assignment for an n x m cost matrix (n <= m).
    /// Returns the total minimum cost and an array where result[row] = assignedCol.
    /// </summary>
    public static (double TotalCost, int[] Assignment) Solve(double[,] cost)
    {
        int n = cost.GetLength(0);
        int m = cost.GetLength(1);
        if (n > m)
        {
            throw new ArgumentException("Number of rows must be <= number of columns.");
        }

        var u = new double[n + 1];
        var v = new double[m + 1];
        var p = new int[m + 1];   // p[j] = row matched to column j (1-indexed)
        var way = new int[m + 1]; // predecessor column in augmenting path

        for (int i = 1; i <= n; i++)
        {
            p[0] = i;
            int j0 = 0;
            var minv = new double[m + 1];
            Array.Fill(minv, double.PositiveInfinity);
            var used = new bool[m + 1];

            do
            {
                used[j0] = true;
                int i0 = p[j0];
                double delta = double.PositiveInfinity;
                int j1 = 0;

                for (int j = 1; j <= m; j++)
                {
                    if (used[j]) continue;

                    double cur = cost[i0 - 1, j - 1] - u[i0] - v[j];
                    if (cur < minv[j])
                    {
                        minv[j] = cur;
                        way[j] = j0;
                    }
                    if (minv[j] < delta)
                    {
                        delta = minv[j];
                        j1 = j;
                    }
                }

                for (int j = 0; j <= m; j++)
                {
                    if (used[j])
                    {
                        u[p[j]] += delta;
                        v[j] -= delta;
                    }
                    else
                    {
                        minv[j] -= delta;
                    }
                }

                j0 = j1;
            } while (p[j0] != 0);

            // Augment along the alternating path
            do
            {
                int j1 = way[j0];
                p[j0] = p[j1];
                j0 = j1;
            } while (j0 != 0);
        }

        var assignment = new int[n];
        for (int j = 1; j <= m; j++)
        {
            if (p[j] != 0)
            {
                assignment[p[j] - 1] = j - 1;
            }
        }

        double totalCost = 0.0;
        for (int i = 0; i < n; i++)
        {
            totalCost += cost[i, assignment[i]];
        }

        return (totalCost, assignment);
    }
}
```

## Related Guide

- [Graphs Algorithms]({{< relref "graph-and-pathfinding" >}})
