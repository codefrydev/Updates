---
title: "WavPack"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "An open-source lossless and hybrid audio compression format using integer-only adaptive decorrelation and low-latency entropy coding."
tags: ["Algorithms", "Compression"]
keywords: ["WavPack", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/wavpack.png"
    alt: "WavPack algorithm thumbnail"
---

**WavPack** is an open-source lossless audio compression format created by David Bryant. It supports 8-, 16-, 24-, and 32-bit fixed-point PCM, 32-bit floating-point PCM, multichannel audio, and Direct Stream Digital (DSD). A distinctive feature is its **hybrid mode**, which splits the stream into a standalone lossy `.wv` file and a `.wvc` correction file that together reconstruct the original audio bit-for-bit.

## Core Algorithmic Pipeline

{{< algo-sim algo="wavpack" family="compression" gif="../../algorithms/gifs/wavpack.gif" alt="Step-by-step visualization of WavPack" >}}

### 1. Integer-Only Adaptive Decorrelation

To guarantee deterministic, bit-exact reconstruction across all CPU architectures without floating-point rounding discrepancies, WavPack's entire prediction path uses **integer arithmetic**.

For a sample $x[n]$, a simple linear predictor estimates the next value from recent samples. In fast mode, it uses second-order extrapolation:

$$\hat{x}[n] = 2x[n - 1] - x[n - 2].$$

In default and high modes, WavPack uses **adaptive LMS-style integer weights** $w_k$ (scaled by a fixed shift, e.g., $2^{10}$) across one or more decorrelation passes:

$$\hat{x}[n] = \left\lfloor \frac{w_1 x[n - 1] + w_2 x[n - 2]}{2^{10}} \right\rfloor, \qquad e[n] = x[n] - \hat{x}[n].$$

After each sample, weights are nudged in the direction of the sign of the residual $e[n]$ and the prior sample $x[n - k]$:

$$w_k \leftarrow w_k + \Delta \cdot \operatorname{sgn}(e[n]) \cdot \operatorname{sgn}(x[n - k]).$$

### 2. Stereo Joint Decorrelation

Stereo channels $(L, R)$ are typically strongly correlated. WavPack transforms them into mid-side (or difference-plus-channel) residuals:

$$M = \left\lfloor \frac{L + R}{2} \right\rfloor, \qquad S = L - R.$$

From $M$ and $S$, the original samples are losslessly recovered via $R = M - \lfloor S / 2 \rfloor$ and $L = R + S$. In adaptive mode, the encoder dynamically switches between $(S, M)$, $(S, L)$, and $(S, R)$ based on channel balance.

### 3. Low-Latency Entropy Coding & Hybrid Mode

Instead of Rice coding (which buffers blocks to estimate optimal Golomb parameters), WavPack encodes each residual $e[n]$ immediately using a **unary-coded bit-width / leading-zero count** followed by its remaining significant bits and sign.

- **Low latency:** Samples are emitted directly without block-wide lookahead.
- **Hybrid lossy/lossless:** Because significant bits are grouped explicitly, truncating the least-significant bits of the residual yields a lossy `.wv` stream, while storing the discarded bits in `.wvc` enables exact lossless restoration.

## Properties and Trade-offs

| Property | Characteristics |
| :--- | :--- |
| Compression Ratio | ~30%–70% of original PCM size (music-dependent) |
| Arithmetic | 100% integer data path (bit-exact across platforms) |
| Integrity | 32-bit CRC per block + optional stream-level MD5 |
| Modes | Lossless, Hybrid (`.wv` + `.wvc`), Fast / High / Asymmetric |

## C# Implementation

The following C# implementation demonstrates WavPack's core integer-only adaptive decorrelation and reversible stereo mid-side transform:

```csharp
using System;

public static class WavPackCore
{
    private const int WeightShift = 10;
    private const int WeightMax = 1 << WeightShift;

    /// <summary>
    /// Encodes 16-bit PCM mono samples into integer prediction residuals
    /// using an adaptive 1-tap integer decorrelator.
    /// </summary>
    public static int[] EncodeMono(ReadOnlySpan<short> samples, int delta = 2)
    {
        var residuals = new int[samples.Length];
        int prev = 0;
        int weight = 0;

        for (int i = 0; i < samples.Length; i++)
        {
            int sample = samples[i];
            int predicted = (weight * prev) >> WeightShift;
            int residual = sample - predicted;
            residuals[i] = residual;

            if (residual != 0 && prev != 0)
            {
                int sign = (residual ^ prev) >= 0 ? 1 : -1;
                weight = Math.Clamp(weight + delta * sign, -WeightMax, WeightMax);
            }
            prev = sample;
        }
        return residuals;
    }

    /// <summary>
    /// Losslessly reconstructs 16-bit PCM mono samples from prediction residuals.
    /// </summary>
    public static short[] DecodeMono(ReadOnlySpan<int> residuals, int delta = 2)
    {
        var samples = new short[residuals.Length];
        int prev = 0;
        int weight = 0;

        for (int i = 0; i < residuals.Length; i++)
        {
            int residual = residuals[i];
            int predicted = (weight * prev) >> WeightShift;
            int sample = predicted + residual;
            samples[i] = checked((short)sample);

            if (residual != 0 && prev != 0)
            {
                int sign = (residual ^ prev) >= 0 ? 1 : -1;
                weight = Math.Clamp(weight + delta * sign, -WeightMax, WeightMax);
            }
            prev = sample;
        }
        return samples;
    }

    /// <summary>
    /// Lossless integer mid-side stereo transform: (L, R) -> (Mid, Side).
    /// </summary>
    public static (int Mid, int Side) StereoDecorrelate(short left, short right)
    {
        int side = left - right;
        int mid = right + (side >> 1);
        return (mid, side);
    }

    /// <summary>
    /// Exact inverse of StereoDecorrelate: (Mid, Side) -> (L, R).
    /// </summary>
    public static (short Left, short Right) StereoCorrelate(int mid, int side)
    {
        int right = mid - (side >> 1);
        int left = right + side;
        return (checked((short)left), checked((short)right));
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
