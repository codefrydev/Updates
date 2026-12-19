---
title: "Dolby Digital"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Perceptual lossy multichannel audio compression standard (AC-3 / ATSC A/52) built around the Modified Discrete Cosine Transform and psychoacoustic bit allocation."
tags: ["Algorithms", "Compression"]
keywords: ["Dolby Digital", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/dolby-digital.png"
    alt: "Dolby Digital algorithm thumbnail"
---

**Dolby Digital** (originally **AC-3**, standardized as **ATSC A/52**) is a perceptual lossy audio compression technology developed by Dolby Laboratories. It encodes up to $5.1$ discrete channels (five full-bandwidth channels from $20\text{ Hz}$ to $20\text{ kHz}$ plus one Low-Frequency Effects channel from $20\text{ Hz}$ to $120\text{ Hz}$) at bitrates up to $640\text{ kbit/s}$ and sample rates up to $48\text{ kHz}$.

## Core Coding Pipeline

{{< algo-sim algo="dolby-digital" family="compression" gif="../../algorithms/gifs/dolby-digital.gif" alt="Step-by-step visualization of Dolby Digital" >}}

AC-3 achieves roughly $10:1$ to $12:1$ compression by exploiting both temporal/spectral redundancy and human auditory masking:

1. **Framing & Synchronization**: Audio is segmented into frames of $1536$ PCM samples per channel ($32\text{ ms}$ at $48\text{ kHz}$). Each frame begins with a `0x0B77` syncword, sample-rate/frame-size header, and metadata (dialog normalization, dynamic range control, downmix coefficients).
2. **Filterbank (MDCT)**: Each frame is divided into $6$ audio blocks of $256$ samples. Using a $50\%$ overlap-add window, the encoder applies a **Modified Discrete Cosine Transform (MDCT)**—a $512$-point transform for stationary signals or two $256$-point transforms during transients to prevent pre-echo:
   $$X_k = \sum_{n=0}^{N-1} w(n) \, x(n) \cos\!\left[\frac{\pi}{N}\left(n + \frac{1}{2} + \frac{N}{4}\right)\left(k + \frac{1}{2}\right)\right], \quad k = 0, \dots, \frac{N}{2} - 1$$
3. **Exponent & Mantissa Decomposition**: Each MDCT coefficient is represented in floating-point form as a coarse **exponent** (which defines the spectral envelope in $6\text{ dB}$ steps) and a **mantissa**. Exponents are differentially coded across frequency and optionally shared across blocks.
4. **Parametric Bit Allocation**: Both encoder and decoder run the *same* deterministic psychoacoustic masking model on the transmitted exponents to compute the signal-to-mask ratio per subband and assign bit-precisions to each mantissa—avoiding the need to transmit per-band bit-allocation tables.
5. **Channel Coupling**: At high frequencies where human localization relies on signal envelopes rather than fine phase, channels can be combined into a single composite coupling channel plus per-channel coupling coordinates.

## Family Variants

| Format | Max Channels | Max Bitrate | Key Distinction |
| :--- | :--- | :--- | :--- |
| **AC-3 (Dolby Digital)** | $5.1$ | $640\text{ kbit/s}$ | Baseline ATSC A/52 lossy MDCT codec |
| **Dolby Digital EX** | $6.1$ / $7.1$ | $640\text{ kbit/s}$ | Matrix-encodes rear center into Ls/Rs |
| **E-AC-3 (Dolby Digital Plus)** | $15.1$ | $6.144\text{ Mbit/s}$ | Enhanced coding tools, adaptive hybrid transforms |
| **Dolby AC-4** | $7.1.4+$ (object) | Variable | $\sim 50\%$ bitrate reduction over AC-3/E-AC-3 |
| **Dolby TrueHD** | $8$ (Blu-ray) / $16$ | $18\text{ Mbit/s}$ | Lossless compression based on Meridian Lossless Packing |

## Trade-offs & Applications

- **Backward Compatibility & Downmixing**: AC-3 bitstreams carry explicit downmix metadata so a $5.1$ stream can be cleanly folded to $2.0$ stereo or mono at the decoder.
- **Deterministic Bit Allocation**: Computing bit allocation from transmitted exponents saves header bits and guarantees encoder/decoder synchronization, at the cost of coupling quantization resolution to the exponent envelope.
- **Patent Status**: The core AC-3 patents expired in March 2017, making software decoders (such as `liba52` and FFmpeg's `ac3`) royalty-free.

## C# Implementation

The following C# implementation demonstrates the core **forward and inverse MDCT** with a sine window and $50\%$ overlap-add reconstruction—the mathematical backbone of AC-3's time-to-frequency filterbank.

```csharp
using System;

public static class MdctFilterbank
{
    public static double[] CreateSineWindow(int n)
    {
        double[] window = new double[n];
        for (int i = 0; i < n; i++)
        {
            window[i] = Math.Sin(Math.PI * (i + 0.5) / n);
        }
        return window;
    }

    // Forward MDCT: maps N windowed time samples to N/2 frequency coefficients.
    public static double[] ForwardMdct(double[] samples, double[] window)
    {
        int n = samples.Length;
        int half = n / 2;
        double[] coeffs = new double[half];
        double shift = 0.5 + n / 4.0;

        for (int k = 0; k < half; k++)
        {
            double sum = 0.0;
            for (int i = 0; i < n; i++)
            {
                double angle = (Math.PI / half) * (i + shift) * (k + 0.5);
                sum += samples[i] * window[i] * Math.Cos(angle);
            }
            coeffs[k] = sum;
        }

        return coeffs;
    }

    // Inverse MDCT: maps N/2 frequency coefficients back to N time-domain samples.
    public static double[] InverseMdct(double[] coeffs, double[] window)
    {
        int half = coeffs.Length;
        int n = half * 2;
        double[] output = new double[n];
        double shift = 0.5 + n / 4.0;
        double scale = 2.0 / half;

        for (int i = 0; i < n; i++)
        {
            double sum = 0.0;
            for (int k = 0; k < half; k++)
            {
                double angle = (Math.PI / half) * (i + shift) * (k + 0.5);
                sum += coeffs[k] * Math.Cos(angle);
            }
            output[i] = sum * scale * window[i];
        }

        return output;
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
