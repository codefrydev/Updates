---
title: "Fast Fourier transform"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Cooley–Tukey radix-2 Fast Fourier Transform: computing the DFT in O(n log n) with bit-reversal permutation and C# implementation."
tags: ["Algorithms", "Numerical", "Signal Processing"]
keywords: ["Fast Fourier transform", "FFT", "DFT", "Cooley-Tukey", "C#"]
cover:
    image: "algorithms/covers/fast-fourier-transform.png"
    alt: "Fast Fourier transform algorithm thumbnail"
---

A **Fast Fourier Transform (FFT)** computes the Discrete Fourier Transform (DFT) of a sequence—or its inverse—in $O(n \log n)$ time instead of the $O(n^2)$ cost of direct evaluation.

## Discrete Fourier Transform

{{< algo-sim algo="fast-fourier-transform" family="numerical" gif="../../algorithms/gifs/fast-fourier-transform.gif" alt="Step-by-step visualization of Fast Fourier transform" >}}

For $N$ complex samples $x_0, x_1, \dots, x_{N-1}$, the DFT is:

$$
X_k = \sum_{n=0}^{N-1} x_n \, e^{-i \frac{2\pi}{N} k n}, \quad k = 0, \dots, N-1
$$

The **Cooley–Tukey radix-2 FFT** splits the sum into even-indexed and odd-indexed terms ($N = 2^m$), reusing twiddle factors $W_N^k = e^{-i 2\pi k / N}$ via butterfly operations:

$$
X_k = E_k + W_N^k O_k, \qquad X_{k + N/2} = E_k - W_N^k O_k
$$

## Complexity & Applications

- **Time complexity**: $O(n \log n)$.
- **Space complexity**: $O(n)$ (in-place iterative Cooley–Tukey).
- **Applications**: Spectral audio/signal analysis, fast polynomial multiplication ($O(n \log n)$), convolution, JPEG/image filtering, and PDE solvers.

## C# Implementation (Iterative Radix-2 Cooley–Tukey)

```csharp
using System;
using System.Numerics;

public static class FastFourierTransform
{
    /// <summary>Computes the in-place radix-2 FFT (or inverse FFT when inverse=true). Length must be a power of 2.</summary>
    public static void Transform(Complex[] buffer, bool inverse = false)
    {
        int n = buffer.Length;
        if (n == 0 || (n & (n - 1)) != 0)
            throw new ArgumentException("Buffer length must be a power of 2.", nameof(buffer));

        // Bit-reversal permutation
        for (int i = 1, j = 0; i < n; i++)
        {
            int bit = n >> 1;
            for (; (j & bit) != 0; bit >>= 1)
                j ^= bit;
            j ^= bit;

            if (i < j)
                (buffer[i], buffer[j]) = (buffer[j], buffer[i]);
        }

        // Iterative butterfly stages
        double angleSign = inverse ? 2.0 : -2.0;
        for (int len = 2; len <= n; len <<= 1)
        {
            double angle = angleSign * Math.PI / len;
            var wLen = new Complex(Math.Cos(angle), Math.Sin(angle));

            for (int i = 0; i < n; i += len)
            {
                var w = Complex.One;
                int half = len >> 1;
                for (int j = 0; j < half; j++)
                {
                    Complex u = buffer[i + j];
                    Complex v = buffer[i + j + half] * w;
                    buffer[i + j] = u + v;
                    buffer[i + j + half] = u - v;
                    w *= wLen;
                }
            }
        }

        if (inverse)
        {
            for (int i = 0; i < n; i++)
                buffer[i] /= n;
        }
    }
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})
