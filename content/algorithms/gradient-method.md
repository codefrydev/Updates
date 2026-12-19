---
title: "Gradient method"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "An iterative Krylov-subspace algorithm—the conjugate gradient method—for solving large, sparse symmetric positive-definite linear systems and quadratic optimization problems."
tags: ["Algorithms", "Optimization"]
keywords: ["Gradient method", "Algorithms", "Optimization"]
cover:
    image: "algorithms/covers/gradient-method.png"
    alt: "Gradient method algorithm thumbnail"
---

The **conjugate gradient (CG) method** (introduced by Magnus Hestenes and Eduard Stiefel in 1952) is an iterative algorithm for solving large systems of linear equations:

$$\mathbf{A}\mathbf{x} = \mathbf{b}$$

where $\mathbf{A} \in \mathbb{R}^{n \times n}$ is **symmetric** ($\mathbf{A}^\top = \mathbf{A}$) and **positive-definite** ($\mathbf{x}^\top \mathbf{A} \mathbf{x} > 0$ for all $\mathbf{x} \neq \mathbf{0}$). Solving $\mathbf{A}\mathbf{x} = \mathbf{b}$ is equivalent to finding the unique global minimizer of the convex quadratic function:

$$f(\mathbf{x}) = \frac{1}{2}\mathbf{x}^\top \mathbf{A}\mathbf{x} - \mathbf{x}^\top \mathbf{b}, \qquad \nabla f(\mathbf{x}) = \mathbf{A}\mathbf{x} - \mathbf{b}$$

## Why Conjugate Directions?

{{< algo-sim algo="gradient-method" family="optimization" gif="../../algorithms/gifs/gradient-method.gif" alt="Step-by-step visualization of Gradient method" >}}

Standard steepest (gradient) descent moves along the residual $\mathbf{r}_k = \mathbf{b} - \mathbf{A}\mathbf{x}_k = -\nabla f(\mathbf{x}_k)$, which can zig-zag slowly across ill-conditioned valleys. Instead, CG generates a sequence of search directions $\{\mathbf{p}_0, \mathbf{p}_1, \dots\}$ that are mutually **$\mathbf{A}$-conjugate** (orthogonal under the $\mathbf{A}$-inner product):

$$\mathbf{p}_i^\top \mathbf{A} \mathbf{p}_j = 0 \quad \text{for all } i \neq j$$

Remarkably, enforcing $\mathbf{A}$-conjugacy via Krylov subspaces produces **orthogonal residuals** ($\mathbf{r}_i^\top \mathbf{r}_j = 0$ for $i \neq j$) and requires storing only the *current* vectors $\mathbf{x}_k$, $\mathbf{r}_k$, and $\mathbf{p}_k$—a three-term recurrence with $O(n)$ memory.

## The Algorithm

Given $\mathbf{A}$, $\mathbf{b}$, initial guess $\mathbf{x}_0$, and tolerance $\varepsilon$:

1. Initialize $\mathbf{r}_0 = \mathbf{b} - \mathbf{A}\mathbf{x}_0$, $\mathbf{p}_0 = \mathbf{r}_0$.
2. For $k = 0, 1, 2, \dots$:
   - Compute step size (exact line search along $\mathbf{p}_k$):
     $$\alpha_k = \frac{\mathbf{r}_k^\top \mathbf{r}_k}{\mathbf{p}_k^\top \mathbf{A}\mathbf{p}_k}$$
   - Update solution and residual:
     $$\mathbf{x}_{k+1} = \mathbf{x}_k + \alpha_k \mathbf{p}_k, \qquad \mathbf{r}_{k+1} = \mathbf{r}_k - \alpha_k \mathbf{A}\mathbf{p}_k$$
   - If $\lVert \mathbf{r}_{k+1} \rVert_2 < \varepsilon$, stop and return $\mathbf{x}_{k+1}$.
   - Compute conjugacy coefficient (Fletcher–Reeves formula) and next direction:
     $$\beta_k = \frac{\mathbf{r}_{k+1}^\top \mathbf{r}_{k+1}}{\mathbf{r}_k^\top \mathbf{r}_k}, \qquad \mathbf{p}_{k+1} = \mathbf{r}_{k+1} + \beta_k \mathbf{p}_k$$

## Complexity and Convergence

- **Exact arithmetic:** Terminates in at most $n$ iterations (since $\mathbb{R}^n$ has at most $n$ mutually $\mathbf{A}$-conjugate non-zero vectors).
- **Iterative convergence rate:** With condition number $\kappa = \lambda_{\max}(\mathbf{A}) / \lambda_{\min}(\mathbf{A})$, the error in the $\mathbf{A}$-norm satisfies:
  $$\lVert \mathbf{x}_k - \mathbf{x}^* \rVert_{\mathbf{A}} \le 2 \left( \frac{\sqrt{\kappa} - 1}{\sqrt{\kappa} + 1} \right)^k \lVert \mathbf{x}_0 - \mathbf{x}^* \rVert_{\mathbf{A}}$$
  Thus, reaching relative accuracy $\varepsilon$ takes $O(\sqrt{\kappa} \ln(1/\varepsilon))$ iterations, compared to $O(\kappa \ln(1/\varepsilon))$ for steepest descent.
- **Per-iteration cost:** Dominated by a single matrix–vector product $\mathbf{A}\mathbf{p}_k$, which is $O(\text{nnz}(\mathbf{A}))$ for sparse matrices.

## Trade-offs and Extensions

- **Preconditioning:** When $\kappa$ is large, **Preconditioned Conjugate Gradient (PCG)** solves $\mathbf{M}^{-1}\mathbf{A}\mathbf{x} = \mathbf{M}^{-1}\mathbf{b}$ using a cheap symmetric positive-definite preconditioner $\mathbf{M} \approx \mathbf{A}$ (e.g., Jacobi or incomplete Cholesky) to cluster eigenvalues.
- **Non-symmetric or indefinite systems:** Standard CG requires SPD matrices; **BiCGSTAB** or **GMRES** are used for general non-symmetric systems.
- **Nonlinear optimization:** Replacing $\mathbf{r}_k$ with $-\nabla f(\mathbf{x}_k)$ and using line search yields **nonlinear conjugate gradient** (Fletcher–Reeves, Polak–Ribière) for large-scale unconstrained optimization.

## C# Implementation

```csharp
using System;

public static class ConjugateGradientSolver
{
    public static double[] Solve(double[,] a, double[] b, double[]? initialGuess = null, double tolerance = 1e-10, int maxIterations = 1000)
    {
        int n = b.Length;
        double[] x = initialGuess is null ? new double[n] : (double[])initialGuess.Clone();
        double[] r = Subtract(b, Multiply(a, x));
        double[] p = (double[])r.Clone();

        double rsOld = Dot(r, r);
        if (Math.Sqrt(rsOld) < tolerance)
            return x;

        for (int k = 0; k < maxIterations; k++)
        {
            double[] ap = Multiply(a, p);
            double alpha = rsOld / Dot(p, ap);

            for (int i = 0; i < n; i++)
            {
                x[i] += alpha * p[i];
                r[i] -= alpha * ap[i];
            }

            double rsNew = Dot(r, r);
            if (Math.Sqrt(rsNew) < tolerance)
                break;

            double beta = rsNew / rsOld;
            for (int i = 0; i < n; i++)
                p[i] = r[i] + beta * p[i];

            rsOld = rsNew;
        }

        return x;
    }

    private static double[] Multiply(double[,] a, double[] v)
    {
        int n = v.Length;
        var result = new double[n];
        for (int i = 0; i < n; i++)
        {
            double sum = 0;
            for (int j = 0; j < n; j++)
                sum += a[i, j] * v[j];
            result[i] = sum;
        }
        return result;
    }

    private static double[] Subtract(double[] u, double[] v)
    {
        var result = new double[u.Length];
        for (int i = 0; i < u.Length; i++)
            result[i] = u[i] - v[i];
        return result;
    }

    private static double Dot(double[] u, double[] v)
    {
        double sum = 0;
        for (int i = 0; i < u.Length; i++)
            sum += u[i] * v[i];
        return sum;
    }

    public static void Main()
    {
        // Symmetric positive-definite matrix A
        double[,] a =
        {
            { 4, 1, 0 },
            { 1, 3, 1 },
            { 0, 1, 2 }
        };
        double[] b = { 1, 2, 3 };

        double[] x = Solve(a, b);
        Console.WriteLine("Solution x: " + string.Join(", ", Array.ConvertAll(x, v => v.ToString("F6"))));
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
