---
title: "Interior-point method"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Interior-point (barrier) methods solve linear and convex optimization problems in polynomial time by following the central path through the interior of the feasible region."
tags: ["Algorithms", "Optimization"]
keywords: ["Interior-point method", "Algorithms", "Optimization"]
cover:
    image: "algorithms/covers/interior-point-method.png"
    alt: "Interior-point method algorithm thumbnail"
---

**Interior-point methods** (IPMs, also called **barrier methods**) are polynomial-time algorithms for solving linear programming (LP) and convex optimization problems. Unlike active-set algorithms such as the **simplex method**—which walk along the boundary vertices of the feasible polytope—an interior-point method approaches the optimum by traversing the **strict interior** of the feasible region.

## Logarithmic Barrier and the Central Path

{{< algo-sim algo="interior-point-method" family="optimization" gif="../../algorithms/gifs/interior-point-method.gif" alt="Step-by-step visualization of Interior-point method" >}}

Consider a linear program in inequality form:

$$\min_{x \in \mathbb{R}^n} c^\top x \quad \text{subject to} \quad a_i^\top x \le b_i \quad (i = 1, \dots, m)$$

To eliminate the inequality constraints, we add a smooth **logarithmic barrier** $\phi(x)$ that grows to $+\infty$ as $x$ approaches any constraint boundary $a_i^\top x = b_i$:

$$\phi(x) = -\sum_{i=1}^{m} \ln(b_i - a_i^\top x)$$

For a penalty parameter $t > 0$, we define the unconstrained barrier objective:

$$f_t(x) = t \cdot c^\top x + \phi(x)$$

The unique minimizer $x^*(t) = \arg\min_x f_t(x)$ traces a smooth curve called the **central path** as $t \to \infty$. At $x^*(t)$, the suboptimality gap is bounded by:

$$c^\top x^*(t) - c^* \le \frac{m}{t}$$

## Path-Following Algorithm

Given a strictly feasible starting point $x^{(0)}$ ($a_i^\top x^{(0)} < b_i$ for all $i$), an initial $t > 0$, and tolerance $\varepsilon > 0$:

1. **Centering Step (Newton's Method)**: Minimize $f_t(x)$ using damped Newton steps. With $s_i = b_i - a_i^\top x > 0$ and $d_i = 1 / s_i$:
   $$\nabla f_t(x) = t c + A^\top d, \qquad \nabla^2 f_t(x) = A^\top \operatorname{diag}(d^2) A$$
   Solve $\nabla^2 f_t(x) \, \Delta x = -\nabla f_t(x)$ and apply backtracking line search while keeping $A(x + \alpha \Delta x) < b$.
2. **Stopping Check**: If $m / t < \varepsilon$, return $x$.
3. **Barrier Update**: Increase $t \leftarrow \mu t$ ($\mu > 1$) and repeat from step 1.

If no strictly feasible starting point is known, a **Phase I** problem ($\min s$ subject to $a_i^\top x - b_i \le s$) finds one or certifies infeasibility.

## Complexity and Trade-offs

- **Worst-Case Complexity**: Short-step path-following ($\mu = 1 + O(1/\sqrt{m})$) requires $O(\sqrt{m} \ln(m / \varepsilon))$ Newton steps total. Each Newton step solves an $n \times n$ linear system in $O(n^3)$ (dense) or via sparse Cholesky factorization.
- **Practical Performance**: Long-step methods ($\mu \in [5, 20]$) and **primal–dual predictor–corrector** methods (Mehrotra) typically converge in **20–50 iterations** regardless of problem size.
- **IPM vs. Simplex**: IPMs excel on massive sparse problems and general convex programs (SOCP, SDP), whereas the simplex method is often faster for small/medium LPs and warm-starting after minor constraint changes.

## C# Implementation

The following self-contained C# implementation solves $\min c^\top x$ subject to $Ax \le b$ via a logarithmic-barrier path-following interior-point method, given a strictly feasible starting point $x_0$:

```csharp
using System;

public static class InteriorPointSolver
{
    /// <summary>
    /// Minimizes c^T x subject to A x <= b using a log-barrier path-following IPM.
    /// x0 must be strictly feasible (A * x0 < b).
    /// </summary>
    public static double[] Solve(
        double[,] a,
        double[] b,
        double[] c,
        double[] x0,
        double tolerance = 1e-6,
        double mu = 10.0)
    {
        int m = a.GetLength(0);
        int n = a.GetLength(1);
        var x = (double[])x0.Clone();

        double t = 1.0;
        const double newtonTol = 1e-6;

        while ((double)m / t >= tolerance)
        {
            // Centering step: minimize t * c^T x + phi(x) via damped Newton's method
            for (int iter = 0; iter < 50; iter++)
            {
                var d = new double[m];
                for (int i = 0; i < m; i++)
                {
                    double ax = 0.0;
                    for (int j = 0; j < n; j++) ax += a[i, j] * x[j];
                    double slack = b[i] - ax;
                    if (slack <= 0.0) throw new InvalidOperationException("Point left feasible interior.");
                    d[i] = 1.0 / slack;
                }

                // Gradient g = t * c + A^T * d
                var grad = new double[n];
                for (int j = 0; j < n; j++)
                {
                    double sum = t * c[j];
                    for (int i = 0; i < m; i++) sum += a[i, j] * d[i];
                    grad[j] = sum;
                }

                // Hessian H = A^T * diag(d^2) * A
                var hess = new double[n, n];
                for (int i = 0; i < m; i++)
                {
                    double w = d[i] * d[i];
                    for (int j = 0; j < n; j++)
                    {
                        for (int k = j; k < n; k++)
                        {
                            hess[j, k] += w * a[i, j] * a[i, k];
                        }
                    }
                }
                for (int j = 0; j < n; j++)
                {
                    for (int k = 0; k < j; k++) hess[j, k] = hess[k, j];
                }

                // Newton step: H * dx = -grad
                var rhs = new double[n];
                for (int j = 0; j < n; j++) rhs[j] = -grad[j];
                double[] dx = SolveLinearSystem(hess, rhs);

                double lambdaSq = 0.0;
                for (int j = 0; j < n; j++) lambdaSq -= grad[j] * dx[j];
                if (lambdaSq / 2.0 <= newtonTol) break;

                // Backtracking line search preserving strict feasibility
                double step = 1.0;
                while (!IsStrictlyFeasible(a, b, x, dx, step))
                {
                    step *= 0.5;
                }

                double fx = EvaluateBarrierObjective(a, b, c, x, t);
                double gradDotDx = -lambdaSq;
                while (step > 1e-12)
                {
                    var candidate = AddScaled(x, dx, step);
                    if (EvaluateBarrierObjective(a, b, c, candidate, t) <= fx + 0.01 * step * gradDotDx)
                    {
                        x = candidate;
                        break;
                    }
                    step *= 0.5;
                }
            }

            t *= mu;
        }

        return x;
    }

    private static bool IsStrictlyFeasible(double[,] a, double[] b, double[] x, double[] dx, double step)
    {
        int m = a.GetLength(0);
        int n = a.GetLength(1);
        for (int i = 0; i < m; i++)
        {
            double ax = 0.0;
            for (int j = 0; j < n; j++) ax += a[i, j] * (x[j] + step * dx[j]);
            if (ax >= b[i]) return false;
        }
        return true;
    }

    private static double EvaluateBarrierObjective(double[,] a, double[] b, double[] c, double[] x, double t)
    {
        int m = a.GetLength(0);
        int n = a.GetLength(1);
        double obj = 0.0;
        for (int j = 0; j < n; j++) obj += c[j] * x[j];
        obj *= t;

        for (int i = 0; i < m; i++)
        {
            double ax = 0.0;
            for (int j = 0; j < n; j++) ax += a[i, j] * x[j];
            obj -= Math.Log(b[i] - ax);
        }
        return obj;
    }

    private static double[] AddScaled(double[] x, double[] dx, double step)
    {
        var result = new double[x.Length];
        for (int i = 0; i < x.Length; i++) result[i] = x[i] + step * dx[i];
        return result;
    }

    private static double[] SolveLinearSystem(double[,] matrix, double[] rhs)
    {
        int n = rhs.Length;
        var a = (double[,])matrix.Clone();
        var b = (double[])rhs.Clone();

        for (int k = 0; k < n; k++)
        {
            int pivot = k;
            double maxVal = Math.Abs(a[k, k]);
            for (int i = k + 1; i < n; i++)
            {
                if (Math.Abs(a[i, k]) > maxVal)
                {
                    maxVal = Math.Abs(a[i, k]);
                    pivot = i;
                }
            }

            if (pivot != k)
            {
                for (int j = k; j < n; j++) (a[k, j], a[pivot, j]) = (a[pivot, j], a[k, j]);
                (b[k], b[pivot]) = (b[pivot], b[k]);
            }

            for (int i = k + 1; i < n; i++)
            {
                double factor = a[i, k] / a[k, k];
                for (int j = k; j < n; j++) a[i, j] -= factor * a[k, j];
                b[i] -= factor * b[k];
            }
        }

        var x = new double[n];
        for (int i = n - 1; i >= 0; i--)
        {
            double sum = b[i];
            for (int j = i + 1; j < n; j++) sum -= a[i, j] * x[j];
            x[i] = sum / a[i, i];
        }
        return x;
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
