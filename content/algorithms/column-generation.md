---
title: "Column generation"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Column generation solves large linear programs by starting with a small subset of variables and iteratively generating only improving columns via a pricing subproblem."
tags: ["Algorithms", "Optimization"]
keywords: ["Column generation", "Delayed column generation", "Linear programming", "Cutting stock", "Reduced cost"]
cover:
    image: "algorithms/covers/column-generation.png"
    alt: "Column generation algorithm thumbnail"
---

**Column generation** (or **delayed column generation**) is an exact optimization technique for solving linear programs (LPs) with an intractably large number of decision variables (columns). Because most variables in an optimal basic feasible solution are zero, column generation avoids enumerating all columns upfront. Instead, it solves a **Restricted Master Problem (RMP)** over a small active subset of columns and iteratively queries a **pricing subproblem** to generate only those columns that can improve the objective.

Classic applications include the **cutting stock problem**, **Dantzig–Wolfe decomposition**, **vehicle routing**, and **crew scheduling**.

## Mathematical Formulation

{{< algo-sim algo="column-generation" family="optimization" gif="../../algorithms/gifs/column-generation.gif" alt="Step-by-step visualization of Column generation" >}}

Consider a primal LP in standard form and its dual:

$$\begin{aligned}
\min_{x \ge 0} \quad & c^T x \cr
\text{s.t.} \quad & A x = b
\end{aligned}
\qquad\qquad
\begin{aligned}
\max_{\pi} \quad & \pi^T b \cr
\text{s.t.} \quad & \pi^T A \le c^T
\end{aligned}$$

Suppose the RMP includes only a subset of columns, and $(\bar{x}, \bar{\pi})$ are the optimal primal and dual solutions of the current RMP. For any candidate column $A_j$ with objective coefficient $c_j$, its **reduced cost** is:

$$\bar{c}_j = c_j - \bar{\pi}^T A_j$$

By LP duality and the simplex optimality condition:

- If $\bar{c}_j < 0$, adding column $A_j$ to the RMP can decrease the objective value.
- If $\min_j \bar{c}_j \ge 0$, then $\bar{\pi}$ is dual feasible for the *full* LP, so $\bar{x}$ is **globally optimal** for the full LP.

## Algorithm

1. **Initialize** the RMP with a small set of columns that yields a feasible basic solution (e.g., trivial single-item patterns in cutting stock).
2. **Solve the RMP** to obtain optimal primal values $\bar{x}$ and dual multipliers $\bar{\pi}$.
3. **Solve the pricing subproblem**: find a valid column $A_j$ minimizing the reduced cost $c_j - \bar{\pi}^T A_j$.
4. **Check optimality**:
   - If $\min_j (c_j - \bar{\pi}^T A_j) < 0$, add the new column to the RMP and return to step 2.
   - Otherwise, stop: the current RMP solution is optimal for the full problem.

The effectiveness of column generation hinges on the pricing subproblem having exploitable combinatorial structure—for example, an **unbounded knapsack problem** in 1D cutting stock, or a **shortest path problem with resource constraints** in vehicle routing.

## Complexity & Trade-offs

- **Strengths**: Handles LPs with exponentially many variables (e.g., all feasible cutting patterns or routes) in practical time; provides tight LP bounds inside **Branch-and-Price** frameworks for integer programming.
- **Weaknesses**: Can suffer from the **tailing-off effect** (many iterations with tiny objective improvements near optimality) and dual oscillation, often mitigated with dual stabilization techniques.

## C# Implementation

Below is a complete column-generation solver for the **1D Cutting Stock Problem** LP relaxation, pairing a simplex-based RMP with a dynamic-programming unbounded knapsack pricing subproblem.

```csharp
using System;
using System.Collections.Generic;

public static class CuttingStockColumnGeneration
{
    public sealed record Result(double MinRolls, List<(int[] Pattern, double Count)> UsedPatterns);

    public static Result Solve(int stockWidth, int[] itemWidths, int[] demands)
    {
        int m = itemWidths.Length;
        var patterns = new List<int[]>();

        // Initial basis: single-item patterns (1 unit of item i per roll)
        for (int i = 0; i < m; i++)
        {
            int[] pat = new int[m];
            pat[i] = 1;
            patterns.Add(pat);
        }

        // Simplex tableau: m constraint rows + 1 objective row.
        // Columns 0..m-1 remain the initial identity columns, so B^-1 is stored in cols 0..m-1.
        var tableau = new double[m + 1][];
        for (int i = 0; i < m; i++)
        {
            tableau[i] = new double[m + 1]; // last column is RHS
            tableau[i][i] = 1.0;
            tableau[i][m] = demands[i];
        }

        tableau[m] = new double[m + 1];
        double initialObj = 0;
        for (int i = 0; i < m; i++)
            initialObj += demands[i];
        tableau[m][m] = -initialObj;

        int[] basis = new int[m];
        for (int i = 0; i < m; i++)
            basis[i] = i;

        const double eps = 1e-9;

        while (true)
        {
            RunSimplex(tableau, basis, m, patterns.Count, eps);

            // Duals: row[m][i] = c_i - pi_i = 1 - pi_i  =>  pi_i = 1 - row[m][i]
            double[] duals = new double[m];
            for (int i = 0; i < m; i++)
                duals[i] = 1.0 - tableau[m][i];

            var (bestValue, newPattern) = SolveUnboundedKnapsack(stockWidth, itemWidths, duals);
            if (bestValue <= 1.0 + eps)
                break; // Reduced cost 1 - bestValue >= 0: globally optimal

            patterns.Add(newPattern);
            AppendColumn(tableau, m, newPattern, 1.0, duals);
        }

        var used = new List<(int[] Pattern, double Count)>();
        int rhsCol = tableau[0].Length - 1;
        for (int r = 0; r < m; r++)
        {
            if (tableau[r][rhsCol] > eps)
                used.Add((patterns[basis[r]], tableau[r][rhsCol]));
        }

        return new Result(-tableau[m][rhsCol], used);
    }

    private static (double BestValue, int[] Counts) SolveUnboundedKnapsack(
        int capacity, int[] weights, double[] values)
    {
        double[] dp = new double[capacity + 1];
        int[] choice = new int[capacity + 1];
        Array.Fill(choice, -1);

        for (int w = 1; w <= capacity; w++)
        {
            dp[w] = dp[w - 1];
            for (int i = 0; i < weights.Length; i++)
            {
                if (weights[i] <= w)
                {
                    double cand = dp[w - weights[i]] + values[i];
                    if (cand > dp[w] + 1e-12)
                    {
                        dp[w] = cand;
                        choice[w] = i;
                    }
                }
            }
        }

        int[] counts = new int[weights.Length];
        int cur = capacity;
        while (cur > 0)
        {
            int item = choice[cur];
            if (item < 0)
            {
                cur--;
            }
            else
            {
                counts[item]++;
                cur -= weights[item];
            }
        }

        return (dp[capacity], counts);
    }

    private static void AppendColumn(double[][] tableau, int m, int[] rawCol, double cost, double[] duals)
    {
        int oldCols = tableau[0].Length;
        for (int r = 0; r <= m; r++)
        {
            Array.Resize(ref tableau[r], oldCols + 1);
            tableau[r][oldCols] = tableau[r][oldCols - 1]; // shift RHS right
        }

        int newColIdx = oldCols - 1;
        for (int r = 0; r < m; r++)
        {
            double transformed = 0;
            for (int k = 0; k < m; k++)
                transformed += tableau[r][k] * rawCol[k]; // B^-1 * rawCol
            tableau[r][newColIdx] = transformed;
        }

        double reducedCost = cost;
        for (int i = 0; i < m; i++)
            reducedCost -= duals[i] * rawCol[i];
        tableau[m][newColIdx] = reducedCost;
    }

    private static void RunSimplex(double[][] tableau, int[] basis, int m, int numVars, double eps)
    {
        int rhsCol = numVars;
        while (true)
        {
            int enter = -1;
            double mostNeg = -eps;
            for (int j = 0; j < numVars; j++)
            {
                if (tableau[m][j] < mostNeg)
                {
                    mostNeg = tableau[m][j];
                    enter = j;
                }
            }

            if (enter == -1)
                break;

            int leave = -1;
            double minRatio = double.PositiveInfinity;
            for (int r = 0; r < m; r++)
            {
                double a = tableau[r][enter];
                if (a > eps)
                {
                    double ratio = tableau[r][rhsCol] / a;
                    if (ratio < minRatio)
                    {
                        minRatio = ratio;
                        leave = r;
                    }
                }
            }

            if (leave == -1)
                throw new InvalidOperationException("Unbounded LP.");

            double pivot = tableau[leave][enter];
            for (int j = 0; j <= rhsCol; j++)
                tableau[leave][j] /= pivot;

            for (int r = 0; r <= m; r++)
            {
                if (r == leave)
                    continue;
                double factor = tableau[r][enter];
                if (Math.Abs(factor) > 1e-15)
                {
                    for (int j = 0; j <= rhsCol; j++)
                        tableau[r][j] -= factor * tableau[leave][j];
                }
            }

            basis[leave] = enter;
        }
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
