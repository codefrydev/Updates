---
title: "Karmarkar's algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Karmarkar's algorithm is a polynomial-time interior-point method for solving linear programming problems using projective scaling."
tags: ["Algorithms", "Optimization"]
keywords: ["Karmarkar's algorithm", "Algorithms", "Optimization"]
cover:
    image: "algorithms/covers/karmarkars-algorithm.png"
    alt: "Karmarkar's algorithm algorithm thumbnail"
---

**Karmarkar's algorithm**, introduced by Narendra Karmarkar in 1984, was the first interior-point method for **Linear Programming (LP)** to achieve both polynomial-time worst-case complexity and strong practical performance.

Whereas the **Simplex method** walks along boundary vertices of the feasible polytope (exponential worst-case) and the **Ellipsoid method** is polynomial-time ($O(n^4 L)$) but slow in practice, Karmarkar's algorithm cuts directly through the **strict interior** of the feasible region.

## Canonical Formulation

{{< algo-sim algo="karmarkars-algorithm" family="optimization" gif="../../algorithms/gifs/karmarkars-algorithm.gif" alt="Step-by-step visualization of Karmarkar's algorithm" >}}

Karmarkar's algorithm solves linear programs in standard projective (simplex) form:

$$\begin{aligned}
\min_{x \in \mathbb{R}^n} \quad & c^T x \cr
\text{subject to} \quad & A x = 0 \cr
& \mathbf{1}^T x = 1 \cr
& x \ge 0
\end{aligned}$$

where $A \in \mathbb{R}^{m \times n}$, the initial strictly interior point $x^{(0)} = \frac{1}{n}\mathbf{1}$ satisfies $A x^{(0)} = 0$, and the optimal objective value is $0$ (general LPs can be transformed into this form via primal-dual homogenization).

## Projective Scaling Step

At iteration $k$ with strictly positive feasible point $x^{(k)} > 0$:

1. **Rescale to the simplex center**: Form the diagonal scaling matrix $D = \operatorname{diag}(x^{(k)})$ and map $x^{(k)}$ to the center $\frac{1}{n}\mathbf{1}$ via the projective transformation $y = \frac{D^{-1}x}{\mathbf{1}^T D^{-1}x}$.
2. **Project the scaled cost**: Let $B = \begin{pmatrix} A D \cr \mathbf{1}^T \end{pmatrix}$. Compute the orthogonal projection of the scaled gradient $\hat{c} = D c$ onto the nullspace of $B$:
   $$c_p = \left(I - B^T (B B^T)^{-1} B\right) \hat{c}$$
3. **Step inside the inscribed sphere**: Move from $\frac{1}{n}\mathbf{1}$ along the normalized descent direction $-\frac{c_p}{\lVert c_p \rVert_2}$ by radius $\alpha r$, where $r = \frac{1}{\sqrt{n(n-1)}}$ is the radius of the largest sphere inscribed in the simplex and $\alpha \in (0, 1)$ (e.g., $\alpha = \frac{1}{4}$):
   $$y_{\text{next}} = \frac{1}{n}\mathbf{1} - \alpha r \frac{c_p}{\lVert c_p \rVert_2}$$
4. **Inverse projective map**: Map back to the original coordinates:
   $$x^{(k+1)} = \frac{D y_{\text{next}}}{\mathbf{1}^T D y_{\text{next}}}$$

Each step reduces Karmarkar's potential function $f(x) = \sum_{i=1}^n \ln\!\left(\frac{c^T x}{x_i}\right)$ by a constant amount, guaranteeing convergence to $L$-bit accuracy in $O(n L)$ iterations.

## Complexity

- **Arithmetic operations**: $O(n^{3.5} L)$ operations on $O(L)$-bit numbers (or $O(m^{1.5} n^2 L)$ when $m$ constraints differ from $n$ variables).
- **Bit complexity**: $O(n^{3.5} L^2 \log L \log \log L)$ using FFT-based multiplication.

## C# Implementation

The following self-contained C# implementation executes Karmarkar's projective scaling loop on the canonical simplex LP ($\min c^T x$ s.t. $Ax = 0, \mathbf{1}^T x = 1, x \ge 0$):

```csharp
using System;

public static class KarmarkarLpSolver
{
    public static double[] SolveCanonical(
        double[,] a,
        double[] c,
        double alpha = 0.25,
        int maxIterations = 200,
        double tolerance = 1e-9)
    {
        int m = a.GetLength(0);
        int n = a.GetLength(1);
        if (c.Length != n) throw new ArgumentException("Cost vector length must match columns of A.");

        var x = new double[n];
        for (int i = 0; i < n; i++) x[i] = 1.0 / n;

        double r = 1.0 / Math.Sqrt(n * (n - 1.0));
        int rows = m + 1; // B = [A*D; 1^T]

        for (int iter = 0; iter < maxIterations; iter++)
        {
            double obj = Dot(c, x);
            if (obj < tolerance) break;

            // Build B = [A * diag(x); 1^T] (rows x n) and cHat = diag(x) * c
            var b = new double[rows, n];
            var cHat = new double[n];
            for (int j = 0; j < n; j++)
            {
                cHat[j] = x[j] * c[j];
                for (int i = 0; i < m; i++)
                {
                    b[i, j] = a[i, j] * x[j];
                }
                b[m, j] = 1.0;
            }

            // Solve (B * B^T) * lambda = B * cHat
            var bbt = new double[rows, rows];
            var rhs = new double[rows];
            for (int i = 0; i < rows; i++)
            {
                double rSum = 0.0;
                for (int k = 0; k < n; k++) rSum += b[i, k] * cHat[k];
                rhs[i] = rSum;

                for (int j = i; j < rows; j++)
                {
                    double sum = 0.0;
                    for (int k = 0; k < n; k++) sum += b[i, k] * b[j, k];
                    bbt[i, j] = sum;
                    bbt[j, i] = sum;
                }
            }

            double[] lambda = SolveLinearSystem(bbt, rhs);

            // Projected cost cp = cHat - B^T * lambda
            var cp = new double[n];
            double cpNormSq = 0.0;
            for (int j = 0; j < n; j++)
            {
                double btLambda = 0.0;
                for (int i = 0; i < rows; i++) btLambda += b[i, j] * lambda[i];
                cp[j] = cHat[j] - btLambda;
                cpNormSq += cp[j] * cp[j];
            }

            double cpNorm = Math.Sqrt(cpNormSq);
            if (cpNorm < 1e-14) break;

            // Step inside the inscribed sphere and apply inverse projective map
            double denom = 0.0;
            var xNext = new double[n];
            for (int j = 0; j < n; j++)
            {
                double yj = (1.0 / n) - alpha * r * (cp[j] / cpNorm);
                xNext[j] = x[j] * yj;
                denom += xNext[j];
            }

            for (int j = 0; j < n; j++) x[j] = xNext[j] / denom;
        }

        return x;
    }

    private static double Dot(double[] a, double[] b)
    {
        double s = 0.0;
        for (int i = 0; i < a.Length; i++) s += a[i] * b[i];
        return s;
    }

    private static double[] SolveLinearSystem(double[,] matrix, double[] rhs)
    {
        int n = rhs.Length;
        var a = (double[,])matrix.Clone();
        var b = (double[])rhs.Clone();

        for (int col = 0; col < n; col++)
        {
            int pivot = col;
            for (int row = col + 1; row < n; row++)
            {
                if (Math.Abs(a[row, col]) > Math.Abs(a[pivot, col])) pivot = row;
            }

            for (int j = col; j < n; j++) (a[col, j], a[pivot, j]) = (a[pivot, j], a[col, j]);
            (b[col], b[pivot]) = (b[pivot], b[col]);

            double diag = a[col, col];
            if (Math.Abs(diag) < 1e-15) continue;

            for (int row = col + 1; row < n; row++)
            {
                double factor = a[row, col] / diag;
                for (int j = col; j < n; j++) a[row, j] -= factor * a[col, j];
                b[row] -= factor * b[col];
            }
        }

        var x = new double[n];
        for (int i = n - 1; i >= 0; i--)
        {
            double sum = b[i];
            for (int j = i + 1; j < n; j++) sum -= a[i, j] * x[j];
            x[i] = Math.Abs(a[i, i]) < 1e-15 ? 0.0 : sum / a[i, i];
        }
        return x;
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
