---
title: "Lossy compression"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Irreversible data compression that discards perceptually less-significant information to achieve high compression ratios."
tags: ["Algorithms", "Compression"]
keywords: ["Lossy compression", "Transform coding", "DCT", "Quantization", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/lossy-compression.png"
    alt: "Lossy compression algorithm thumbnail"
---

**Lossy compression** (irreversible compression) reduces data size by discarding information that is least noticeable to human perception or least relevant to the target application. Unlike lossless compression, the original input cannot be reconstructed bit-for-bit, but compression ratios are typically an order of magnitude higher—making lossy codecs indispensable for images, audio, and video streaming.

## Rate–Distortion Theory

{{< algo-sim algo="lossy-compression" family="compression" gif="../../algorithms/gifs/lossy-compression.gif" alt="Step-by-step visualization of Lossy compression" >}}

Lossy compression is governed by **rate–distortion theory**, which characterizes the minimum bitrate $R(D)$ (in bits per symbol) required to represent a source without exceeding an expected distortion $D = \mathbb{E}[d(X, \hat{X})]$:

$$R(D) = \min_{p(\hat{x} \mid x) :\, \mathbb{E}[d(X, \hat{X})] \le D} I(X; \hat{X})$$

Lower distortion requires a higher bitrate, while higher compression tolerates greater approximation error.

## Core Pipeline: Transform Coding

Most modern lossy codecs (JPEG, MP3, AAC, H.264, HEVC, AV1) follow a four-stage **transform coding** pipeline:

1. **Color / Perceptual Mapping**: Convert signals to a domain aligned with human perception (e.g., RGB to $\text{YCbCr}$ with chroma subsampling, or time-domain audio to subbands).
2. **Decorrelating Transform**: Map correlated samples into uncorrelated frequency coefficients using an orthogonal transform such as the **Discrete Cosine Transform (DCT)** or **Modified DCT (MDCT)**. Most signal energy concentrates into a few low-frequency coefficients.
   For an $N$-point 1D Type-II DCT:

   $$X_k = \alpha_k \sum_{n=0}^{N-1} x_n \cos\!\left(\frac{\pi (2n + 1) k}{2N}\right), \quad k = 0, \dots, N-1$$

   where $\alpha_0 = \sqrt{1/N}$ and $\alpha_k = \sqrt{2/N}$ for $k > 0$.
3. **Quantization (the Lossy Step)**: Divide each coefficient by a step size $\Delta_k$ and round to the nearest integer:

   $$q_k = \operatorname{round}\!\left(\frac{X_k}{\Delta_k}\right), \qquad \hat{X}_k = q_k \cdot \Delta_k$$

   Larger $\Delta_k$ values on high frequencies zero out fine details, creating long runs of zeros.
4. **Entropy Coding**: Losslessly encode the quantized coefficients using zig-zag ordering, run-length encoding, and Huffman or arithmetic coding (CABAC).

## Predictive Coding and Generation Loss

Video and speech codecs also use **predictive coding**: they predict the current frame or sample from previously decoded data (motion compensation in H.264/HEVC, linear prediction in CELP/Opus) and transform-quantize only the residual error.

Because information is permanently discarded during quantization, **generation loss** occurs if a lossy file is repeatedly decoded, edited, and re-encoded. Workflows should always archive a lossless master and encode lossy distribution copies from it.

## Typical Compression Ratios

| Media Type | Common Codecs | Typical Ratio | Perceptual Trade-off |
| :--- | :--- | :--- | :--- |
| Still images | JPEG, WebP, AVIF | 10:1 – 30:1 | Blocking, ringing, color banding |
| Audio | MP3, AAC, Opus | 8:1 – 15:1 | Pre-echo, high-frequency roll-off |
| Video | H.264, HEVC, AV1 | 50:1 – 200:1 | Motion blur, macroblocking |

## C# Implementation

The following C# implementation demonstrates the core of transform-based lossy compression: a 1D Type-II **DCT**, **uniform quantization** with frequency-weighted step sizes, **inverse DCT** reconstruction, and **PSNR** distortion measurement.

```csharp
using System;

public static class LossyDctCodec
{
    public static int[] Encode(ReadOnlySpan<double> block, double baseStep)
    {
        int n = block.Length;
        double[] dct = ForwardDct(block);
        int[] quantized = new int[n];

        for (int k = 0; k < n; k++)
        {
            // Increase quantization step for higher frequencies.
            double step = baseStep * (1.0 + 0.5 * k);
            quantized[k] = (int)Math.Round(dct[k] / step, MidpointRounding.AwayFromZero);
        }

        return quantized;
    }

    public static double[] Decode(ReadOnlySpan<int> quantized, double baseStep)
    {
        int n = quantized.Length;
        double[] dequantized = new double[n];

        for (int k = 0; k < n; k++)
        {
            double step = baseStep * (1.0 + 0.5 * k);
            dequantized[k] = quantized[k] * step;
        }

        return InverseDct(dequantized);
    }

    public static double[] ForwardDct(ReadOnlySpan<double> input)
    {
        int n = input.Length;
        double[] output = new double[n];

        for (int k = 0; k < n; k++)
        {
            double alpha = k == 0 ? Math.Sqrt(1.0 / n) : Math.Sqrt(2.0 / n);
            double sum = 0.0;
            for (int i = 0; i < n; i++)
            {
                sum += input[i] * Math.Cos(Math.PI * (2 * i + 1) * k / (2.0 * n));
            }
            output[k] = alpha * sum;
        }

        return output;
    }

    public static double[] InverseDct(ReadOnlySpan<double> coeffs)
    {
        int n = coeffs.Length;
        double[] output = new double[n];

        for (int i = 0; i < n; i++)
        {
            double sum = 0.0;
            for (int k = 0; k < n; k++)
            {
                double alpha = k == 0 ? Math.Sqrt(1.0 / n) : Math.Sqrt(2.0 / n);
                sum += alpha * coeffs[k] * Math.Cos(Math.PI * (2 * i + 1) * k / (2.0 * n));
            }
            output[i] = sum;
        }

        return output;
    }

    public static double ComputePsnr(ReadOnlySpan<double> original, ReadOnlySpan<double> reconstructed, double maxVal = 255.0)
    {
        double mse = 0.0;
        for (int i = 0; i < original.Length; i++)
        {
            double diff = original[i] - reconstructed[i];
            mse += diff * diff;
        }

        mse /= original.Length;
        return mse == 0.0 ? double.PositiveInfinity : 10.0 * Math.Log10((maxVal * maxVal) / mse);
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
