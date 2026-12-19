---
title: "Quasi-Newton method"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Iterative root-finding and optimization methods that approximate the Jacobian or Hessian from successive gradient evaluations."
tags: ["Algorithms", "Optimization"]
keywords: ["Quasi-Newton method", "Algorithms", "Optimization"]
cover:
    image: "algorithms/covers/quasi-newton-method.png"
    alt: "Quasi-Newton method algorithm thumbnail"
---

A **quasi-Newton method** is an iterative algorithm for finding zeros of a vector function or local extrema of a scalar objective $f : \mathbb{R}^n \to \mathbb{R}$ without computing or inverting exact second-order derivatives. Instead of evaluating the full Hessian $H_k = \nabla^2 f(x_k)$ at every step ($O(n^2)$ derivatives and $O(n^3)$ linear solve), quasi-Newton methods maintain a low-rank approximation updated purely from successive **step** and **gradient-difference** vectors.

## The Secant Equation and Update Schemes

{{< algo-sim algo="quasi-newton-method" family="optimization" gif="../../algorithms/gifs/quasi-newton-method.gif" alt="Step-by-step visualization of Quasi-Newton method" >}}

Given a quadratic model around $x_k$:

$$f(x_k + p) \approx f(x_k) + \nabla f(x_k)^\top p + \frac{1}{2} p^\top B_k p,$$

the search direction is $p_k = -B_k^{-1} \nabla f(x_k) = -H_k \nabla f(x_k)$, where $H_k \approx \bigl(\nabla^2 f(x_k)\bigr)^{-1}$. After taking a step $x_{k+1} = x_k + \alpha_k p_k$ with $s_k = x_{k+1} - x_k$ and $y_k = \nabla f(x_{k+1}) - \nabla f(x_k)$, the next approximation $B_{k+1}$ must satisfy the **secant equation**:

$$B_{k+1} s_k = y_k \qquad \Longleftrightarrow \qquad H_{k+1} y_k = s_k.$$

Because $B_{k+1}$ is underdetermined in $n > 1$ dimensions, methods differ in how they choose the minimal-norm symmetric update:

### BFGS Update

The **Broyden–Fletcher–Goldfarb–Shanno (BFGS)** formula updates the inverse Hessian approximation $H_k$ directly in $O(n^2)$ time:

$$H_{k+1} = \bigl(I - \rho_k s_k y_k^\top\bigr) H_k \bigl(I - \rho_k y_k s_k^\top\bigr) + \rho_k s_k s_k^\top, \qquad \rho_k = \frac{1}{y_k^\top s_k}.$$

Whenever the curvature condition $y_k^\top s_k > 0$ holds (guaranteed by a Wolfe line search) and $H_0 \succ 0$, every $H_k$ remains symmetric positive definite, ensuring $p_k$ is always a descent direction.

## Comparison of Variants

| Method | Matrix Stored | Per-Step Cost | Key Property |
| :--- | :--- | :--- | :--- |
| **Newton's method** | Exact Hessian ($n \times n$) | $O(n^3)$ | Quadratic convergence; requires $\nabla^2 f$ |
| **BFGS** | Dense inverse approx ($n \times n$) | $O(n^2)$ | Superlinear convergence; gold standard for medium $n$ |
| **L-BFGS** | Last $m$ vector pairs $(s_i, y_i)$ | $O(m n)$ | Scales to millions of variables |
| **SR1** | Symmetric rank-1 approx | $O(n^2)$ | Can capture indefinite Hessians; may lose positive definiteness |
| **Broyden's method** | Non-symmetric Jacobian approx | $O(n^2)$ | Used for general nonlinear root-finding $g(x) = 0$ |

## C# Implementation (BFGS)

The following C# implementation minimizes a smooth multivariate function using BFGS with an Armijo backtracking line search and curvature guard:

```csharp
using System;

public static class BfgsOptimizer
{
    public static (double[] x, double fx, int iterations) Minimize(
        Func<double[], double> f,
        Func<double[], double[]> grad,
        double[] initialX,
        double tolerance = 1e-7,
        int maxIterations = 500)
    {
        int n = initialX.Length;
        double[] x = (double[])initialX.Clone();
        double fx = f(x);
        double[] g = grad(x);

        // Initialize inverse Hessian approximation H = I
        var h = new double[n, n];
        for (int i = 0; i < n; i++)
        {
            h[i, i] = 1.0;
        }

        for (int iter = 0; iter < maxIterations; iter++)
        {
            if (Norm(g) < tolerance)
            {
                return (x, fx, iter);
            }

            // Search direction p = -H * g
            var p = new double[n];
            for (int i = 0; i < n; i++)
            {
                double sum = 0.0;
                for (int j = 0; j < n; j++)
                {
                    sum += h[i, j] * g[j];
                }
                p[i] = -sum;
            }

            // Backtracking line search (Armijo condition)
            double alpha = 1.0;
            double slope = Dot(g, p);
            double[] xNext = new double[n];
            double fxNext = fx;

            for (int ls = 0; ls < 40; ls++)
            {
                for (int i = 0; i < n; i++)
                {
                    xNext[i] = x[i] + alpha * p[i];
                }
                fxNext = f(xNext);
                if (fxNext <= fx + 1e-4 * alpha * slope)
                {
                    break;
                }
                alpha *= 0.5;
            }

            double[] gNext = grad(xNext);
            var s = new double[n];
            var y = new double[n];
            for (int i = 0; i < n; i++)
            {
                s[i] = xNext[i] - x[i];
                y[i] = gNext[i] - g[i];
            }

            double sy = Dot(s, y);
            if (sy > 1e-12)
            {
                double rho = 1.0 / sy;
                var hy = new double[n];
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        hy[i] += h[i, j] * y[j];
                    }
                }

                double yHy = Dot(y, hy);
                double factor = (sy + yHy) * rho * rho;

                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        h[i, j] += factor * s[i] * s[j] - rho * (hy[i] * s[j] + s[i] * hy[j]);
                    }
                }
            }

            x = xNext;
            fx = fxNext;
            g = gNext;
        }

        return (x, fx, maxIterations);
    }

    private static double Dot(double[] a, double[] b)
    {
        double sum = 0.0;
        for (int i = 0; i < a.Length; i++)
        {
            sum += a[i] * b[i];
        }
        return sum;
    }

    private static double Norm(double[] v) => Math.Sqrt(Dot(v, v));

    public static void Main()
    {
        // Minimize Rosenbrock's function: f(x, y) = (1 - x)^2 + 100(y - x^2)^2
        Func<double[], double> rosenbrock = v =>
            Math.Pow(1.0 - v[0], 2) + 100.0 * Math.Pow(v[1] - v[0] * v[0], 2);

        Func<double[], double[]> rosenbrockGrad = v => new[]
        {
            -2.0 * (1.0 - v[0]) - 400.0 * v[0] * (v[1] - v[0] * v[0]),
            200.0 * (v[1] - v[0] * v[0])
        };

        var (sol, val, iters) = Minimize(rosenbrock, rosenbrockGrad, new[] { -1.2, 1.0 });
        Console.WriteLine($"Converged in {iters} iters: x = ({sol[0]:F6}, {sol[1]:F6}), f(x) = {val:E2}");
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
