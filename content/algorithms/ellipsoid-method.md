---
title: "Ellipsoid method"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "An iterative cutting-plane algorithm for convex optimization and linear programming that shrinks an enclosing ellipsoid at each step."
tags: ["Algorithms", "Optimization"]
keywords: ["Ellipsoid method", "Algorithms", "Optimization", "Convex optimization", "Linear programming"]
cover:
    image: "algorithms/covers/ellipsoid-method.png"
    alt: "Ellipsoid method algorithm thumbnail"
---

The **ellipsoid method** is an iterative cutting-plane algorithm for minimizing a convex function over a convex set $Q \subseteq \mathbb{R}^n$, or for deciding whether $Q$ is non-empty. At each iteration, it queries a separation or subgradient oracle at the center of the current ellipsoid, discards the half-ellipsoid guaranteed not to contain an optimal (or feasible) point, and constructs the minimum-volume ellipsoid enclosing the remaining half.

Introduced by Naum Shor, Arkadi Nemirovski, and David Yudin for convex optimization, it was famously adapted by Leonid Khachiyan in 1979 to prove that linear programming with rational data is solvable in polynomial time.

## Problem Formulation

{{< algo-sim algo="ellipsoid-method" family="optimization" gif="../../algorithms/gifs/ellipsoid-method.gif" alt="Step-by-step visualization of Ellipsoid method" >}}

Consider minimizing a convex function $f_0 : \mathbb{R}^n \to \mathbb{R}$ subject to convex constraints $x \in Q$, where $Q$ is bounded and has a non-empty interior (or at least a known lower bound on its volume). We start with an initial ellipsoid $\mathcal{E}^{(0)} \subset \mathbb{R}^n$ centered at $x^{(0)}$ that is guaranteed to contain a minimizer $x^*$:

$$
\mathcal{E}^{(k)} = \left\{ x \in \mathbb{R}^n : (x - x^{(k)})^T (P^{(k)})^{-1} (x - x^{(k)}) \le 1 \right\}
$$

where $P^{(k)} \succ 0$ is a symmetric positive-definite $n \times n$ shape matrix.

## How the Algorithm Works

At iteration $k$, the algorithm queries an oracle at the current center $x^{(k)}$:

1. **Feasibility check**: If $x^{(k)} \notin Q$, the separation oracle returns a vector $g^{(k)} \in \mathbb{R}^n$ defining a separating hyperplane such that $g^{(k)T}(z - x^{(k)}) \le 0$ for all $z \in Q$.
2. **Optimality cut**: If $x^{(k)} \in Q$, a first-order oracle returns a subgradient $g^{(k)} \in \partial f_0(x^{(k)})$ satisfying $g^{(k)T}(x^* - x^{(k)}) \le 0$.

In either case, the target point $x^*$ lies in the half-ellipsoid:

$$
\mathcal{E}^{(k)} \cap \left\{ z \in \mathbb{R}^n : g^{(k)T}(z - x^{(k)}) \le 0 \right\}
$$

Let $\alpha = \sqrt{g^{(k)T} P^{(k)} g^{(k)}}$. If $\alpha \le \varepsilon$ during a feasible step, then $f_0(x^{(k)}) - f_0(x^*) \le \varepsilon$ and the algorithm terminates. Otherwise, define the normalized direction $\tilde{g} = g^{(k)} / \alpha$ and update the ellipsoid to the unique minimum-volume ellipsoid $\mathcal{E}^{(k+1)}$ containing the remaining half:

$$
\begin{aligned}
x^{(k+1)} &= x^{(k)} - \frac{1}{n+1} P^{(k)} \tilde{g} \cr
P^{(k+1)} &= \frac{n^2}{n^2 - 1} \left( P^{(k)} - \frac{2}{n+1} P^{(k)} \tilde{g} \tilde{g}^T P^{(k)} \right)
\end{aligned}
$$

## Complexity and Properties

| Property | Bound / Behavior |
| :--- | :--- |
| Volume shrinkage per step | $\frac{\operatorname{Vol}(\mathcal{E}^{(k+1)})}{\operatorname{Vol}(\mathcal{E}^{(k)})} < e^{-\frac{1}{2(n+1)}}$ |
| Iterations to $\varepsilon$-accuracy | $O\!\left(n^2 \ln\frac{R}{\varepsilon}\right)$ |
| Arithmetic work per iteration | $O(n^2)$ (plus one oracle query) |
| Constraint dependence | Independent of the number of constraints |

### Key Trade-offs

- **Theoretical power**: Because the iteration bound depends on the dimension $n$ and the bit-length of the data rather than the number of constraints, the ellipsoid method proves polynomial-time equivalence between separation and optimization for convex bodies.
- **Practical limitations**: The $O(n^2)$ iteration count and sensitivity to floating-point conditioning make it slow for high-dimensional problems ($n \gg 30$). In practice, interior-point methods and the simplex algorithm are far faster for linear and convex programs.
- **Variants**: *Deep-cut* updates shrink the ellipsoid faster when the hyperplane cuts beyond the center $x^{(k)}$, while *shallow-cut* updates handle weak separation oracles.

## C# Implementation

The following implementation solves constrained convex optimization (and linear feasibility) in $\mathbb{R}^n$ using central cuts, tracking the best feasible point found across iterations.

```csharp
using System;

public static class EllipsoidMethod
{
    public sealed record Result(bool FoundFeasible, double[] BestPoint, double BestObjective, int Iterations);

    /// <summary>
    /// Minimizes f(x) over a convex set using the central-cut ellipsoid method.
    /// The oracle returns (isFeasible, subgradientOrSeparatingNormal, objectiveValue).
    /// </summary>
    public static Result Minimize(
        double[] initialCenter,
        double initialRadius,
        Func<double[], (bool IsFeasible, double[] Cut, double Objective)> oracle,
        double tolerance = 1e-7,
        int maxIterations = 5000)
    {
        int n = initialCenter.Length;
        if (n < 2)
        {
            throw new ArgumentException("Dimension must be at least 2 for standard n^2/(n^2-1) update.", nameof(initialCenter));
        }

        double[] x = (double[])initialCenter.Clone();
        double[,] P = new double[n, n];
        double r2 = initialRadius * initialRadius;
        for (int i = 0; i < n; i++)
        {
            P[i, i] = r2;
        }

        bool foundFeasible = false;
        double bestObj = double.PositiveInfinity;
        double[] bestX = new double[n];

        double stepScale = 1.0 / (n + 1);
        double matrixScale = (double)(n * n) / (n * n - 1);
        double rankOneScale = 2.0 / (n + 1);

        for (int iter = 0; iter < maxIterations; iter++)
        {
            var (isFeasible, g, obj) = oracle(x);

            if (isFeasible && obj < bestObj)
            {
                foundFeasible = true;
                bestObj = obj;
                Array.Copy(x, bestX, n);
            }

            // Compute Pg = P * g
            double[] pg = new double[n];
            for (int i = 0; i < n; i++)
            {
                double sum = 0.0;
                for (int j = 0; j < n; j++)
                {
                    sum += P[i, j] * g[j];
                }
                pg[i] = sum;
            }

            // alpha^2 = g^T P g
            double gPg = 0.0;
            for (int i = 0; i < n; i++)
            {
                gPg += g[i] * pg[i];
            }

            if (gPg <= 0.0)
            {
                break;
            }

            double alpha = Math.Sqrt(gPg);
            if (isFeasible && alpha <= tolerance)
            {
                return new Result(true, bestX, bestObj, iter + 1);
            }

            // Normalize Pg by alpha: u = P * g / alpha
            double[] u = new double[n];
            for (int i = 0; i < n; i++)
            {
                u[i] = pg[i] / alpha;
            }

            // Center update: x = x - (1 / (n + 1)) * u
            for (int i = 0; i < n; i++)
            {
                x[i] -= stepScale * u[i];
            }

            // Shape matrix update: P = (n^2 / (n^2 - 1)) * (P - (2 / (n + 1)) * u * u^T)
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    P[i, j] = matrixScale * (P[i, j] - rankOneScale * u[i] * u[j]);
                }
            }
        }

        return new Result(foundFeasible, bestX, bestObj, maxIterations);
    }

    public static void Main()
    {
        // Minimize (x0 - 2)^2 + (x1 - 3)^2 subject to x0 + x1 <= 4, x0 >= 0, x1 >= 0
        var result = Minimize(
            initialCenter: new[] { 1.0, 1.0 },
            initialRadius: 10.0,
            oracle: x =>
            {
                if (x[0] + x[1] > 4.0) return (false, new[] { 1.0, 1.0 }, 0.0);
                if (x[0] < 0.0) return (false, new[] { -1.0, 0.0 }, 0.0);
                if (x[1] < 0.0) return (false, new[] { 0.0, -1.0 }, 0.0);

                double obj = Math.Pow(x[0] - 2.0, 2) + Math.Pow(x[1] - 3.0, 2);
                double[] grad = { 2.0 * (x[0] - 2.0), 2.0 * (x[1] - 3.0) };
                return (true, grad, obj);
            });

        Console.WriteLine($"Feasible: {result.FoundFeasible}, Point: ({result.BestPoint[0]:F4}, {result.BestPoint[1]:F4}), Obj: {result.BestObjective:F6}");
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
