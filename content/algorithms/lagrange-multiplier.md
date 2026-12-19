---
title: "Lagrange multiplier"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Constrained optimization using Lagrange multipliers: stationary points of the Lagrangian, KKT intuition, and a C# Newton-KKT solver."
tags: ["Algorithms", "Optimization", "Mathematics"]
keywords: ["Lagrange multiplier", "Constrained optimization", "Lagrangian", "KKT", "C#"]
cover:
    image: "algorithms/covers/lagrange-multiplier.png"
    alt: "Lagrange multiplier algorithm thumbnail"
---

The method of **Lagrange multipliers** finds local maxima and minima of a differentiable function $f(\mathbf{x})$ subject to equality constraints $g_i(\mathbf{x}) = 0$.

## The Lagrangian

{{< algo-sim algo="lagrange-multiplier" family="optimization" gif="../../algorithms/gifs/lagrange-multiplier.gif" alt="Step-by-step visualization of Lagrange multiplier" >}}

Introduce one scalar multiplier $\lambda_i$ per constraint and define the **Lagrangian**:

$$
\mathcal{L}(\mathbf{x}, \boldsymbol{\lambda}) = f(\mathbf{x}) - \sum_{i=1}^{m} \lambda_i \, g_i(\mathbf{x})
$$

At any constrained optimum where the constraint gradients are linearly independent, $\nabla f(\mathbf{x})$ must lie in the span of $\nabla g_i(\mathbf{x})$, which is equivalent to finding stationary points of $\mathcal{L}$:

$$
\nabla_{\mathbf{x}} \mathcal{L} = \nabla f(\mathbf{x}) - \sum_{i=1}^{m} \lambda_i \nabla g_i(\mathbf{x}) = \mathbf{0}, \qquad g_i(\mathbf{x}) = 0
$$

- **Economic/sensitivity interpretation**: $\lambda_i$ measures the rate of change of the optimal objective value as constraint $i$ is relaxed.
- **Inequality constraints**: Generalizes to the **Karush–Kuhn–Tucker (KKT)** conditions with complementary slackness $\lambda_i g_i(\mathbf{x}) = 0$ and $\lambda_i \ge 0$.

## Example: Minimum-Norm Point on a Line

Minimize $f(x, y) = x^2 + y^2$ subject to $g(x, y) = ax + by - c = 0$. Solving $\nabla \mathcal{L} = 0$ gives $(x, y) = \frac{c}{a^2 + b^2}(a, b)$ with $\lambda = \frac{2c}{a^2 + b^2}$.

## C# Implementation (2D Equality-Constrained Solver)

The following C# solver uses Newton's method on the KKT stationarity system $\nabla \mathcal{L}(x, y, \lambda) = \mathbf{0}$ for any smooth $f(x, y)$ and $g(x, y) = 0$:

```csharp
using System;

public static class LagrangeSolver
{
    /// <summary>
    /// Solves min f(x, y) subject to g(x, y) = 0 via Newton's method on the 3x3 KKT system.
    /// </summary>
    public static (double X, double Y, double Lambda) Solve2D(
        Func<double, double, double> f,
        Func<double, double, double> g,
        double x0,
        double y0,
        double lambda0 = 0.0,
        double tol = 1e-10,
        int maxIter = 50)
    {
        const double h = 1e-6;
        double x = x0, y = y0, lam = lambda0;

        double L(double px, double py, double pl) => f(px, py) - pl * g(px, py);

        for (int iter = 0; iter < maxIter; iter++)
        {
            // Gradient of L w.r.t. (x, y, lam)
            double gx = (L(x + h, y, lam) - L(x - h, y, lam)) / (2 * h);
            double gy = (L(x, y + h, lam) - L(x, y - h, lam)) / (2 * h);
            double gl = -g(x, y);

            if (Math.Sqrt(gx * gx + gy * gy + gl * gl) < tol)
                break;

            // Finite-difference Hessian of L (3x3)
            double Lxx = (L(x + h, y, lam) - 2 * L(x, y, lam) + L(x - h, y, lam)) / (h * h);
            double Lyy = (L(x, y + h, lam) - 2 * L(x, y, lam) + L(x, y - h, lam)) / (h * h);
            double Lxy = (L(x + h, y + h, lam) - L(x + h, y - h, lam) - L(x - h, y + h, lam) + L(x - h, y - h, lam)) / (4 * h * h);

            double dgx = (g(x + h, y) - g(x - h, y)) / (2 * h);
            double dgy = (g(x, y + h) - g(x, y - h)) / (2 * h);

            double[,] J =
            {
                { Lxx,  Lxy, -dgx },
                { Lxy,  Lyy, -dgy },
                { -dgx, -dgy, 0.0 }
            };
            double[] rhs = { -gx, -gy, -gl };
            double[] delta = Solve3x3(J, rhs);

            x += delta[0];
            y += delta[1];
            lam += delta[2];
        }

        return (x, y, lam);
    }

    private static double[] Solve3x3(double[,] a, double[] b)
    {
        double[,] m = (double[,])a.Clone();
        double[] r = (double[])b.Clone();

        for (int col = 0; col < 3; col++)
        {
            int pivot = col;
            for (int row = col + 1; row < 3; row++)
                if (Math.Abs(m[row, col]) > Math.Abs(m[pivot, col])) pivot = row;

            for (int k = col; k < 3; k++) (m[col, k], m[pivot, k]) = (m[pivot, k], m[col, k]);
            (r[col], r[pivot]) = (r[pivot], r[col]);

            for (int row = col + 1; row < 3; row++)
            {
                double factor = m[row, col] / m[col, col];
                for (int k = col; k < 3; k++) m[row, k] -= factor * m[col, k];
                r[row] -= factor * r[col];
            }
        }

        var sol = new double[3];
        for (int i = 2; i >= 0; i--)
        {
            double sum = r[i];
            for (int j = i + 1; j < 3; j++) sum -= m[i, j] * sol[j];
            sol[i] = sum / m[i, i];
        }
        return sol;
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
