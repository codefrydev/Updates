---
title: "DTS"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "DTS Coherent Acoustics (DCA) perceptual multichannel audio codec family, covering subband ADPCM coding, psychoacoustic bit allocation, and lossless/object extensions."
tags: ["Algorithms", "Compression"]
keywords: ["DTS", "DTS Coherent Acoustics", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/dts.png"
    alt: "DTS algorithm thumbnail"
---

**DTS** (**Digital Theater Systems**, standardized as **DTS Coherent Acoustics / DCA**, ETSI TS 102 114) is a family of perceptual multichannel audio compression algorithms used in cinema, DVD, Blu-ray, and broadcast. Unlike MDCT-based codecs such as AC-3 or AAC, core DTS Coherent Acoustics uses a **32-band Quadrature Mirror Filter (QMF) bank** combined with **Adaptive Differential Pulse-Code Modulation (ADPCM)** within each subband.

## Core Coding Pipeline (DTS Coherent Acoustics)

{{< algo-sim algo="dts" family="compression" gif="../../algorithms/gifs/dts.gif" alt="Step-by-step visualization of DTS" >}}

1. **32-Band Subband Analysis**: Input PCM samples (typically $48\text{ kHz}$ across up to $5.1$ channels) are split by a polyphase QMF filterbank into $32$ equally spaced frequency subbands.
2. **ADPCM Linear Prediction**: Within each subband, temporal correlation is exploited using a $4$-tap linear predictor. The encoder selects prediction coefficients from a codebook and computes the residual error between the actual subband sample and the predicted sample.
3. **Psychoacoustic Quantization & Bit Allocation**: A masking model evaluates spectral energy across subbands and assigns quantizer step sizes (Huffman-coded or fixed-width) to the ADPCM residuals, allocating more bits to perceptually dominant subbands.
4. **Core + Extension Architecture**: A core $5.1$ bitstream (commonly $754.5\text{ kbit/s}$ or $1509.75\text{ kbit/s}$) is self-contained and backward-compatible. Higher-tier variants append extension substreams (e.g., **XLL** for lossless, **X96** for $96\text{ kHz}$, **XXCH** for $7.1$ channels) that legacy decoders safely ignore.

## Format Family Comparison

| Variant | Coding Mechanism | Channels | Typical Bitrate |
| :--- | :--- | :--- | :--- |
| **DTS Digital Surround (Core)** | 32-band QMF + ADPCM (lossy) | Up to $5.1$ | $754.5$ or $1509.75\text{ kbit/s}$ |
| **DTS-HD High Resolution** | Core + high-frequency/channel extensions (lossy) | Up to $7.1$ | Up to $6.0\text{ Mbit/s}$ |
| **DTS-HD Master Audio (XLL)** | Lossy core + lossless residual correction | Up to $7.1$ | Variable, up to $24.5\text{ Mbit/s}$ |
| **DTS:X** | Object-based audio over DTS-HD MA | Dynamic (speaker-agnostic) | Variable |

## Trade-offs & Applications

- **Higher Bitrate, Simpler Transform**: Core DTS operates at roughly $2\times$ to $3\times$ the bitrate of AC-3 ($1.5\text{ Mbit/s}$ vs. $448\text{–}640\text{ kbit/s}$). Because QMF + ADPCM avoids large-block MDCT transforms, it exhibits low coding delay and minimal pre-echo artifacts on sharp transients, at the expense of lower coding efficiency at very low bitrates.
- **Backward-Compatible Lossless**: DTS-HD Master Audio transmits a standard lossy core plus a bit-exact difference residual (**XLL**), enabling any legacy receiver to play the $5.1$ core while modern receivers reconstruct the original studio PCM bit-for-bit.

## C# Implementation

The following C# code demonstrates **subband ADPCM prediction and residual quantization**—the core compression mechanism used inside each DTS Coherent Acoustics subband.

```csharp
using System;

public static class SubbandAdpcmCodec
{
    /// <summary>
    /// Encodes a subband sample sequence using a 1st-order linear predictor and uniform quantizer.
    /// </summary>
    public static sbyte[] EncodeSubband(ReadOnlySpan<double> samples, double predictorCoeff, double stepSize)
    {
        sbyte[] quantizedResiduals = new sbyte[samples.Length];
        double reconstructedPrev = 0.0;

        for (int i = 0; i < samples.Length; i++)
        {
            double predicted = predictorCoeff * reconstructedPrev;
            double error = samples[i] - predicted;

            int q = (int)Math.Clamp(Math.Round(error / stepSize), sbyte.MinValue, sbyte.MaxValue);
            quantizedResiduals[i] = (sbyte)q;

            // Closed-loop reconstruction keeps encoder and decoder synchronized.
            reconstructedPrev = predicted + q * stepSize;
        }

        return quantizedResiduals;
    }

    /// <summary>
    /// Decodes quantized subband residuals back into reconstructed subband samples.
    /// </summary>
    public static double[] DecodeSubband(ReadOnlySpan<sbyte> quantizedResiduals, double predictorCoeff, double stepSize)
    {
        double[] reconstructed = new double[quantizedResiduals.Length];
        double prev = 0.0;

        for (int i = 0; i < quantizedResiduals.Length; i++)
        {
            double predicted = predictorCoeff * prev;
            double sample = predicted + quantizedResiduals[i] * stepSize;
            reconstructed[i] = sample;
            prev = sample;
        }

        return reconstructed;
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
