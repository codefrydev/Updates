---
title: "Gradient descent"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "First-order iterative optimization using negative gradients: update rule, step-size selection, SGD/Adam variants, and a C# implementation."
tags: ["Algorithms", "Optimization", "Machine Learning"]
keywords: ["Gradient descent", "SGD", "Optimization", "Learning rate", "C#"]
cover:
    image: "algorithms/covers/gradient-descent.png"
    alt: "Gradient descent algorithm thumbnail"
---

**Gradient descent** is a first-order iterative optimization algorithm for finding a local minimum of a differentiable multivariable function $f(\mathbf{x})$. At each step, it moves opposite to the gradient $\nabla f(\mathbf{x})$—the direction of steepest descent.

## Update Rule

{{< algo-sim algo="gradient-descent" family="optimization" gif="../../algorithms/gifs/gradient-descent.gif" alt="Step-by-step visualization of Gradient descent" >}}

Given an initial guess $\mathbf{x}_0$ and a positive step size (**learning rate**) $\eta_n > 0$:

$$
\mathbf{x}_{n+1} = \mathbf{x}_n - \eta_n \nabla f(\mathbf{x}_n)
$$

When $f$ is convex and $\nabla f$ is $L$-Lipschitz continuous, choosing $\eta \le \frac{1}{L}$ guarantees monotonic decrease $f(\mathbf{x}_0) \ge f(\mathbf{x}_1) \ge \cdots$ and convergence to a global minimum.

Adaptive step-size methods such as the **Barzilai–Borwein** rule estimate curvature from the previous step:

$$
\eta_n = \frac{\left\lvert (\mathbf{x}_n - \mathbf{x}_{n-1})^\top \big(\nabla f(\mathbf{x}_n) - \nabla f(\mathbf{x}_{n-1})\big) \right\rvert}{\left\lVert \nabla f(\mathbf{x}_n) - \nabla f(\mathbf{x}_{n-1}) \right\rVert_2^2}
$$

## Variants & Trade-offs

| Variant | Gradient Computed On | Pros / Cons |
| --- | --- | --- |
| **Batch Gradient Descent** | Entire dataset per step | Stable updates; slow on large datasets |
| **Stochastic (SGD)** | Single random sample per step | Fast, escapes shallow local minima; noisy |
| **Mini-batch** | Small batch ($32$–$256$ samples) | Best hardware vectorization & stability balance |
| **Momentum / Adam** | Exponentially decayed gradients | Accelerates across ravines and saddle plateaus |

- **Learning rate too small**: Slow convergence.
- **Learning rate too large**: Overshoots the minimum and oscillates or diverges.

## C# Implementation

Below is a general multivariable gradient-descent optimizer paired with a concrete linear-regression fit ($y = wx + b$ minimizing Mean Squared Error):

```csharp
using System;

public static class GradientDescentOptimizer
{
    /// <summary>Minimizes a differentiable function using fixed-step gradient descent.</summary>
    public static double[] Minimize(
        Func<double[], double[]> gradient,
        double[] initialPoint,
        double learningRate = 0.01,
        double tolerance = 1e-8,
        int maxIterations = 10_000)
    {
        double[] x = (double[])initialPoint.Clone();
        int dims = x.Length;

        for (int iter = 0; iter < maxIterations; iter++)
        {
            double[] grad = gradient(x);
            double normSq = 0.0;

            for (int i = 0; i < dims; i++)
            {
                x[i] -= learningRate * grad[i];
                normSq += grad[i] * grad[i];
            }

            if (Math.Sqrt(normSq) < tolerance)
                break;
        }

        return x;
    }

    /// <summary>Fits y = w * x + b to (xs, ys) by minimizing Mean Squared Error.</summary>
    public static (double Weight, double Bias) FitLinearRegression(
        double[] xs,
        double[] ys,
        double learningRate = 0.01,
        int epochs = 2_000)
    {
        int n = xs.Length;
        double[] result = Minimize(
            theta =>
            {
                double w = theta[0], b = theta[1];
                double dw = 0.0, db = 0.0;

                for (int i = 0; i < n; i++)
                {
                    double err = (w * xs[i] + b) - ys[i];
                    dw += (2.0 / n) * err * xs[i];
                    db += (2.0 / n) * err;
                }

                return new[] { dw, db };
            },
            initialPoint: new[] { 0.0, 0.0 },
            learningRate: learningRate,
            maxIterations: epochs);

        return (result[0], result[1]);
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
