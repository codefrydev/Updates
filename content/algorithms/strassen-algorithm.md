---
title: "Strassen algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Volker Strassen's divide-and-conquer matrix multiplication in O(n^2.8074) using 7 recursive block products, with a C# implementation."
tags: ["Algorithms", "Numerical", "Linear Algebra"]
keywords: ["Strassen algorithm", "Matrix multiplication", "Divide and conquer", "C#"]
cover:
    image: "algorithms/covers/strassen-algorithm.png"
    alt: "Strassen algorithm algorithm thumbnail"
---

The **Strassen algorithm** (Volker Strassen, 1969) was the first sub-cubic algorithm for **matrix multiplication**, reducing the asymptotic time complexity from $O(n^3)$ to $O(n^{\log_2 7}) \approx O(n^{2.8074})$.

## Recursive Block Formulation

{{< algo-sim algo="strassen-algorithm" family="numerical" gif="../../algorithms/gifs/strassen-algorithm.gif" alt="Step-by-step visualization of Strassen algorithm" >}}

Partition two $n \times n$ matrices $A$ and $B$ (padded to a power of $2$ if needed) into $\frac{n}{2} \times \frac{n}{2}$ submatrices:

$$
A = \begin{pmatrix} A_{11} & A_{12} \cr A_{21} & A_{22} \end{pmatrix}, \quad
B = \begin{pmatrix} B_{11} & B_{12} \cr B_{21} & B_{22} \end{pmatrix}
$$

Naive block multiplication requires **8** recursive multiplications. Strassen computes **7** intermediate products $M_1 \dots M_7$ instead:

$$
\begin{aligned}
M_1 &= (A_{11} + A_{22})(B_{11} + B_{22}) \cr
M_2 &= (A_{21} + A_{22}) B_{11} \cr
M_3 &= A_{11} (B_{12} - B_{22}) \cr
M_4 &= A_{22} (B_{21} - B_{11}) \cr
M_5 &= (A_{11} + A_{12}) B_{22} \cr
M_6 &= (A_{21} - A_{11})(B_{11} + B_{12}) \cr
M_7 &= (A_{12} - A_{22})(B_{21} + B_{22})
\end{aligned}
$$

The blocks of $C = AB$ are then combined using additions and subtractions:

$$
\begin{aligned}
C_{11} &= M_1 + M_4 - M_5 + M_7 \cr
C_{12} &= M_3 + M_5 \cr
C_{21} &= M_2 + M_4 \cr
C_{22} &= M_1 - M_2 + M_3 + M_6
\end{aligned}
$$

## Complexity & Practical Trade-offs

- **Time complexity**: $T(n) = 7T(n/2) + O(n^2) = O(n^{\log_2 7}) \approx O(n^{2.8074})$.
- **Ring requirement**: Because it uses subtraction, Strassen's algorithm works over any ring, not semirings without additive inverses (such as min-plus or Boolean semirings).
- **Cache-oblivious**: Recursive block splitting naturally improves cache locality.
- **Hybrid leaf cutoff**: Practical implementations fall back to standard $O(n^3)$ multiplication below a threshold (e.g., $n \le 64$) to avoid recursion and allocation overhead.

## C# Implementation

```csharp
using System;

public static class StrassenMatrixMultiplier
{
    private const int LeafThreshold = 64;

    public static double[,] Multiply(double[,] a, double[,] b)
    {
        int n = a.GetLength(0);
        if (n <= LeafThreshold)
            return MultiplyStandard(a, b);

        int half = n / 2;
        var a11 = Slice(a, 0, 0, half);
        var a12 = Slice(a, 0, half, half);
        var a21 = Slice(a, half, 0, half);
        var a22 = Slice(a, half, half, half);

        var b11 = Slice(b, 0, 0, half);
        var b12 = Slice(b, 0, half, half);
        var b21 = Slice(b, half, 0, half);
        var b22 = Slice(b, half, half, half);

        var m1 = Multiply(Add(a11, a22), Add(b11, b22));
        var m2 = Multiply(Add(a21, a22), b11);
        var m3 = Multiply(a11, Sub(b12, b22));
        var m4 = Multiply(a22, Sub(b21, b11));
        var m5 = Multiply(Add(a11, a12), b22);
        var m6 = Multiply(Sub(a21, a11), Add(b11, b12));
        var m7 = Multiply(Sub(a12, a22), Add(b21, b22));

        var c11 = Add(Sub(Add(m1, m4), m5), m7);
        var c12 = Add(m3, m5);
        var c21 = Add(m2, m4);
        var c22 = Add(Add(Sub(m1, m2), m3), m6);

        return Combine(c11, c12, c21, c22, n);
    }

    private static double[,] MultiplyStandard(double[,] a, double[,] b)
    {
        int n = a.GetLength(0);
        var c = new double[n, n];
        for (int i = 0; i < n; i++)
            for (int k = 0; k < n; k++)
                for (int j = 0; j < n; j++)
                    c[i, j] += a[i, k] * b[k, j];
        return c;
    }

    private static double[,] Add(double[,] a, double[,] b) => CombineOp(a, b, 1.0);
    private static double[,] Sub(double[,] a, double[,] b) => CombineOp(a, b, -1.0);

    private static double[,] CombineOp(double[,] a, double[,] b, double sign)
    {
        int n = a.GetLength(0);
        var res = new double[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                res[i, j] = a[i, j] + sign * b[i, j];
        return res;
    }

    private static double[,] Slice(double[,] m, int row, int col, int size)
    {
        var s = new double[size, size];
        for (int i = 0; i < size; i++)
            for (int j = 0; j < size; j++)
                s[i, j] = m[row + i, col + j];
        return s;
    }

    private static double[,] Combine(double[,] c11, double[,] c12, double[,] c21, double[,] c22, int n)
    {
        int half = n / 2;
        var c = new double[n, n];
        for (int i = 0; i < half; i++)
        {
            for (int j = 0; j < half; j++)
            {
                c[i, j] = c11[i, j];
                c[i, j + half] = c12[i, j];
                c[i + half, j] = c21[i, j];
                c[i + half, j + half] = c22[i, j];
            }
        }
        return c;
    }
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})
