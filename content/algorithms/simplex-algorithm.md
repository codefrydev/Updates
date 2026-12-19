---
title: "Simplex algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "George Dantzig's pivoting algorithm for linear programming that traverses vertices of a convex polytope to find an optimal basic feasible solution."
tags: ["Algorithms", "Optimization"]
keywords: ["Simplex algorithm", "Algorithms", "Optimization", "Linear programming", "Dantzig"]
cover:
    image: "algorithms/covers/simplex-algorithm.png"
    alt: "Simplex algorithm algorithm thumbnail"
---

The **simplex algorithm** (or **simplex method**), developed by George Dantzig in 1947, is a foundational algorithm for solving **linear programming (LP)** problems. Geometrically, the constraints of a linear program define a convex polytope, and if a finite optimum exists, it is attained at least at one vertex—a **basic feasible solution (BFS)**. The simplex algorithm starts at a vertex and walks along edges of the polytope in directions that never decrease (and typically strictly increase) the objective function until an optimal vertex is reached or unboundedness is detected.

## Standard Form and Tableau

{{< algo-sim algo="simplex-algorithm" family="optimization" gif="../../algorithms/gifs/simplex-algorithm.gif" alt="Step-by-step visualization of Simplex algorithm" >}}

Any linear program can be converted into standard form by shifting lower bounds, introducing non-negative **slack** (or **surplus**) variables for inequalities, and splitting unrestricted variables into $x = x^+ - x^-$ with $x^+, x^- \ge 0$:

$$
\begin{aligned}
\text{maximize} \quad & c^T x \cr
\text{subject to} \quad & Ax = b, \quad x \ge 0
\end{aligned}
$$

where $A \in \mathbb{R}^{m \times n}$, $b \in \mathbb{R}_{\ge 0}^m$, and $c \in \mathbb{R}^n$.

A **simplex tableau** stores the system and objective row together. When $m$ columns of $A$ form an identity matrix $I_m$, those $m$ variables are **basic variables** (taking values $b_r$) and the remaining variables are **non-basic** (set to $0$):

$$
\begin{pmatrix}
1 & -c_N^T & 0 & z_B \cr
0 & D & I_m & \hat{b}
\end{pmatrix}
$$

## How the Algorithm Works

Each iteration performs a **pivot operation** that exchanges one non-basic variable (entering the basis) with one basic variable (leaving the basis):

1. **Optimality Check & Entering Variable:** Inspect the reduced costs in the objective row. For maximization, if all entries in the objective row are $\ge 0$, the current BFS is optimal. Otherwise, pick a pivot column $c$ with a negative objective-row entry (e.g., most negative, or smallest index under **Bland's rule**).
2. **Minimum Ratio Test & Leaving Variable:** Among all rows $r$ with $\hat{a}_{rc} > 0$, compute the ratio $\hat{b}_r / \hat{a}_{rc}$. If no row has $\hat{a}_{rc} > 0$, the entering variable can increase without bound and the LP is **unbounded**. Otherwise, choose the row $r$ minimizing $\hat{b}_r / \hat{a}_{rc}$ so all basic variables remain non-negative.
3. **Pivot:** Scale row $r$ by $1 / \hat{a}_{rc}$ and eliminate column $c$ from all other rows (including the objective row) via elementary row operations.

### Two-Phase Method

When an obvious initial BFS is not available (e.g., equality or $\ge$ constraints), **Phase I** introduces artificial variables and minimizes their sum. If the Phase I minimum is $0$, the artificial variables are dropped and **Phase II** optimizes the original objective; if the Phase I minimum is $> 0$, the original LP is **infeasible**.

## Complexity and Practical Behavior

- **Worst-Case Complexity:** Exponential—the Klee–Minty cube forces $2^n - 1$ pivots under Dantzig's most-negative-coefficient rule.
- **Practical / Smoothed Complexity:** Remarkably fast in practice, typically requiring $O(m)$ to $O(m \log n)$ pivots. Smoothed analysis (Spielman and Teng, 2004) proved polynomial expected runtime under small random perturbations.
- **Degeneracy and Cycling:** When some $\hat{b}_r = 0$, a pivot may produce zero objective improvement (*stalling*) or revisit a basis (*cycling*). **Bland's rule** (choosing the lowest-indexed eligible entering and leaving variables) guarantees finite termination without cycling.
- **Revised Simplex:** Large-scale solvers avoid storing the full tableau, instead maintaining an LU factorization of the $m \times m$ basis matrix $B$ to exploit sparsity.

## C# Implementation

The following C# implementation solves standard inequality-constrained linear programs ($\max c^T x$ subject to $Ax \le b, x \ge 0, b \ge 0$) using tableau pivoting with Bland's anti-cycling rule.

```csharp
using System;

public static class SimplexSolver
{
    public enum Status { Optimal, Unbounded }

    public sealed record Result(Status Status, double ObjectiveValue, double[] Variables);

    /// <summary>
    /// Maximizes c^T x subject to A x <= b, x >= 0 (requires b >= 0).
    /// </summary>
    public static Result Maximize(double[,] a, double[] b, double[] c, double eps = 1e-9)
    {
        int m = b.Length;
        int n = c.Length;

        for (int i = 0; i < m; i++)
        {
            if (b[i] < -eps)
                throw new ArgumentException("All b[i] must be non-negative for single-phase simplex.", nameof(b));
        }

        // Tableau dimensions: (m + 1) rows x (n + m + 1) columns
        // Columns 0..n-1: decision variables; n..n+m-1: slack variables; n+m: RHS
        int cols = n + m + 1;
        double[,] tab = new double[m + 1, cols];
        int[] basis = new int[m];

        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < n; j++)
                tab[i, j] = a[i, j];
            tab[i, n + i] = 1.0;
            tab[i, cols - 1] = b[i];
            basis[i] = n + i;
        }

        for (int j = 0; j < n; j++)
            tab[m, j] = -c[j];

        while (true)
        {
            // Bland's rule: first column with negative reduced cost
            int pivotCol = -1;
            for (int j = 0; j < cols - 1; j++)
            {
                if (tab[m, j] < -eps)
                {
                    pivotCol = j;
                    break;
                }
            }

            if (pivotCol == -1)
                break; // Optimal solution reached

            // Minimum ratio test with Bland's tie-breaking on basis index
            int pivotRow = -1;
            double minRatio = double.PositiveInfinity;
            for (int i = 0; i < m; i++)
            {
                double coeff = tab[i, pivotCol];
                if (coeff > eps)
                {
                    double ratio = tab[i, cols - 1] / coeff;
                    if (ratio < minRatio - eps ||
                        (Math.Abs(ratio - minRatio) <= eps && (pivotRow == -1 || basis[i] < basis[pivotRow])))
                    {
                        minRatio = ratio;
                        pivotRow = i;
                    }
                }
            }

            if (pivotRow == -1)
                return new Result(Status.Unbounded, double.PositiveInfinity, Array.Empty<double>());

            Pivot(tab, pivotRow, pivotCol, m + 1, cols);
            basis[pivotRow] = pivotCol;
        }

        double[] x = new double[n];
        for (int i = 0; i < m; i++)
        {
            if (basis[i] < n)
                x[basis[i]] = tab[i, cols - 1];
        }

        return new Result(Status.Optimal, tab[m, cols - 1], x);
    }

    private static void Pivot(double[,] tab, int pivotRow, int pivotCol, int rows, int cols)
    {
        double inv = 1.0 / tab[pivotRow, pivotCol];
        for (int j = 0; j < cols; j++)
            tab[pivotRow, j] *= inv;
        tab[pivotRow, pivotCol] = 1.0;

        for (int i = 0; i < rows; i++)
        {
            if (i == pivotRow) continue;
            double factor = tab[i, pivotCol];
            if (factor == 0.0) continue;

            for (int j = 0; j < cols; j++)
                tab[i, j] -= factor * tab[pivotRow, j];
            tab[i, pivotCol] = 0.0;
        }
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
