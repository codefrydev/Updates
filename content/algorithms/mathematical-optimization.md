---
title: "Mathematical optimization"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Formulating objective functions, constraints, convexity, and selecting solvers with a C# Golden-Section 1D optimizer."
tags: ["Algorithms", "Optimization", "Mathematics"]
keywords: ["Mathematical optimization", "Convex optimization", "Golden-section search", "C#"]
cover:
    image: "algorithms/covers/mathematical-optimization.png"
    alt: "Mathematical optimization algorithm thumbnail"
---

**Mathematical optimization** selects the best element $\mathbf{x}^*$ from a feasible set $\mathcal{X}$ with respect to an objective function $f(\mathbf{x})$:

$$
\min_{\mathbf{x} \in \mathbb{R}^n} f(\mathbf{x}) \quad \text{subject to} \quad g_i(\mathbf{x}) \le 0,\; h_j(\mathbf{x}) = 0
$$

## Problem Classification

{{< algo-sim algo="mathematical-optimization" family="optimization" gif="../../algorithms/gifs/mathematical-optimization.gif" alt="Step-by-step visualization of Mathematical optimization" >}}

| Class | Objective & Constraints | Typical Solvers |
| --- | --- | --- |
| **Linear Programming (LP)** | Linear $f$, linear constraints | Simplex algorithm, Interior-point method |
| **Convex Optimization** | Convex $f$, convex feasible set | Gradient descent, BFGS, Interior-point |
| **Integer / Combinatorial** | Discrete variables | Branch and bound, Cutting-plane, Metaheuristics |
| **Non-convex / Derivative-free** | Black-box or multimodal $f$ | Nelder–Mead, Simulated annealing, Genetic algorithms |

For **convex** problems, any local minimum is guaranteed to be a global minimum.

## C# Implementation (Golden-Section 1D Minimization)

When derivatives are unavailable on a unimodal interval $[a, b]$, Golden-Section Search narrows the bracket using the golden ratio $\varphi = \frac{1 + \sqrt{5}}{2}$:

```csharp
using System;

public static class GoldenSectionOptimizer
{
    public static double Minimize(
        Func<double, double> f,
        double a,
        double b,
        double tolerance = 1e-9)
    {
        double invPhi = (Math.Sqrt(5.0) - 1.0) / 2.0; // ~0.6180339887
        double c = b - invPhi * (b - a);
        double d = a + invPhi * (b - a);
        double fc = f(c);
        double fd = f(d);

        while (Math.Abs(b - a) > tolerance)
        {
            if (fc < fd)
            {
                b = d;
                d = c;
                fd = fc;
                c = b - invPhi * (b - a);
                fc = f(c);
            }
            else
            {
                a = c;
                c = d;
                fc = fd;
                d = a + invPhi * (b - a);
                fd = f(d);
            }
        }

        return 0.5 * (a + b);
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
