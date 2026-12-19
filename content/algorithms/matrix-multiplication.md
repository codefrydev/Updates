---
title: "Matrix multiplication"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Matrix product definition, dimension rules, cache-friendly i-k-j loop order, and C# implementation."
tags: ["Algorithms", "Numerical", "Linear Algebra"]
keywords: ["Matrix multiplication", "Linear algebra", "Cache blocking", "Strassen", "C#"]
cover:
    image: "algorithms/covers/matrix-multiplication.png"
    alt: "Matrix multiplication algorithm thumbnail"
---

**Matrix multiplication** is a binary operation that produces an $m \times p$ matrix $C = AB$ from an $m \times n$ matrix $A$ and an $n \times p$ matrix $B$. It is defined if and only if the number of columns in $A$ equals the number of rows in $B$.

## Definition

{{< algo-sim algo="matrix-multiplication" family="numerical" gif="../../algorithms/gifs/matrix-multiplication.gif" alt="Step-by-step visualization of Matrix multiplication" >}}

Each entry $C_{ij}$ is the dot product of the $i$-th row of $A$ and the $j$-th column of $B$:

$$
C_{ij} = \sum_{k=1}^{n} A_{ik} B_{kj}, \quad 1 \le i \le m,\; 1 \le j \le p
$$

## Complexity & Optimization

- **Standard complexity**: $O(mnp)$, or $O(n^3)$ for square $n \times n$ matrices.
- **Cache-friendly loop order (`i–k–j`)**: In row-major memory layouts (C, C#, NumPy), placing `j` in the innermost loop streams `B[k, j]` and `C[i, j]` sequentially, avoiding cache misses from striding down columns of `B`.
- **Sub-cubic algorithms**: **Strassen's algorithm** achieves $O(n^{2.8074})$, while **Coppersmith–Winograd** variants improve the asymptotic exponent further at the cost of large constant factors.

## C# Implementation

```csharp
using System;

public static class MatrixMultiplier
{
    public static double[,] Multiply(double[,] a, double[,] b)
    {
        int m = a.GetLength(0);
        int n = a.GetLength(1);
        int nB = b.GetLength(0);
        int p = b.GetLength(1);

        if (n != nB)
            throw new ArgumentException($"Incompatible dimensions: ({m}x{n}) cannot multiply ({nB}x{p}).");

        var c = new double[m, p];

        // i-k-j order improves spatial cache locality in row-major arrays
        for (int i = 0; i < m; i++)
        {
            for (int k = 0; k < n; k++)
            {
                double aik = a[i, k];
                if (aik == 0.0) continue;

                for (int j = 0; j < p; j++)
                    c[i, j] += aik * b[k, j];
            }
        }

        return c;
    }
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})
