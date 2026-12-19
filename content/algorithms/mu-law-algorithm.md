---
title: "Μ-law algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The μ-law (mu-law) algorithm is a logarithmic companding scheme standardized in ITU-T G.711 to encode 14-bit dynamic range speech into 8-bit PCM."
tags: ["Algorithms", "Compression"]
keywords: ["Μ-law algorithm", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/mu-law-algorithm.png"
    alt: "Μ-law algorithm algorithm thumbnail"
---

The **$\mu$-law algorithm** (**mu-law**, standardized as **PCMU** in **ITU-T G.711**) is a logarithmic companding (compressing–expanding) algorithm used in 8-bit digital telecommunications across North America and Japan (while Europe uses the closely related A-law). By spacing quantization levels logarithmically rather than linearly, $\mu$-law preserves fine resolution for quiet speech signals while covering a wide dynamic range in just 8 bits per sample.

## Mathematical Formulation

{{< algo-sim algo="mu-law-algorithm" family="compression" gif="../../algorithms/gifs/mu-law-algorithm.gif" alt="Step-by-step visualization of Μ-law algorithm" >}}

### Continuous Form

For a normalized input $x \in [-1, 1]$ and standard parameter $\mu = 255$, $\mu$-law compression is defined as:

$$F(x) = \operatorname{sgn}(x) \frac{\ln(1 + \mu \lvert x \rvert)}{\ln(1 + \mu)}$$

Its exact inverse (expansion) is:

$$F^{-1}(y) = \operatorname{sgn}(y) \frac{(1 + \mu)^{\lvert y \rvert} - 1}{\mu}, \qquad y \in [-1, 1]$$

### Discrete G.711 Form

In digital G.711 implementations, the continuous curve is approximated with a **piecewise-linear** 15-segment (chord) mapping that converts a signed 14-bit linear PCM sample into an 8-bit codeword:

- **Bit 7:** Sign bit (`1` for positive, `0` for negative in inverted G.711 format).
- **Bits 6–4:** 3-bit exponent (segment/chord index $0 \dots 7$).
- **Bits 3–0:** 4-bit mantissa (quantization step within the segment).
- All bits are inverted (1's complement) before transmission to increase bit-transition density on digital trunks.

## Properties and Trade-offs

- **Dynamic Range Gain:** Achieves an effective dynamic range equivalent to **~13.5–14 bits** ($\approx 33\text{ dB}$ improvement over uniform 8-bit linear PCM) at the expense of slightly lower peak SNR on loud signals.
- **Comparison with A-law:** $\mu$-law offers slightly higher dynamic range for very quiet signals, whereas A-law provides marginally better SNR at mid-to-high signal levels and avoids zero-codeword ambiguity.
- **Complexity:** $O(1)$ per sample using bit-scanning or a $65\text{ KB}$ / $256$-entry lookup table.

## C# Implementation (ITU-T G.711 $\mu$-law Codec)

The following C# implementation encodes signed 16-bit linear PCM samples to 8-bit G.711 $\mu$-law bytes and decodes them back to 16-bit linear PCM.

```csharp
using System;

namespace Algorithms.Compression;

public static class MuLawCodec
{
    private const int Bias = 0x84; // 132
    private const int Clip = 32635;

    public static byte EncodeSample(short pcm16)
    {
        int sign = (pcm16 >> 8) & 0x80;
        int sample = pcm16 < 0 ? -pcm16 : pcm16;
        if (sample > Clip)
            sample = Clip;

        sample += Bias;

        // Determine segment (exponent 0..7) from highest set bit in [7..14]
        int exponent = 7;
        for (int mask = 0x4000; (sample & mask) == 0 && exponent > 0; exponent--, mask >>= 1)
        {
        }

        int mantissa = (sample >> (exponent + 3)) & 0x0F;
        byte muLaw = (byte)(sign | (exponent << 4) | mantissa);
        return (byte)~muLaw;
    }

    public static short DecodeSample(byte muLawByte)
    {
        int muLaw = ~muLawByte;
        int sign = muLaw & 0x80;
        int exponent = (muLaw >> 4) & 0x07;
        int mantissa = muLaw & 0x0F;

        int sample = ((mantissa << 3) + Bias) << exponent;
        sample -= Bias;

        return (short)(sign != 0 ? -sample : sample);
    }

    public static byte[] EncodeBuffer(ReadOnlySpan<short> pcm)
    {
        var output = new byte[pcm.Length];
        for (int i = 0; i < pcm.Length; i++)
            output[i] = EncodeSample(pcm[i]);
        return output;
    }

    public static short[] DecodeBuffer(ReadOnlySpan<byte> muLaw)
    {
        var output = new short[muLaw.Length];
        for (int i = 0; i < muLaw.Length; i++)
            output[i] = DecodeSample(muLaw[i]);
        return output;
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
