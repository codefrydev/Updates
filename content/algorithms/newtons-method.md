---
title: "Newton's method"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Newton–Raphson root-finding algorithm: tangent-line iteration, quadratic convergence, failure modes, and C# implementation."
tags: ["Algorithms", "Optimization", "Numerical"]
keywords: ["Newton's method", "Newton-Raphson", "Root finding", "Quadratic convergence", "C#"]
cover:
    image: "algorithms/covers/newtons-method.png"
    alt: "Newton's method algorithm thumbnail"
---

**Newton's method** (also known as the **Newton–Raphson method**) is a root-finding algorithm that produces successively better approximations to the roots of a differentiable real-valued function $f(x) = 0$.

## Iteration Formula

{{< algo-sim algo="newtons-method" family="optimization" gif="../../algorithms/gifs/newtons-method.gif" alt="Step-by-step visualization of Newton's method" >}}

Starting from an initial guess $x_0$, each step computes the x-intercept of the tangent line to $f$ at $x_n$:

$$
x_{n+1} = x_n - \frac{f(x_n)}{f'(x_n)}
$$

For example, computing $\sqrt{S}$ solves $f(x) = x^2 - S = 0$ with $f'(x) = 2x$:

$$
x_{n+1} = \frac{1}{2}\left(x_n + \frac{S}{x_n}\right)
$$

## Convergence & Failure Modes

- **Quadratic convergence**: Near a simple root ($f'(r) \neq 0$), the number of accurate digits roughly doubles each iteration.
- **Stationary points**: If $f'(x_n) \approx 0$, the tangent is nearly horizontal and the step diverges.
- **Cycles or wrong root**: A poor initial guess $x_0$ can enter an infinite cycle or converge to a distant root.
- **Optimization extension**: Finding extrema solves $\nabla f(x) = 0$ via $x_{n+1} = x_n - H^{-1}(x_n)\nabla f(x_n)$ using the Hessian $H$ (or quasi-Newton approximations like **BFGS**).

## C# Implementation

```csharp
using System;

public static class NewtonRaphson
{
    public static double FindRoot(
        Func<double, double> f,
        Func<double, double> df,
        double initialGuess,
        double tolerance = 1e-12,
        int maxIterations = 100)
    {
        double x = initialGuess;

        for (int i = 0; i < maxIterations; i++)
        {
            double fx = f(x);
            if (Math.Abs(fx) <= tolerance)
                return x;

            double dfx = df(x);
            if (Math.Abs(dfx) < 1e-15)
                throw new InvalidOperationException("Derivative is too close to zero; Newton's method cannot continue.");

            double next = x - fx / dfx;
            if (Math.Abs(next - x) <= tolerance)
                return next;

            x = next;
        }

        throw new InvalidOperationException("Newton's method did not converge within the maximum iterations.");
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
