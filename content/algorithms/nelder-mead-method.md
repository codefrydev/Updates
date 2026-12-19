---
title: "Nelder–Mead method"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The Nelder–Mead method (downhill simplex) is a derivative-free numerical optimization algorithm that iteratively adapts an (n + 1)-vertex simplex to minimize a multidimensional function."
tags: ["Algorithms", "Optimization"]
keywords: ["Nelder–Mead method", "Downhill simplex", "Derivative-free optimization", "Algorithms", "Optimization"]
cover:
    image: "algorithms/covers/nelder-mead-method.png"
    alt: "Nelder–Mead method algorithm thumbnail"
---

The **Nelder–Mead method** (also called the **downhill simplex method** or **amoeba method**) is a derivative-free numerical optimization heuristic for finding a local minimum of an objective function $f : \mathbb{R}^n \to \mathbb{R}$. Proposed by John Nelder and Roger Mead in 1965, it relies solely on function evaluations—making it useful when derivatives are unavailable, noisy, or expensive to compute.

## How the Algorithm Works

{{< algo-sim algo="nelder-mead-method" family="optimization" gif="../../algorithms/gifs/nelder-mead-method.gif" alt="Step-by-step visualization of Nelder–Mead method" >}}

In $n$ dimensions, the method maintains a **simplex** of $n + 1$ vertices $\mathbf{x}_1, \mathbf{x}_2, \dots, \mathbf{x}_{n+1}$ (a triangle in 2D, a tetrahedron in 3D). Standard parameters are:
- Reflection: $\alpha = 1$
- Expansion: $\gamma = 2$
- Contraction: $\rho = \frac{1}{2}$
- Shrink: $\sigma = \frac{1}{2}$

Each iteration performs the following steps:

1. **Order**: Sort the vertices by objective value so that:
   $$f(\mathbf{x}_1) \le f(\mathbf{x}_2) \le \dots \le f(\mathbf{x}_n) \le f(\mathbf{x}_{n+1})$$
2. **Centroid**: Compute the centroid of all vertices except the worst ($\mathbf{x}_{n+1}$):
   $$\mathbf{x}_o = \frac{1}{n} \sum_{i=1}^{n} \mathbf{x}_i$$
3. **Reflection**: Compute $\mathbf{x}_r = \mathbf{x}_o + \alpha(\mathbf{x}_o - \mathbf{x}_{n+1})$.
   - If $f(\mathbf{x}_1) \le f(\mathbf{x}_r) < f(\mathbf{x}_n)$, replace $\mathbf{x}_{n+1}$ with $\mathbf{x}_r$ and continue.
4. **Expansion**: If $f(\mathbf{x}_r) < f(\mathbf{x}_1)$, compute $\mathbf{x}_e = \mathbf{x}_o + \gamma(\mathbf{x}_r - \mathbf{x}_o)$.
   - Replace $\mathbf{x}_{n+1}$ with $\mathbf{x}_e$ if $f(\mathbf{x}_e) < f(\mathbf{x}_r)$, otherwise with $\mathbf{x}_r$.
5. **Contraction**: If $f(\mathbf{x}_r) \ge f(\mathbf{x}_n)$:
   - *Outside contraction* (when $f(\mathbf{x}_r) < f(\mathbf{x}_{n+1})$): $\mathbf{x}_c = \mathbf{x}_o + \rho(\mathbf{x}_r - \mathbf{x}_o)$. Accept if $f(\mathbf{x}_c) \le f(\mathbf{x}_r)$.
   - *Inside contraction* (when $f(\mathbf{x}_r) \ge f(\mathbf{x}_{n+1})$): $\mathbf{x}_c = \mathbf{x}_o + \rho(\mathbf{x}_{n+1} - \mathbf{x}_o)$. Accept if $f(\mathbf{x}_c) < f(\mathbf{x}_{n+1})$.
6. **Shrink**: If contraction fails, shrink all vertices toward the best point $\mathbf{x}_1$:
   $$\mathbf{x}_i \leftarrow \mathbf{x}_1 + \sigma(\mathbf{x}_i - \mathbf{x}_1) \quad \text{for } i = 2, \dots, n+1$$

The loop terminates when the standard deviation of the simplex function values (or the simplex diameter) falls below a tolerance $\varepsilon$, or when a maximum iteration budget is reached.

## Properties and Trade-offs

- **Low evaluations per step**: Most iterations require only 1 or 2 function evaluations (except shrink steps, which require $n$).
- **No gradients needed**: Handles discontinuous or non-differentiable objectives well in low dimensions ($n \lesssim 10$).
- **Convergence caveats**: Nelder–Mead is a heuristic and is not guaranteed to converge to a stationary point on all smooth functions; performance also degrades as dimension $n$ grows.

## C# Implementation

```csharp
using System;

public static class NelderMead
{
    public static (double[] Point, double Value) Minimize(
        Func<double[], double> objective,
        double[] initialGuess,
        double step = 0.05,
        double tolerance = 1e-8,
        int maxIterations = 1000)
    {
        const double alpha = 1.0;
        const double gamma = 2.0;
        const double rho = 0.5;
        const double sigma = 0.5;

        int n = initialGuess.Length;
        var simplex = new double[n + 1][];
        var values = new double[n + 1];

        simplex[0] = (double[])initialGuess.Clone();
        values[0] = objective(simplex[0]);

        for (int i = 1; i <= n; i++)
        {
            var vertex = (double[])initialGuess.Clone();
            vertex[i - 1] += vertex[i - 1] != 0.0 ? step * vertex[i - 1] : step;
            simplex[i] = vertex;
            values[i] = objective(vertex);
        }

        for (int iter = 0; iter < maxIterations; iter++)
        {
            Array.Sort(values, simplex);

            if (StdDev(values) < tolerance)
                break;

            var centroid = new double[n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    centroid[j] += simplex[i][j];

            for (int j = 0; j < n; j++)
                centroid[j] /= n;

            double[] xr = Combine(centroid, simplex[n], alpha);
            double fr = objective(xr);

            if (fr >= values[0] && fr < values[n - 1])
            {
                simplex[n] = xr;
                values[n] = fr;
                continue;
            }

            if (fr < values[0])
            {
                double[] xe = Combine(centroid, xr, gamma, invertSecond: true);
                double fe = objective(xe);
                simplex[n] = fe < fr ? xe : xr;
                values[n] = fe < fr ? fe : fr;
                continue;
            }

            bool outside = fr < values[n];
            double[] xc = outside
                ? Combine(centroid, xr, rho, invertSecond: true)
                : Combine(centroid, simplex[n], -rho);
            double fc = objective(xc);

            if ((outside && fc <= fr) || (!outside && fc < values[n]))
            {
                simplex[n] = xc;
                values[n] = fc;
                continue;
            }

            // Shrink toward best vertex
            for (int i = 1; i <= n; i++)
            {
                for (int j = 0; j < n; j++)
                    simplex[i][j] = simplex[0][j] + sigma * (simplex[i][j] - simplex[0][j]);
                values[i] = objective(simplex[i]);
            }
        }

        Array.Sort(values, simplex);
        return (simplex[0], values[0]);
    }

    private static double[] Combine(double[] centroid, double[] point, double coeff, bool invertSecond = false)
    {
        var result = new double[centroid.Length];
        for (int i = 0; i < centroid.Length; i++)
        {
            double diff = invertSecond ? (point[i] - centroid[i]) : (centroid[i] - point[i]);
            result[i] = centroid[i] + coeff * diff;
        }
        return result;
    }

    private static double StdDev(double[] values)
    {
        double mean = 0;
        foreach (double v in values) mean += v;
        mean /= values.Length;

        double sumSq = 0;
        foreach (double v in values)
        {
            double d = v - mean;
            sumSq += d * d;
        }
        return Math.Sqrt(sumSq / values.Length);
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
