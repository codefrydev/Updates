---
title: "Butterfly diagram"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A butterfly is the core 2-point (or radix-r) combine step in Fast Fourier Transform algorithms that merges smaller DFTs into a larger DFT in O(N log N) time."
tags: ["Algorithms", "Numerical"]
keywords: ["Butterfly diagram", "Cooley–Tukey FFT", "Fast Fourier Transform", "Twiddle Factor", "Radix-2"]
cover:
    image: "algorithms/covers/butterfly-diagram.png"
    alt: "Butterfly diagram algorithm thumbnail"
---

In **Fast Fourier Transform (FFT)** algorithms, a **butterfly** is the elementary data-flow operation that combines the outputs of smaller Discrete Fourier Transforms (DFTs) into a larger DFT—or, in reverse, splits a larger DFT into smaller sub-transforms. Its name comes from the crossing lines in the radix-2 data-flow diagram, which resemble the wings of a butterfly. The same cross-connected structure also appears in the **Viterbi algorithm**, Walsh–Hadamard transforms, and bit-mixing networks.

## Mathematical Formulation

{{< algo-sim algo="butterfly-diagram" family="numerical" gif="../../algorithms/gifs/butterfly-diagram.gif" alt="Step-by-step visualization of Butterfly diagram" >}}

### Radix-2 Decimation-in-Time (DIT)

The Cooley–Tukey radix-2 FFT recursively splits a DFT of size $N = 2^p$ into even-indexed and odd-indexed sub-DFTs of size $N/2$. At each stage of size $m = 2^s$, corresponding elements $(x_0, x_1)$ separated by stride $m/2$ are combined using a primitive $m$-th root of unity (the **twiddle factor**) $\omega_m^k = e^{-2\pi i k / m}$:

$$\begin{aligned}
y_0 &= x_0 + \omega_m^k x_1 \cr
y_1 &= x_0 - \omega_m^k x_1
\end{aligned}$$

Notice that $\omega_m^k x_1$ is computed once and both added to and subtracted from $x_0$. This reduces the work per butterfly from two complex multiplications to **one complex multiplication and two complex additions**.

### Radix-2 Decimation-in-Frequency (DIF)

In **decimation-in-frequency**, the butterfly is applied before the twiddle factor multiplication, which naturally inverts the DIT butterfly (up to a factor of $1/2$ per stage, or $1/N$ overall):

$$\begin{aligned}
x_0 &= \frac{1}{2}(y_0 + y_1) \cr
x_1 &= \frac{\omega_m^{-k}}{2}(y_0 - y_1)
\end{aligned}$$

## Complexity & Properties

Across $N = 2^p$ points, there are $\log_2 N$ stages, each performing $N/2$ butterflies:

| Metric | Value | Notes |
| --- | --- | --- |
| Total Butterflies | $\frac{N}{2} \log_2 N$ | Each butterfly uses 1 complex multiply, 2 complex adds |
| Time Complexity | $O(N \log N)$ | Down from $O(N^2)$ for a direct DFT |
| Space Complexity | $O(N)$ | In-place after bit-reversal permutation |

- **In-place execution**: Because each butterfly reads $(x_0, x_1)$ and writes $(y_0, y_1)$ back to the exact same two array slots, an iterative radix-2 FFT needs no auxiliary buffer once the input is bit-reversed.
- **Higher radices**: Radix-4 or split-radix butterflies group multiple radix-2 stages together to reduce the number of non-trivial twiddle-factor multiplications and improve cache/register locality.

## C# Implementation

Below is an iterative, in-place radix-2 Cooley–Tukey FFT in C# built directly around the butterfly operation.

```csharp
using System;
using System.Numerics;

public static class Radix2ButterflyFft
{
    public static void Transform(Complex[] buffer, bool inverse = false)
    {
        if (buffer == null)
            throw new ArgumentNullException(nameof(buffer));

        int n = buffer.Length;
        if (n <= 1)
            return;
        if ((n & (n - 1)) != 0)
            throw new ArgumentException("Length must be a power of two.", nameof(buffer));

        BitReversePermute(buffer);

        double direction = inverse ? 1.0 : -1.0;

        for (int size = 2; size <= n; size <<= 1)
        {
            int half = size >> 1;
            double angleStep = direction * 2.0 * Math.PI / size;
            Complex wStep = new Complex(Math.Cos(angleStep), Math.Sin(angleStep));

            for (int start = 0; start < n; start += size)
            {
                Complex w = Complex.One;
                for (int k = 0; k < half; k++)
                {
                    int evenIdx = start + k;
                    int oddIdx = evenIdx + half;

                    // Radix-2 butterfly: one twiddle multiply, two additions
                    Complex t = w * buffer[oddIdx];
                    Complex u = buffer[evenIdx];
                    buffer[evenIdx] = u + t;
                    buffer[oddIdx] = u - t;

                    w *= wStep;
                }
            }
        }

        if (inverse)
        {
            for (int i = 0; i < n; i++)
                buffer[i] /= n;
        }
    }

    private static void BitReversePermute(Complex[] buffer)
    {
        int n = buffer.Length;
        int j = 0;
        for (int i = 1; i < n; i++)
        {
            int bit = n >> 1;
            while ((j & bit) != 0)
            {
                j ^= bit;
                bit >>= 1;
            }
            j ^= bit;

            if (i < j)
                (buffer[i], buffer[j]) = (buffer[j], buffer[i]);
        }
    }
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})
