---
title: "Coppersmith–Winograd algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The Coppersmith–Winograd algorithm is a sub-cubic matrix multiplication algorithm that established the asymptotic exponent ω < 2.376 using tensor-rank techniques."
tags: ["Algorithms", "Numerical"]
keywords: ["Coppersmith–Winograd algorithm", "Algorithms", "Numerical"]
cover:
    image: "algorithms/covers/coppersmith-winograd-algorithm.png"
    alt: "Coppersmith–Winograd algorithm algorithm thumbnail"
---

The **Coppersmith–Winograd algorithm**, introduced by Don Coppersmith and Shmuel Winograd in 1990, is an asymptotically fast matrix multiplication algorithm. Multiplying two $n \times n$ matrices directly from the definition requires $O(n^3)$ scalar operations, and Strassen's algorithm (1969) reduced this to $O(n^{\log_2 7}) \approx O(n^{2.807})$. Coppersmith and Winograd lowered the asymptotic matrix multiplication exponent $\omega$ to $\omega < 2.375477$.

## Core Idea: Bilinear Tensor Rank and Laser Method

{{< algo-sim algo="coppersmith-winograd-algorithm" family="numerical" gif="../../algorithms/gifs/coppersmith-winograd-algorithm.gif" alt="Step-by-step visualization of Coppersmith–Winograd algorithm" >}}

Matrix multiplication of an $n \times n$ pair $(A, B)$ is a bilinear map whose algebraic complexity is governed by the **tensor rank** of the $n \times n \times n$ matrix multiplication tensor $\langle n, n, n \rangle$.

- **Strassen's Construction:** Decomposes $\langle 2, 2, 2 \rangle$ into rank 7 instead of 8, giving $\omega \le \log_2 7$.
- **Schönhage's Asymptotic Sum Inequality:** Shows that even a *disjoint sum* of smaller matrix multiplications can yield a bound on $\omega$ if its border rank is low.
- **Coppersmith–Winograd Construction:** Uses an identity for multiplying a sparse set of structured bilinear forms (based on Salem–Spencer arithmetic-progression-free sets) inside a large tensor power, then applies the **laser method** to extract large independent matrix multiplication blocks.

Taking higher tensor powers of the Coppersmith–Winograd tensor has yielded subsequent incremental improvements to the upper bound on $\omega$ (down to $\omega < 2.371339$).

## Practicality vs. Galactic Complexity

Although the Coppersmith–Winograd family gives the best known asymptotic exponents, it is a **galactic algorithm**:

| Algorithm | Asymptotic Time | Practical Crossover $n$ | Numerical Stability |
| :--- | :--- | :--- | :--- |
| Naive / Blocked GEMM | $O(n^3)$ | Small to very large | High |
| Strassen (1969) | $O(n^{2.807})$ | $n \approx 128\text{–}1024$ (exact/large) | Moderate |
| Coppersmith–Winograd (1990) | $O(n^{2.376})$ | Astronomically large ($> 10^{20}$) | Low |

Because the hidden constant factor is enormous, real-world numerical libraries (such as BLAS, Eigen, and cuBLAS) use cache-blocked $O(n^3)$ kernels with SIMD/tensor-core instructions, occasionally switching to Strassen's algorithm for huge matrices.

## C# Implementation

Because the full Coppersmith–Winograd tensor construction is purely of theoretical interest, practical sub-cubic implementations use **Strassen's recursive block algorithm** (which shares the same bilinear rank-reduction principle) with a blocked base case for small submatrices.

```csharp
using System;

public static class SubCubicMatrixMultiplication
{
    private const int LeafThreshold = 64;

    /// <summary>
    /// Multiplies two n x n matrices using Strassen's sub-cubic algorithm
    /// with a cache-friendly i-k-j base case.
    /// </summary>
    public static double[,] Multiply(double[,] a, double[,] b)
    {
        int n = a.GetLength(0);
        if (n != a.GetLength(1) || n != b.GetLength(0) || n != b.GetLength(1))
            throw new ArgumentException("Matrices must be square and of equal dimension.");

        if (n <= LeafThreshold)
            return MultiplyDirect(a, b);

        // Pad to next even size if odd
        int m = (n + 1) / 2;
        int padded = m * 2;
        double[,] ap = Pad(a, padded);
        double[,] bp = Pad(b, padded);
        double[,] cp = StrassenRecursive(ap, bp, padded);

        if (padded == n) return cp;

        var result = new double[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                result[i, j] = cp[i, j];
        return result;
    }

    private static double[,] StrassenRecursive(double[,] a, double[,] b, int n)
    {
        if (n <= LeafThreshold)
            return MultiplyDirect(a, b);

        int h = n / 2;
        var a11 = Slice(a, 0, 0, h);
        var a12 = Slice(a, 0, h, h);
        var a21 = Slice(a, h, 0, h);
        var a22 = Slice(a, h, h, h);

        var b11 = Slice(b, 0, 0, h);
        var b12 = Slice(b, 0, h, h);
        var b21 = Slice(b, h, 0, h);
        var b22 = Slice(b, h, h, h);

        var m1 = StrassenRecursive(Add(a11, a22), Add(b11, b22), h);
        var m2 = StrassenRecursive(Add(a21, a22), b11, h);
        var m3 = StrassenRecursive(a11, Sub(b12, b22), h);
        var m4 = StrassenRecursive(a22, Sub(b21, b11), h);
        var m5 = StrassenRecursive(Add(a11, a12), b22, h);
        var m6 = StrassenRecursive(Sub(a21, a11), Add(b11, b12), h);
        var m7 = StrassenRecursive(Sub(a12, a22), Add(b21, b22), h);

        var c11 = Add(Sub(Add(m1, m4), m5), m7);
        var c12 = Add(m3, m5);
        var c21 = Add(m2, m4);
        var c22 = Add(Sub(Add(m1, m3), m2), m6);

        return Combine(c11, c12, c21, c22, h);
    }

    private static double[,] MultiplyDirect(double[,] a, double[,] b)
    {
        int n = a.GetLength(0);
        var c = new double[n, n];
        for (int i = 0; i < n; i++)
        {
            for (int k = 0; k < n; k++)
            {
                double aik = a[i, k];
                for (int j = 0; j < n; j++)
                    c[i, j] += aik * b[k, j];
            }
        }
        return c;
    }

    private static double[,] Pad(double[,] src, int size)
    {
        int n = src.GetLength(0);
        if (n == size) return src;
        var dst = new double[size, size];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                dst[i, j] = src[i, j];
        return dst;
    }

    private static double[,] Slice(double[,] m, int row, int col, int size)
    {
        var r = new double[size, size];
        for (int i = 0; i < size; i++)
            for (int j = 0; j < size; j++)
                r[i, j] = m[row + i, col + j];
        return r;
    }

    private static double[,] Add(double[,] a, double[,] b) => CombineOp(a, b, 1.0);
    private static double[,] Sub(double[,] a, double[,] b) => CombineOp(a, b, -1.0);

    private static double[,] CombineOp(double[,] a, double[,] b, double sign)
    {
        int n = a.GetLength(0);
        var r = new double[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                r[i, j] = a[i, j] + sign * b[i, j];
        return r;
    }

    private static double[,] Combine(double[,] c11, double[,] c12, double[,] c21, double[,] c22, int h)
    {
        var r = new double[h * 2, h * 2];
        for (int i = 0; i < h; i++)
        {
            for (int j = 0; j < h; j++)
            {
                r[i, j] = c11[i, j];
                r[i, j + h] = c12[i, j];
                r[i + h, j] = c21[i, j];
                r[i + h, j + h] = c22[i, j];
            }
        }
        return r;
    }
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})
