---
title: "A-law algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "G.711 A-law audio companding: piecewise logarithmic encoding and expansion equations with a complete C# implementation."
tags: ["Algorithms", "Compression", "Audio"]
keywords: ["A-law algorithm", "G.711", "Companding", "PCM", "C#"]
cover:
    image: "algorithms/covers/a-law-algorithm.png"
    alt: "A-law algorithm algorithm thumbnail"
---

The **A-law algorithm** is a standard companding algorithm defined in **ITU-T G.711** (used primarily in Europe and international telephony) to compress 13-bit linear PCM audio samples into 8-bit logarithmic samples. Companding allocates finer quantization steps to quiet speech signals and coarser steps to loud peaks, improving the signal-to-quantization-noise ratio across a wide dynamic range.

## Encoding & Expansion Equations

{{< algo-sim algo="a-law-algorithm" family="compression" gif="../../algorithms/gifs/a-law-algorithm.gif" alt="Step-by-step visualization of A-law algorithm" >}}

For a normalized input signal $x \in [-1, 1]$ and compression parameter $A$ (standardized at $A = 87.6$):

**Forward encoding** $F(x)$:

$$
F(x) = \operatorname{sgn}(x) \begin{cases}
\dfrac{A |x|}{1 + \ln(A)}, & |x| < \dfrac{1}{A} \cr
\dfrac{1 + \ln(A |x|)}{1 + \ln(A)}, & \dfrac{1}{A} \le |x| \le 1
\end{cases}
$$

**Inverse expansion** $F^{-1}(y)$ for $y \in [-1, 1]$:

$$
F^{-1}(y) = \operatorname{sgn}(y) \begin{cases}
\dfrac{|y|(1 + \ln(A))}{A}, & |y| < \dfrac{1}{1 + \ln(A)} \cr
\dfrac{\exp\big(|y|(1 + \ln(A)) - 1\big)}{A}, & \dfrac{1}{1 + \ln(A)} \le |y| \le 1
\end{cases}
$$

## A-law vs. $\mu$-law

- **A-law** ($A = 87.6$): Slightly better signal-to-distortion ratio for very small signals; used in European E1 systems and international links.
- **$\mu$-law** ($\mu = 255$): Slightly wider dynamic range at the cost of higher proportional distortion on low-amplitude signals; used in North America and Japan (T1 systems).

## C# Implementation

The following C# implementation provides both the continuous mathematical companding curves (`Compress` / `Expand`) and standard G.711 16-bit PCM to 8-bit A-law byte encoding (`EncodeSample` / `DecodeSample`):

```csharp
using System;

public static class ALawCodec
{
    private const double A = 87.6;
    private static readonly double InvOnePlusLnA = 1.0 / (1.0 + Math.Log(A));

    /// <summary>Continuous A-law compression for normalized input x in [-1, 1].</summary>
    public static double Compress(double x)
    {
        double absX = Math.Abs(x);
        double mag = absX < (1.0 / A)
            ? A * absX * InvOnePlusLnA
            : (1.0 + Math.Log(A * absX)) * InvOnePlusLnA;

        return Math.CopySign(mag, x);
    }

    /// <summary>Continuous A-law expansion for normalized input y in [-1, 1].</summary>
    public static double Expand(double y)
    {
        double absY = Math.Abs(y);
        double onePlusLnA = 1.0 + Math.Log(A);
        double mag = absY < InvOnePlusLnA
            ? (absY * onePlusLnA) / A
            : Math.Exp(absY * onePlusLnA - 1.0) / A;

        return Math.CopySign(mag, y);
    }

    /// <summary>Encodes a 16-bit signed linear PCM sample into an 8-bit G.711 A-law byte.</summary>
    public static byte EncodeSample(short pcm)
    {
        int sign = (pcm < 0) ? 0x00 : 0x80;
        int sample = pcm < 0 ? ~pcm : pcm;
        if (sample > 32767) sample = 32767;

        int exponent = 7;
        for (int mask = 0x4000; (sample & mask) == 0 && exponent > 0; exponent--, mask >>= 1) { }

        int mantissa = (sample >> (exponent == 0 ? 4 : exponent + 3)) & 0x0F;
        byte encoded = (byte)(sign | (exponent << 4) | mantissa);
        return (byte)(encoded ^ 0x55);
    }

    /// <summary>Decodes an 8-bit G.711 A-law byte back into a 16-bit linear PCM sample.</summary>
    public static short DecodeSample(byte aLaw)
    {
        aLaw ^= 0x55;
        int sign = aLaw & 0x80;
        int exponent = (aLaw & 0x70) >> 4;
        int data = (aLaw & 0x0F) << 4;

        data += 8;
        if (exponent != 0)
            data += 0x100;
        if (exponent > 1)
            data <<= (exponent - 1);

        return (short)(sign == 0 ? -data : data);
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
