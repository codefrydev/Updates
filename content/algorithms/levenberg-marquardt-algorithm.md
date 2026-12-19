---
title: "Levenberg–Marquardt algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The damped least-squares iterative method for solving non-linear least-squares curve-fitting problems by interpolating between Gauss–Newton and gradient descent."
tags: ["Algorithms", "Optimization"]
keywords: ["Levenberg–Marquardt", "Damped least squares", "Curve fitting", "Gauss–Newton", "Optimization"]
cover:
    image: "algorithms/covers/levenberg-marquardt-algorithm.png"
    alt: "Levenberg–Marquardt algorithm algorithm thumbnail"
---

The **Levenberg–Marquardt algorithm** (**LMA**), also known as **damped least-squares (DLS)**, is an iterative optimization method for solving non-linear least-squares problems. It smoothly interpolates between the **Gauss–Newton algorithm** (fast quadratic convergence near a minimum) and **gradient descent** (robust progress far from a minimum).

## Problem Formulation

{{< algo-sim algo="levenberg-marquardt-algorithm" family="optimization" gif="../../algorithms/gifs/levenberg-marquardt-algorithm.gif" alt="Step-by-step visualization of Levenberg–Marquardt algorithm" >}}

Given $m$ data points $(x_i, y_i)$ and a model $f(x, \boldsymbol{\beta})$ parameterized by $\boldsymbol{\beta} \in \mathbb{R}^n$, we seek $\boldsymbol{\beta}$ minimizing the sum of squared residuals:

$$S(\boldsymbol{\beta}) = \sum_{i=1}^{m} \bigl[y_i - f(x_i, \boldsymbol{\beta})\bigr]^2 = \lVert \mathbf{r}(\boldsymbol{\beta}) \rVert_2^2$$

where $r_i(\boldsymbol{\beta}) = y_i - f(x_i, \boldsymbol{\beta})$.

## The Damped Normal Equations

At each iteration, we linearize $f(x_i, \boldsymbol{\beta} + \boldsymbol{\delta}) \approx f(x_i, \boldsymbol{\beta}) + \mathbf{J}_i \boldsymbol{\delta}$, where $\mathbf{J} \in \mathbb{R}^{m \times n}$ is the Jacobian matrix with entries $J_{ij} = \frac{\partial f(x_i, \boldsymbol{\beta})}{\partial \beta_j}$.

Setting the gradient of the linearized objective to zero gives the **Gauss–Newton** normal equations:

$$(\mathbf{J}^\top \mathbf{J}) \boldsymbol{\delta} = \mathbf{J}^\top \mathbf{r}$$

Levenberg (1944) and Marquardt (1963) stabilized this system with a non-negative damping parameter $\lambda \ge 0$:

$$\bigl(\mathbf{J}^\top \mathbf{J} + \lambda \mathbf{I}\bigr)\boldsymbol{\delta} = \mathbf{J}^\top \mathbf{r} \qquad \text{or} \qquad \bigl(\mathbf{J}^\top \mathbf{J} + \lambda \operatorname{diag}(\mathbf{J}^\top \mathbf{J})\bigr)\boldsymbol{\delta} = \mathbf{J}^\top \mathbf{r}$$

### Role of the Damping Parameter $\lambda$

- **Small $\lambda$ ($\lambda \to 0$):** Behaves like Gauss–Newton, taking large, accurate steps when the quadratic model fits well.
- **Large $\lambda$ ($\lambda \to \infty$):** $\boldsymbol{\delta} \approx \lambda^{-1} \mathbf{J}^\top \mathbf{r}$, taking a small step along the negative gradient $-\nabla S(\boldsymbol{\beta})$.

At each iteration:
1. Solve for $\boldsymbol{\delta}$ and evaluate $S(\boldsymbol{\beta} + \boldsymbol{\delta})$.
2. If $S(\boldsymbol{\beta} + \boldsymbol{\delta}) < S(\boldsymbol{\beta})$, accept the step ($\boldsymbol{\beta} \leftarrow \boldsymbol{\beta} + \boldsymbol{\delta}$) and **decrease** $\lambda$ (e.g., $\lambda \leftarrow \lambda / 3$).
3. Otherwise, reject the step and **increase** $\lambda$ (e.g., $\lambda \leftarrow \lambda \cdot 2$), then recompute $\boldsymbol{\delta}$.

## Trade-offs

- **Local convergence:** Like all local gradient-based methods, LMA converges to a **local** minimum; multi-modal problems require good initial guesses or multiple restarts.
- **Cost per iteration:** Forming $\mathbf{J}^\top \mathbf{J}$ and solving an $n \times n$ linear system takes $O(mn^2 + n^3)$ time, making LMA ideal when the number of parameters $n$ is moderate (up to a few hundred).

## C# Implementation

Below is a complete C# implementation of Levenberg–Marquardt fitting the exponential model $f(x, \boldsymbol{\beta}) = \beta_0 e^{-\beta_1 x} + \beta_2$ using central-difference Jacobians and Gaussian elimination with partial pivoting.

```csharp
using System;

public static class LevenbergMarquardt
{
    public static double[] Fit(
        double[] xs,
        double[] ys,
        double[] initialParams,
        Func<double, double[], double> model,
        int maxIterations = 200,
        double tolerance = 1e-10)
    {
        int m = xs.Length;
        int n = initialParams.Length;
        var beta = (double[])initialParams.Clone();
        double lambda = 1e-3;
        double currentCost = ComputeCost(xs, ys, beta, model);

        for (int iter = 0; iter < maxIterations; iter++)
        {
            var r = new double[m];
            for (int i = 0; i < m; i++)
                r[i] = ys[i] - model(xs[i], beta);

            double[,] J = ComputeJacobian(xs, beta, model);
            var jtj = new double[n, n];
            var jtr = new double[n];

            for (int a = 0; a < n; a++)
            {
                for (int i = 0; i < m; i++)
                    jtr[a] += J[i, a] * r[i];

                for (int b = a; b < n; b++)
                {
                    double sum = 0;
                    for (int i = 0; i < m; i++)
                        sum += J[i, a] * J[i, b];
                    jtj[a, b] = sum;
                    jtj[b, a] = sum;
                }
            }

            // Apply Marquardt diagonal damping: (J^T J + lambda * diag(J^T J)) delta = J^T r
            var A = (double[,])jtj.Clone();
            for (int a = 0; a < n; a++)
                A[a, a] += lambda * Math.Max(jtj[a, a], 1e-6);

            double[] delta = SolveLinearSystem(A, jtr);

            double stepNorm = 0;
            var candidate = new double[n];
            for (int a = 0; a < n; a++)
            {
                candidate[a] = beta[a] + delta[a];
                stepNorm += delta[a] * delta[a];
            }

            double newCost = ComputeCost(xs, ys, candidate, model);
            if (newCost < currentCost)
            {
                bool converged = Math.Abs(currentCost - newCost) < tolerance && Math.Sqrt(stepNorm) < tolerance;
                beta = candidate;
                currentCost = newCost;
                lambda = Math.Max(lambda / 3.0, 1e-12);
                if (converged) break;
            }
            else
            {
                lambda = Math.Min(lambda * 2.0, 1e12);
            }
        }

        return beta;
    }

    private static double ComputeCost(double[] xs, double[] ys, double[] beta, Func<double, double[], double> model)
    {
        double sum = 0;
        for (int i = 0; i < xs.Length; i++)
        {
            double diff = ys[i] - model(xs[i], beta);
            sum += diff * diff;
        }
        return sum;
    }

    private static double[,] ComputeJacobian(double[] xs, double[] beta, Func<double, double[], double> model)
    {
        int m = xs.Length;
        int n = beta.Length;
        var J = new double[m, n];
        const double h = 1e-6;

        for (int j = 0; j < n; j++)
        {
            double orig = beta[j];
            beta[j] = orig + h;
            var fPlus = new double[m];
            for (int i = 0; i < m; i++) fPlus[i] = model(xs[i], beta);

            beta[j] = orig - h;
            for (int i = 0; i < m; i++)
                J[i, j] = (fPlus[i] - model(xs[i], beta)) / (2.0 * h);

            beta[j] = orig;
        }
        return J;
    }

    private static double[] SolveLinearSystem(double[,] A, double[] b)
    {
        int n = b.Length;
        var rhs = (double[])b.Clone();

        for (int col = 0; col < n; col++)
        {
            int pivot = col;
            for (int row = col + 1; row < n; row++)
                if (Math.Abs(A[row, col]) > Math.Abs(A[pivot, col])) pivot = row;

            for (int k = col; k < n; k++) (A[col, k], A[pivot, k]) = (A[pivot, k], A[col, k]);
            (rhs[col], rhs[pivot]) = (rhs[pivot], rhs[col]);

            double diag = A[col, col];
            if (Math.Abs(diag) < 1e-18) continue;

            for (int row = col + 1; row < n; row++)
            {
                double factor = A[row, col] / diag;
                for (int k = col; k < n; k++) A[row, k] -= factor * A[col, k];
                rhs[row] -= factor * rhs[col];
            }
        }

        var x = new double[n];
        for (int i = n - 1; i >= 0; i--)
        {
            double sum = rhs[i];
            for (int k = i + 1; k < n; k++) sum -= A[i, k] * x[k];
            x[i] = Math.Abs(A[i, i]) > 1e-18 ? sum / A[i, i] : 0;
        }
        return x;
    }
}

public static class Program
{
    public static void Main()
    {
        // True parameters: a = 5.0, b = 0.8, c = 1.5
        double[] xs = { 0.0, 0.5, 1.0, 1.5, 2.0, 3.0, 4.0, 5.0 };
        double[] ys = { 6.50, 4.85, 3.75, 3.01, 2.51, 1.95, 1.70, 1.59 };

        double[] fitted = LevenbergMarquardt.Fit(
            xs, ys,
            initialParams: new[] { 1.0, 0.2, 0.5 },
            model: (x, p) => p[0] * Math.Exp(-p[1] * x) + p[2]);

        Console.WriteLine($"Fitted parameters: a={fitted[0]:F4}, b={fitted[1]:F4}, c={fitted[2]:F4}");
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
