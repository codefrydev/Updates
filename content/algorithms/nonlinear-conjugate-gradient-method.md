---
title: "Nonlinear conjugate gradient method"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The nonlinear conjugate gradient method extends conjugate gradients to smooth nonlinear optimization using only first-order gradients and line searches."
tags: ["Algorithms", "Optimization"]
keywords: ["Nonlinear conjugate gradient", "Fletcher-Reeves", "Polak-Ribiere", "Gradient optimization", "Algorithms"]
cover:
    image: "algorithms/covers/nonlinear-conjugate-gradient-method.png"
    alt: "Nonlinear conjugate gradient method algorithm thumbnail"
---

The **nonlinear conjugate gradient (NCG) method** generalizes the linear conjugate gradient algorithm to find a local minimum of a smooth nonlinear function $f : \mathbb{R}^n \to \mathbb{R}$ using only its gradient $\nabla f(\mathbf{x})$. Unlike Newton or quasi-Newton (BFGS) methods, NCG does not form or store an $n \times n$ Hessian approximation, giving it $O(n)$ memory complexity—ideal for large-scale problems.

## Algorithm

{{< algo-sim algo="nonlinear-conjugate-gradient-method" family="optimization" gif="../../algorithms/gifs/nonlinear-conjugate-gradient-method.gif" alt="Step-by-step visualization of Nonlinear conjugate gradient method" >}}

Starting from an initial guess $\mathbf{x}_0$, set the initial steepest-descent direction $\mathbf{s}_0 = \Delta \mathbf{x}_0 = -\nabla f(\mathbf{x}_0)$. At each iteration $k \ge 0$:

1. **Line search**: Find a step size $\alpha_k > 0$ that approximately minimizes $f(\mathbf{x}_k + \alpha \mathbf{s}_k)$ (e.g., via Wolfe or backtracking Armijo conditions).
2. **Update iterate**:
   $$\mathbf{x}_{k+1} = \mathbf{x}_k + \alpha_k \mathbf{s}_k$$
3. **Compute steepest descent**:
   $$\Delta \mathbf{x}_{k+1} = -\nabla f(\mathbf{x}_{k+1})$$
4. **Compute conjugacy parameter $\beta_{k+1}$** using one of the standard formulas:
   - **Fletcher–Reeves (FR)**:
     $$\beta_{k+1}^{\text{FR}} = \frac{\Delta \mathbf{x}_{k+1}^\top \Delta \mathbf{x}_{k+1}}{\Delta \mathbf{x}_k^\top \Delta \mathbf{x}_k}$$
   - **Polak–Ribière+ (PR+)**:
     $$\beta_{k+1}^{\text{PR}+} = \max\left(0, \frac{\Delta \mathbf{x}_{k+1}^\top (\Delta \mathbf{x}_{k+1} - \Delta \mathbf{x}_k)}{\Delta \mathbf{x}_k^\top \Delta \mathbf{x}_k}\right)$$
   - **Hestenes–Stiefel (HS)**:
     $$\beta_{k+1}^{\text{HS}} = \frac{\Delta \mathbf{x}_{k+1}^\top (\Delta \mathbf{x}_{k+1} - \Delta \mathbf{x}_k)}{-\mathbf{s}_k^\top (\Delta \mathbf{x}_{k+1} - \Delta \mathbf{x}_k)}$$
   - **Dai–Yuan (DY)**:
     $$\beta_{k+1}^{\text{DY}} = \frac{\Delta \mathbf{x}_{k+1}^\top \Delta \mathbf{x}_{k+1}}{-\mathbf{s}_k^\top (\Delta \mathbf{x}_{k+1} - \Delta \mathbf{x}_k)}$$
5. **Update search direction**:
   $$\mathbf{s}_{k+1} = \Delta \mathbf{x}_{k+1} + \beta_{k+1} \mathbf{s}_k$$

For non-quadratic objectives, search directions gradually lose conjugacy, so implementations periodically reset $\beta_{k+1} \leftarrow 0$ (e.g., every $n$ iterations or whenever $\mathbf{s}_{k+1}$ is not a descent direction). **Polak–Ribière+** is widely favored in practice because clamping $\beta$ at $0$ provides automatic restarts when progress stalls.

## C# Implementation (Polak–Ribière+)

```csharp
using System;

public static class NonlinearConjugateGradient
{
    public static (double[] Point, double Value, int Iterations) Minimize(
        Func<double[], double> objective,
        Func<double[], double[]> gradient,
        double[] initialGuess,
        double gradTolerance = 1e-7,
        int maxIterations = 2000)
    {
        int n = initialGuess.Length;
        double[] x = (double[])initialGuess.Clone();
        double fx = objective(x);
        double[] g = gradient(x);
        double[] dx = Negate(g);
        double[] s = (double[])dx.Clone();

        int iter = 0;
        for (; iter < maxIterations; iter++)
        {
            if (Norm(g) <= gradTolerance)
                break;

            double alpha = BacktrackingLineSearch(objective, x, fx, g, s);
            if (alpha == 0.0)
                break;

            for (int i = 0; i < n; i++)
                x[i] += alpha * s[i];

            fx = objective(x);
            double[] gNext = gradient(x);
            double[] dxNext = Negate(gNext);

            double denom = Dot(dx, dx);
            double beta = 0.0;
            if (denom > 1e-30 && (iter + 1) % n != 0)
            {
                double num = 0.0;
                for (int i = 0; i < n; i++)
                    num += dxNext[i] * (dxNext[i] - dx[i]);
                beta = Math.Max(0.0, num / denom); // Polak-Ribiere+
            }

            for (int i = 0; i < n; i++)
                s[i] = dxNext[i] + beta * s[i];

            // Ensure descent direction; otherwise reset to steepest descent.
            if (Dot(gNext, s) >= 0.0)
                s = (double[])dxNext.Clone();

            g = gNext;
            dx = dxNext;
        }

        return (x, fx, iter);
    }

    private static double BacktrackingLineSearch(
        Func<double[], double> objective,
        double[] x,
        double fx,
        double[] g,
        double[] s,
        double c1 = 1e-4,
        double shrink = 0.5)
    {
        double alpha = 1.0;
        double slope = Dot(g, s);
        var candidate = new double[x.Length];

        for (int i = 0; i < 60; i++)
        {
            for (int j = 0; j < x.Length; j++)
                candidate[j] = x[j] + alpha * s[j];

            if (objective(candidate) <= fx + c1 * alpha * slope)
                return alpha;

            alpha *= shrink;
        }
        return 0.0;
    }

    private static double[] Negate(double[] v)
    {
        var r = new double[v.Length];
        for (int i = 0; i < v.Length; i++) r[i] = -v[i];
        return r;
    }

    private static double Dot(double[] a, double[] b)
    {
        double sum = 0.0;
        for (int i = 0; i < a.Length; i++) sum += a[i] * b[i];
        return sum;
    }

    private static double Norm(double[] v) => Math.Sqrt(Dot(v, v));
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
