---
title: "Rosenbrock function"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A classic non-convex optimization benchmark featuring a narrow, curved parabolic valley that challenges gradient-based and derivative-free solvers."
tags: ["Algorithms", "Optimization"]
keywords: ["Rosenbrock function", "Algorithms", "Optimization"]
cover:
    image: "algorithms/covers/rosenbrock-function.png"
    alt: "Rosenbrock function algorithm thumbnail"
---

The **Rosenbrock function** (also called **Rosenbrock's valley** or the **banana function**), introduced by Howard H. Rosenbrock in 1960, is a standard non-convex test problem for continuous optimization algorithms.

In two dimensions, it is defined as:

$$f(x, y) = (a - x)^2 + b(y - x^2)^2$$

The function has a unique global minimum at $(x, y) = (a, a^2)$, where $f(a, a^2) = 0$. The standard parameter choice is $a = 1$ and $b = 100$, placing the global minimum at $(1, 1)$.

---

## Why It Is Hard to Optimize

{{< algo-sim algo="rosenbrock-function" family="optimization" gif="../../algorithms/gifs/rosenbrock-function.gif" alt="Step-by-step visualization of Rosenbrock function" >}}

The global minimum lies inside a long, narrow, parabolic valley along the curve $y = x^2$.
- **Finding the valley** is easy because the walls $(y - x^2)^2$ are steep ($b = 100$).
- **Traversing the valley** to $(1, 1)$ is difficult because the valley floor is nearly flat, causing first-order steepest descent to oscillate across the walls rather than follow the curved trough.

Its gradient and Hessian are:

$$\nabla f(x, y) = \begin{pmatrix} -2(a - x) - 4bx(y - x^2) \cr 2b(y - x^2) \end{pmatrix}$$

$$H(x, y) = \begin{pmatrix} 2 - 4b(y - 3x^2) & -4bx \cr -4bx & 2b \end{pmatrix}$$

At $(1, 1)$ with $a = 1, b = 100$, the Hessian eigenvalues differ by roughly a factor of $2500$ (condition number $\kappa \approx 2508$), explaining why second-order (Newton, BFGS) or momentum/adaptive methods vastly outperform vanilla gradient descent.

---

## Multidimensional Generalizations

For $N \ge 2$, the coupled $N$-dimensional Rosenbrock function is:

$$f(\mathbf{x}) = \sum_{i=1}^{N-1} \left[ 100(x_{i+1} - x_i^2)^2 + (1 - x_i)^2 \right], \quad \mathbf{x} \in \mathbb{R}^N$$

- For $N = 2$ and $N = 3$, there is a single minimum at $(1, \dots, 1)$.
- For $4 \le N \le 7$, there are **two** minima: the global minimum at $(1, 1, \dots, 1)$ and a local minimum near $(-1, 1, \dots, 1)$ with $f \approx 3.98$.

An uncoupled variant sums $N/2$ independent 2D Rosenbrock functions (for even $N$).

---

## C# Implementation: Evaluation & Damped Newton Solver

The following C# implementation evaluates the $N$-dimensional Rosenbrock function and its analytical gradient, and includes a 2D **damped Newton's method** with backtracking line search that converges rapidly along the curved valley.

```csharp
using System;

public static class Rosenbrock
{
    /// <summary>
    /// Evaluates the N-dimensional coupled Rosenbrock function.
    /// Global minimum is 0 at (1, 1, ..., 1).
    /// </summary>
    public static double Evaluate(ReadOnlySpan<double> x)
    {
        double sum = 0.0;
        for (int i = 0; i < x.Length - 1; i++)
        {
            double t1 = x[i + 1] - x[i] * x[i];
            double t2 = 1.0 - x[i];
            sum += 100.0 * t1 * t1 + t2 * t2;
        }
        return sum;
    }

    /// <summary>
    /// Computes the analytical gradient of the N-dimensional Rosenbrock function.
    /// </summary>
    public static double[] Gradient(ReadOnlySpan<double> x)
    {
        int n = x.Length;
        var g = new double[n];

        for (int i = 0; i < n - 1; i++)
        {
            double diff = x[i + 1] - x[i] * x[i];
            g[i] += -400.0 * x[i] * diff - 2.0 * (1.0 - x[i]);
            g[i + 1] += 200.0 * diff;
        }

        return g;
    }

    /// <summary>
    /// Minimizes the 2D Rosenbrock function (a = 1, b = 100) using damped Newton's method.
    /// </summary>
    public static (double X, double Y, int Iterations) Minimize2DNewton(
        double x0,
        double y0,
        double tolerance = 1e-10,
        int maxIterations = 200)
    {
        double x = x0, y = y0;
        const double b = 100.0;

        for (int iter = 0; iter < maxIterations; iter++)
        {
            double gx = -2.0 * (1.0 - x) - 4.0 * b * x * (y - x * x);
            double gy = 2.0 * b * (y - x * x);

            if (Math.Hypot(gx, gy) < tolerance)
                return (x, y, iter);

            // Analytical 2x2 Hessian
            double h11 = 2.0 - 4.0 * b * (y - 3.0 * x * x);
            double h12 = -4.0 * b * x;
            double h22 = 2.0 * b;

            double det = h11 * h22 - h12 * h12;
            double dx, dy;

            if (det > 1e-12 && h11 > 0)
            {
                dx = -(h22 * gx - h12 * gy) / det;
                dy = -(-h12 * gx + h11 * gy) / det;
            }
            else
            {
                // Fallback to steepest descent if Hessian is not positive definite
                dx = -gx;
                dy = -gy;
            }

            // Armijo backtracking line search
            double fCurrent = Evaluate(new[] { x, y });
            double slope = gx * dx + gy * dy;
            double alpha = 1.0;

            while (alpha > 1e-12)
            {
                double fNext = Evaluate(new[] { x + alpha * dx, y + alpha * dy });
                if (fNext <= fCurrent + 1e-4 * alpha * slope)
                    break;
                alpha *= 0.5;
            }

            x += alpha * dx;
            y += alpha * dy;
        }

        return (x, y, maxIterations);
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
