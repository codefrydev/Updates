---
title: "Assignment problem"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The assignment problem seeks a minimum-cost one-to-one matching between agents and tasks in a weighted bipartite graph, solved in polynomial time by the Hungarian algorithm."
tags: ["Algorithms", "Graphs"]
keywords: ["Assignment problem", "Algorithms", "Graphs"]
cover:
    image: "algorithms/covers/assignment-problem.png"
    alt: "Assignment problem algorithm thumbnail"
---

The **assignment problem** is a fundamental combinatorial optimization problem: given $n$ agents and $n$ tasks, where assigning agent $i$ to task $j$ incurs cost $C_{ij}$, find a bijection $f : \{1, \dots, n\} \to \{1, \dots, n\}$ that assigns each agent to a distinct task while minimizing total cost:

$$
\min_{f} \sum_{i=1}^{n} C_{i, f(i)}
$$

In graph theory, this is equivalent to finding a **minimum-weight perfect matching** in a weighted bipartite graph $G = (A \cup T, E)$.

## Variants and Linear Programming Formulation

{{< algo-sim algo="assignment-problem" family="graph" gif="../../algorithms/gifs/assignment-problem.gif" alt="Step-by-step visualization of Assignment problem" >}}

- **Balanced vs. Unbalanced**: If $\lvert A \rvert \ne \lvert T \rvert$, the problem is *unbalanced*. Adding dummy nodes with zero-cost edges (or dummy edges with $\infty$ cost if a matching is forbidden) reduces it to the balanced case.
- **Maximization**: Maximizing profit $W_{ij}$ reduces to minimization by replacing costs with $C_{ij} = M - W_{ij}$ for $M = \max_{u,v} W_{uv}$.
- **Many-to-Many (Capacitated)**: If agent $i$ can take $c_i$ tasks and task $j$ requires $d_j$ agents, the problem reduces directly to **minimum-cost maximum flow** on a 4-layer network.

### Linear Program and Total Unimodularity

Introducing decision variables $x_{ij} \in \{0, 1\}$ ($1$ if agent $i$ is assigned to task $j$):

$$
\begin{aligned}
\min \quad & \sum_{i=1}^{n} \sum_{j=1}^{n} C_{ij}\, x_{ij} \cr
\text{subject to} \quad & \sum_{j=1}^{n} x_{ij} = 1 \quad \forall i \in A \cr
& \sum_{i=1}^{n} x_{ij} = 1 \quad \forall j \in T \cr
& x_{ij} \ge 0 \quad \forall i, j
\end{aligned}
$$

Because the constraint matrix of a bipartite matching LP is **totally unimodular**, every extreme-point solution of the continuous LP relaxation is automatically integral ($x_{ij} \in \{0, 1\}$).

## Algorithms and Complexity

| Approach | Time Complexity | Notes |
| :--- | :--- | :--- |
| **Brute force** | $O(n!)$ | Enumerates all permutations; infeasible for $n > 12$. |
| **Hungarian (Kuhn–Munkres)** | $O(n^3)$ | Maintains dual potentials $(u_i, v_j)$ and augments along zero-reduced-cost paths. |
| **Hungarian + Fibonacci heap** | $O(mn + n^2 \log n)$ | Fastest strongly polynomial bound for sparse graphs with $m$ edges. |
| **Auction algorithm** | $O(n^3)$ worst-case | Iterative bidding; often faster in practice and easy to parallelize. |

Greedy selection (repeatedly picking the smallest remaining entry) is **not optimal**: for costs $\begin{pmatrix} 1 & 2 \cr 5 & 8 \end{pmatrix}$, greedy picks $(1, 1)$ and $(2, 2)$ for cost $1 + 8 = 9$, whereas the optimal matching is $(1, 2)$ and $(2, 1)$ with cost $2 + 5 = 7$.

## C# Implementation

The following C# implementation solves the balanced (or rectangular $n \times m$ with $n \le m$) assignment problem in $O(n^2 m)$ time using the potential-based **Hungarian algorithm**.

```csharp
using System;

public static class HungarianAssignment
{
    public readonly record struct AssignmentResult(double TotalCost, int[] TaskForAgent);

    /// <summary>
    /// Solves the minimum-cost assignment problem for an n x m cost matrix (n <= m).
    /// Returns the minimum total cost and TaskForAgent[i] = assigned task index for agent i.
    /// </summary>
    public static AssignmentResult Solve(double[,] cost)
    {
        int n = cost.GetLength(0);
        int m = cost.GetLength(1);
        if (n > m)
            throw new ArgumentException("Number of agents (rows) must be <= number of tasks (columns).");

        // 1-indexed arrays for clean sentinel handling (index 0 = dummy)
        var u = new double[n + 1];
        var v = new double[m + 1];
        var p = new int[m + 1];   // p[j] = agent assigned to task j
        var way = new int[m + 1]; // predecessor task on alternating path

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

                // Update dual potentials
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

            // Augment matching along the alternating path
            do
            {
                int j1 = way[j0];
                p[j0] = p[j1];
                j0 = j1;
            } while (j0 != 0);
        }

        var taskForAgent = new int[n];
        for (int j = 1; j <= m; j++)
        {
            if (p[j] > 0)
                taskForAgent[p[j] - 1] = j - 1;
        }

        return new AssignmentResult(-v[0], taskForAgent);
    }
}
```

## Related Guide

- [Graphs Algorithms]({{< relref "graph-and-pathfinding" >}})
