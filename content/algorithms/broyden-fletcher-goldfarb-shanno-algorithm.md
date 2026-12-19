---
title: "Broyden–Fletcher–Goldfarb–Shanno algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A quasi-Newton method for unconstrained nonlinear optimization that approximates the inverse Hessian in O(n^2) time per step using only gradient evaluations."
tags: ["Algorithms", "Optimization"]
keywords: ["BFGS", "Broyden–Fletcher–Goldfarb–Shanno algorithm", "Quasi-Newton", "Optimization", "Algorithms"]
cover:
    image: "algorithms/covers/broyden-fletcher-goldfarb-shanno-algorithm.png"
    alt: "Broyden–Fletcher–Goldfarb–Shanno algorithm algorithm thumbnail"
---

The **Broyden–Fletcher–Goldfarb–Shanno (BFGS)** algorithm is a quasi-Newton iterative method for solving unconstrained nonlinear optimization problems:

$$\min_{\mathbf{x} \in \mathbb{R}^n} f(\mathbf{x})$$

where $f : \mathbb{R}^n \to \mathbb{R}$ is a continuously differentiable scalar objective function. Rather than computing and inverting the exact $n \times n$ Hessian matrix at every step ($O(n^3)$ per iteration in Newton's method), BFGS maintains a symmetric positive-definite approximation to the **inverse Hessian** $H_k \approx (\nabla^2 f(\mathbf{x}_k))^{-1}$ using only gradient evaluations, reducing per-iteration cost to $O(n^2)$.

## Mathematical Formulation

{{< algo-sim algo="broyden-fletcher-goldfarb-shanno-algorithm" family="optimization" gif="../../algorithms/gifs/broyden-fletcher-goldfarb-shanno-algorithm.gif" alt="Step-by-step visualization of Broyden–Fletcher–Goldfarb–Shanno algorithm" >}}

At iteration $k$, given the current point $\mathbf{x}_k$, gradient $\mathbf{g}_k = \nabla f(\mathbf{x}_k)$, and inverse Hessian approximation $H_k$ (typically initialized to $H_0 = I$):

1. **Search Direction:** Compute the quasi-Newton descent direction:
   $$\mathbf{p}_k = -H_k \mathbf{g}_k$$
2. **Line Search:** Find a step size $\alpha_k > 0$ satisfying the **Wolfe conditions** (sufficient decrease and curvature) along $\mathbf{x}_k + \alpha_k \mathbf{p}_k$.
3. **Step & Gradient Difference:**
   $$\mathbf{s}_k = \mathbf{x}_{k+1} - \mathbf{x}_k = \alpha_k \mathbf{p}_k, \qquad \mathbf{y}_k = \nabla f(\mathbf{x}_{k+1}) - \nabla f(\mathbf{x}_k)$$
4. **Inverse Hessian Update (Rank-2 Sherman–Morrison–Woodbury Formula):**
   Let $\rho_k = \frac{1}{\mathbf{y}_k^\top \mathbf{s}_k}$. Provided the curvature condition $\mathbf{y}_k^\top \mathbf{s}_k > 0$ holds, $H_{k+1}$ remains symmetric positive-definite:
   $$H_{k+1} = (I - \rho_k \mathbf{s}_k \mathbf{y}_k^\top) H_k (I - \rho_k \mathbf{y}_k \mathbf{s}_k^\top) + \rho_k \mathbf{s}_k \mathbf{s}_k^\top$$

## Complexity & Trade-offs

| Property | BFGS | Newton's Method | L-BFGS |
| --- | --- | --- | --- |
| Time per iteration | $O(n^2)$ | $O(n^3)$ | $O(mn)$ ($m \ll n$) |
| Memory | $O(n^2)$ | $O(n^2)$ | $O(mn)$ |
| Convergence rate | Superlinear | Quadratic | Superlinear |
| Required derivatives | $\nabla f$ only | $\nabla f$ and $\nabla^2 f$ | $\nabla f$ only |

**Variants:**
- **L-BFGS (Limited-memory BFGS):** Stores only the last $m$ pairs $(\mathbf{s}_i, \mathbf{y}_i)$ (typically $m \in [5, 20]$) instead of the full $n \times n$ matrix $H_k$, making it standard for large-scale machine learning and parameter estimation ($n \gg 10^3$).
- **L-BFGS-B:** Extends L-BFGS to handle simple box constraints $l_i \le x_i \le u_i$.
- **Damped BFGS:** Modifies $\mathbf{y}_k$ when $\mathbf{y}_k^\top \mathbf{s}_k$ is small or negative on non-convex targets.

## C# Implementation

```csharp
using System;

public static class BfgsOptimizer
{
    public static double[] Minimize(
        Func<double[], double> objective,
        Func<double[], double[]> gradient,
        double[] initialGuess,
        double tolerance = 1e-6,
        int maxIterations = 200)
    {
        int n = initialGuess.Length;
        double[] x = (double[])initialGuess.Clone();
        double[] g = gradient(x);

        // Initialize inverse Hessian approximation H = I
        double[,] h = new double[n, n];
        for (int i = 0; i < n; i++) h[i, i] = 1.0;

        for (int iter = 0; iter < maxIterations; iter++)
        {
            if (Norm(g) <= tolerance)
                break;

            // Search direction p = -H * g
            double[] p = new double[n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    p[i] -= h[i, j] * g[j];

            // Backtracking Armijo line search
            double alpha = LineSearch(objective, x, g, p);
            double[] s = new double[n];
            double[] xNext = new double[n];
            for (int i = 0; i < n; i++)
            {
                s[i] = alpha * p[i];
                xNext[i] = x[i] + s[i];
            }

            double[] gNext = gradient(xNext);
            double[] y = new double[n];
            for (int i = 0; i < n; i++)
                y[i] = gNext[i] - g[i];

            double ys = Dot(y, s);
            if (ys > 1e-12)
            {
                double rho = 1.0 / ys;
                double[] hy = new double[n];
                for (int i = 0; i < n; i++)
                    for (int j = 0; j < n; j++)
                        hy[i] += h[i, j] * y[j];

                double yHy = Dot(y, hy);
                double factor = (ys + yHy) * rho * rho;

                // Expanded symmetric update: H_{k+1}
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        h[i, j] += factor * s[i] * s[j]
                                   - rho * (hy[i] * s[j] + s[i] * hy[j]);
                    }
                }
            }

            x = xNext;
            g = gNext;
        }

        return x;
    }

    private static double LineSearch(Func<double[], double> f, double[] x, double[] g, double[] p)
    {
        double alpha = 1.0;
        double f0 = f(x);
        double slope = Dot(g, p);
        double[] candidate = new double[x.Length];

        for (int k = 0; k < 30; k++)
        {
            for (int i = 0; i < x.Length; i++)
                candidate[i] = x[i] + alpha * p[i];

            if (f(candidate) <= f0 + 1e-4 * alpha * slope)
                return alpha;

            alpha *= 0.5;
        }
        return alpha;
    }

    private static double Dot(double[] a, double[] b)
    {
        double sum = 0;
        for (int i = 0; i < a.Length; i++) sum += a[i] * b[i];
        return sum;
    }

    private static double Norm(double[] v) => Math.Sqrt(Dot(v, v));

    public static void Main()
    {
        // Minimize Rosenbrock function: f(x, y) = (1 - x)^2 + 100(y - x^2)^2
        double[] min = Minimize(
            v => Math.Pow(1 - v[0], 2) + 100 * Math.Pow(v[1] - v[0] * v[0], 2),
            v => new[]
            {
                -2 * (1 - v[0]) - 400 * v[0] * (v[1] - v[0] * v[0]),
                200 * (v[1] - v[0] * v[0])
            },
            new[] { -1.2, 1.0 });

        Console.WriteLine($"Minimum at ({min[0]:F5}, {min[1]:F5})"); // (1.00000, 1.00000)
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
