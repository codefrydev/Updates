---
title: "Companding"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Companding (compressing and expanding) applies a non-linear transfer function before uniform quantization to preserve signal-to-noise ratio across a wide dynamic range."
tags: ["Algorithms", "Compression"]
keywords: ["Companding", "mu-law", "A-law", "G.711", "Quantization", "Dynamic range"]
cover:
    image: "algorithms/covers/companding.png"
    alt: "Companding algorithm thumbnail"
---

**Companding** (a portmanteau of **compressing** and **expanding**) is a signal-processing technique for transmitting or storing signals with a large dynamic range over a channel or quantizer with a smaller dynamic range. Before transmission or quantization, a non-linear **compressor** $F(x)$ boosts small-amplitude signals relative to large-amplitude ones; at the receiver, the inverse **expander** $F^{-1}(y)$ restores the original dynamic range.

In digital telephony (ITU-T **G.711**), companding allows 13- to 14-bit linear PCM speech to be quantized into 8-bit samples while maintaining a nearly uniform **Signal-to-Quantization-Noise Ratio (SQNR)** across quiet and loud passages.

## Mathematical Formulation

{{< algo-sim algo="companding" family="compression" gif="../../algorithms/gifs/companding.gif" alt="Step-by-step visualization of Companding" >}}

### $\mu$-law Companding (North America & Japan)

For a normalized input $x \in [-1, 1]$ and parameter $\mu$ (standard $\mu = 255$):

$$F(x) = \operatorname{sgn}(x) \frac{\ln(1 + \mu \lvert x \rvert)}{\ln(1 + \mu)}$$

Its exact inverse is:

$$F^{-1}(y) = \operatorname{sgn}(y) \frac{(1 + \mu)^{\lvert y \rvert} - 1}{\mu}$$

### $A$-law Companding (Europe & International)

For $x \in [-1, 1]$ and parameter $A$ (standard $A = 87.6$), $A$-law uses a linear segment near zero and a logarithmic segment above $1/A$:

$$F(x) = \operatorname{sgn}(x) \begin{cases} \dfrac{A \lvert x \rvert}{1 + \ln A}, & \lvert x \rvert < \dfrac{1}{A} \cr \dfrac{1 + \ln(A \lvert x \rvert)}{1 + \ln A}, & \dfrac{1}{A} \le \lvert x \rvert \le 1 \end{cases}$$

Its inverse is:

$$F^{-1}(y) = \operatorname{sgn}(y) \begin{cases} \dfrac{\lvert y \rvert (1 + \ln A)}{A}, & \lvert y \rvert < \dfrac{1}{1 + \ln A} \cr \dfrac{\exp\big(\lvert y \rvert (1 + \ln A) - 1\big)}{A}, & \dfrac{1}{1 + \ln A} \le \lvert y \rvert \le 1 \end{cases}$$

## Properties & Trade-offs

| Property | $\mu$-law ($\mu = 255$) | $A$-law ($A = 87.6$) |
| --- | --- | --- |
| Dynamic range (14-bit / 13-bit $\to$ 8-bit) | Slightly higher dynamic range | Slightly better SQNR at very small signals |
| Behavior near $x = 0$ | Smooth logarithmic curve | Linear segment (avoids infinite slope) |
| Complexity per sample | $O(1)$ (or 256/65536-entry LUT) | $O(1)$ (or piecewise-linear segment shift) |

- **Strengths**: Simple, stateless, zero-latency sample-by-sample encoding ($O(1)$ time and space) with hardware-friendly piecewise-linear approximations.
- **Weaknesses**: Lossy quantization tailored to speech/audio perceptual sensitivity; not suited for data requiring bit-exact reconstruction.

## C# Implementation

```csharp
using System;

public static class Companding
{
    public const double DefaultMu = 255.0;
    public const double DefaultA = 87.6;

    public static double CompressMuLaw(double x, double mu = DefaultMu)
    {
        x = Math.Clamp(x, -1.0, 1.0);
        return Math.Sign(x) * Math.Log(1.0 + mu * Math.Abs(x)) / Math.Log(1.0 + mu);
    }

    public static double ExpandMuLaw(double y, double mu = DefaultMu)
    {
        y = Math.Clamp(y, -1.0, 1.0);
        return Math.Sign(y) * (Math.Pow(1.0 + mu, Math.Abs(y)) - 1.0) / mu;
    }

    public static double CompressALaw(double x, double a = DefaultA)
    {
        x = Math.Clamp(x, -1.0, 1.0);
        double absX = Math.Abs(x);
        double denom = 1.0 + Math.Log(a);

        double mag = absX < 1.0 / a
            ? (a * absX) / denom
            : (1.0 + Math.Log(a * absX)) / denom;

        return Math.Sign(x) * mag;
    }

    public static double ExpandALaw(double y, double a = DefaultA)
    {
        y = Math.Clamp(y, -1.0, 1.0);
        double absY = Math.Abs(y);
        double denom = 1.0 + Math.Log(a);

        double mag = absY < 1.0 / denom
            ? (absY * denom) / a
            : Math.Exp(absY * denom - 1.0) / a;

        return Math.Sign(y) * mag;
    }

    // 16-bit PCM <-> 8-bit companded byte helpers using mu-law
    public static byte EncodeMuLaw8Bit(short pcm16)
    {
        double normalized = pcm16 / 32768.0;
        double compressed = CompressMuLaw(normalized);
        int quantized = (int)Math.Round((compressed + 1.0) * 127.5);
        return (byte)Math.Clamp(quantized, 0, 255);
    }

    public static short DecodeMuLaw8Bit(byte code)
    {
        double compressed = (code / 127.5) - 1.0;
        double expanded = ExpandMuLaw(compressed);
        int pcm = (int)Math.Round(expanded * 32768.0);
        return (short)Math.Clamp(pcm, short.MinValue, short.MaxValue);
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
