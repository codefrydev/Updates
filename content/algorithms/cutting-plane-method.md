---
title: "Cutting-plane method"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The cutting-plane method iteratively tightens a linear relaxation of an integer or convex optimization problem by adding valid linear inequalities (cuts) that separate fractional or non-optimal points."
tags: ["Algorithms", "Optimization"]
keywords: ["Cutting-plane method", "Algorithms", "Optimization"]
cover:
    image: "algorithms/covers/cutting-plane-method.png"
    alt: "Cutting-plane method algorithm thumbnail"
---

The **cutting-plane method** is an iterative optimization technique that refines a linear relaxation of a hard optimization problem—such as a Mixed-Integer Linear Program (MILP) or a non-differentiable convex program—by adding linear inequalities called **cuts**. Each cut eliminates the current relaxed optimum without removing any valid feasible solution.

## Cutting Planes for Integer Programming (Gomory's Cut)

{{< algo-sim algo="cutting-plane-method" family="optimization" gif="../../algorithms/gifs/cutting-plane-method.gif" alt="Step-by-step visualization of Cutting-plane method" >}}

Consider an integer linear program (ILP) in standard form:

$$
\max \; c^T x \quad \text{subject to} \quad Ax \le b,\; x \ge 0,\; x \in \mathbb{Z}^n
$$

1. **Solve the LP Relaxation:** Drop the integrality constraint $x \in \mathbb{Z}^n$ and solve the continuous LP using the simplex method.
2. **Check Integrality:** If the optimal vertex $x^*$ is already integer-valued, it is optimal for the ILP.
3. **Generate a Cut:** Otherwise, select a basic variable $x_i$ with a fractional value $\bar{b}_i \notin \mathbb{Z}$. From the final simplex tableau row:
   $$
   x_i + \sum_{j \in N} \bar{a}_{i,j} x_j = \bar{b}_i
   $$
   let $f(v) = v - \lfloor v \rfloor \in [0, 1)$ denote the fractional part. Splitting coefficients into integer and fractional parts yields **Gomory's fractional cut**:
   $$
   \sum_{j \in N} f(\bar{a}_{i,j}) x_j \ge f(\bar{b}_i)
   $$
   Every integer feasible solution satisfies this inequality, while the current LP optimum (where all non-basic variables $x_j = 0$) violates it since $0 < f(\bar{b}_i)$.
4. **Re-optimize:** Add the cut to the LP relaxation and re-solve (typically with dual simplex).

In modern MILP solvers, pure cutting-plane loops are combined with branch-and-bound into **branch-and-cut**, avoiding the slow tail convergence and numerical ill-conditioning of pure Gomory cuts.

## Cutting Planes for Convex Optimization (Kelley's Method)

For minimizing a non-differentiable convex function $f(x)$ over a convex polytope $P$, **Kelley's cutting-plane method** replaces $f$ with a piecewise-linear lower approximation built from supporting hyperplanes (subgradients $g_k \in \partial f(x_k)$):

$$
\hat{f}_k(x) = \max_{1 \le j \le k} \left( f(x_j) + g_j^T (x - x_j) \right)
$$

At each iteration, minimizing $\hat{f}_k(x)$ over $P$ is a linear program. Evaluating $f$ and a subgradient at the new point adds one more linear cut, tightening the outer approximation until the gap $f(x_{\text{best}}) - \hat{f}_k(x_{k+1})$ is within tolerance.

## Complexity and Trade-offs

- **Exactness:** For pure integer programs with bounded feasible regions, finitely many Gomory cuts suffice in theory, though numerical precision can degrade if cuts accumulate without bound.
- **Branch-and-Cut Synergy:** Tightening the LP relaxation at the root node and tree nodes dramatically reduces the number of branches explored.
- **Dual / Column Generation:** Adding cutting planes in the primal is mathematically dual to **delayed column generation** (e.g., Dantzig–Wolfe decomposition) in the dual problem.

## C# Implementation

The following C# implementation demonstrates **Kelley's cutting-plane method** on a 1D/multi-dimensional convex function using subgradient cuts, and also includes a helper that computes **Gomory fractional cut coefficients** from a simplex tableau row.

```csharp
using System;
using System.Collections.Generic;

public static class CuttingPlaneMethods
{
    public sealed record Cut(double ValueAtPoint, double[] Point, double[] Subgradient);

    /// <summary>
    /// Computes Gomory's fractional cut: sum(f(a_j) * x_j) >= f(b_i)
    /// from a simplex tableau row: x_i + sum(a_j * x_j) = b_i.
    /// </summary>
    public static (double[] NonBasicCoeffs, double Rhs) ComputeGomoryCut(
        double[] tableauRowCoeffs,
        double rhsValue)
    {
        static double Frac(double v) => v - Math.Floor(v);

        var cutCoeffs = new double[tableauRowCoeffs.Length];
        for (int j = 0; j < tableauRowCoeffs.Length; j++)
            cutCoeffs[j] = Frac(tableauRowCoeffs[j]);

        return (cutCoeffs, Frac(rhsValue));
    }

    /// <summary>
    /// Minimizes a 1D convex function f(x) over [low, high] using Kelley's cutting-plane method.
    /// Returns the best point found and its objective value.
    /// </summary>
    public static (double BestX, double BestF) MinimizeConvex1D(
        Func<double, double> f,
        Func<double, double> subgradient,
        double low,
        double high,
        double tolerance = 1e-6,
        int maxIterations = 100)
    {
        var cuts = new List<(double X, double Fx, double Grad)>();
        double x = 0.5 * (low + high);
        double bestX = x;
        double bestF = f(x);
        cuts.Add((x, bestF, subgradient(x)));

        for (int iter = 0; iter < maxIterations; iter++)
        {
            // Find x in [low, high] minimizing max_j (f_j + g_j * (x - x_j))
            // by sampling intersection breakpoints and endpoints of the upper envelope.
            var candidates = new List<double> { low, high };
            for (int i = 0; i < cuts.Count; i++)
            {
                for (int j = i + 1; j < cuts.Count; j++)
                {
                    double dg = cuts[i].Grad - cuts[j].Grad;
                    if (Math.Abs(dg) < 1e-12) continue;
                    double xInt = (cuts[j].Fx - cuts[j].Grad * cuts[j].X -
                                   (cuts[i].Fx - cuts[i].Grad * cuts[i].X)) / dg;
                    if (xInt >= low && xInt <= high)
                        candidates.Add(xInt);
                }
            }

            double nextX = low;
            double lowerBound = double.PositiveInfinity;
            foreach (double cand in candidates)
            {
                double modelVal = double.NegativeInfinity;
                foreach (var c in cuts)
                {
                    double v = c.Fx + c.Grad * (cand - c.X);
                    if (v > modelVal) modelVal = v;
                }
                if (modelVal < lowerBound)
                {
                    lowerBound = modelVal;
                    nextX = cand;
                }
            }

            double fx = f(nextX);
            if (fx < bestF)
            {
                bestF = fx;
                bestX = nextX;
            }

            if (bestF - lowerBound <= tolerance)
                break;

            cuts.Add((nextX, fx, subgradient(nextX)));
        }

        return (bestX, bestF);
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
