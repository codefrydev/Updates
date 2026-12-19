---
title: "FLAC"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Free Lossless Audio Codec (RFC 9639): lossless PCM audio compression using stereo decorrelation, linear prediction, and Rice coding."
tags: ["Algorithms", "Compression"]
keywords: ["FLAC", "Algorithms", "Compression", "Lossless audio", "Linear prediction", "Rice coding"]
cover:
    image: "algorithms/covers/flac.png"
    alt: "FLAC algorithm thumbnail"
---

**FLAC (Free Lossless Audio Codec)**, standardized in RFC 9639, is an open, royalty-free lossless compression format for linear pulse-code modulation (PCM) audio. It typically reduces CD-quality audio to 50–60% of its original size while guaranteeing bit-for-bit identical reconstruction on decode.

## Stream and Frame Structure

{{< algo-sim algo="flac" family="compression" gif="../../algorithms/gifs/flac.gif" alt="Step-by-step visualization of FLAC" >}}

A FLAC bitstream begins with the 4-byte magic signature `fLaC`, followed by metadata blocks (`STREAMINFO`, seek tables, Vorbis comments, cover art) and a sequence of independently decodable **frames**:

- **Frame header**: Starts with a sync code (`0xFFF8`–`0xFFF9`), followed by block size, sample rate, channel assignment, bit depth, and frame/sample index.
- **Subframes**: One subframe per audio channel.
- **Frame footer**: A 16-bit CRC (`CRC-16`) covering the entire frame for error detection.

Because each frame is independent, FLAC supports fast seeking and resilient streaming.

## Encoding Pipeline

For each block of PCM samples, the encoder applies three stages:

1. **Inter-channel decorrelation** (stereo):
   In addition to independent Left/Right coding, FLAC can transform $(L, R)$ into **Mid/Side** $(M, S)$, **Left/Side**, or **Right/Side** channels when the channels are correlated:
   $$
   M = \left\lfloor \frac{L + R}{2} \right\rfloor, \qquad S = L - R
   $$
   Reconstruction is exact in integer arithmetic: $R = M - \lfloor S / 2 \rfloor$ and $L = R + S$ (or equivalently $L = M + \lceil S / 2 \rceil$).

2. **Temporal prediction**:
   Each channel subframe models the signal $x[n]$ using one of four predictors:
   - *Constant*: All samples equal $c$.
   - *Verbatim*: Uncompressed samples (fallback when incompressible).
   - *Fixed polynomial* (orders $0$–$4$): Integer-coefficient predictors such as $\hat{x}[n] = 2x[n-1] - x[n-2]$ (order 2).
   - *Linear Predictive Coding (LPC)*: General order-$p$ predictor $\hat{x}[n] = \sum_{k=1}^{p} a_k x[n-k]$ with quantized coefficients.

3. **Residual entropy coding**:
   The prediction residual $e[n] = x[n] - \hat{x}[n]$ has small magnitude clustered around zero. FLAC folds signed residuals into unsigned integers ($0, 1, -1, 2, -2, \dots \mapsto 0, 1, 2, 3, 4, \dots$) and encodes them in partitions using **Rice coding** (Golomb coding with a power-of-two parameter $2^k$).

## Trade-offs and Applications

- **Asymmetric design**: Decoding is fast and requires minimal memory regardless of the encoder's compression preset (levels 0–8), because higher levels only spend more time searching for better LPC orders and stereo modes.
- **Domain-specific advantage**: General-purpose compressors like DEFLATE (`gzip`/`zip`) achieve only 10–20% reduction on PCM audio, whereas FLAC's linear prediction exploits waveform continuity to achieve 40–50% reduction.
- **Archival standard**: Recommended by libraries and national archives for lossless preservation and lossless transcoding.

## C# Implementation

The following C# implementation demonstrates FLAC's core lossless pipeline on stereo 16-bit PCM frames: Mid/Side decorrelation, fixed-order polynomial prediction (order 2), and Rice coding of residuals with exact round-trip verification.

```csharp
using System;
using System.Collections.Generic;
using System.Text;

public static class FlacCoreCodec
{
    public static (int[] Mid, int[] Side) ToMidSide(int[] left, int[] right)
    {
        int n = left.Length;
        int[] mid = new int[n];
        int[] side = new int[n];
        for (int i = 0; i < n; i++)
        {
            side[i] = left[i] - right[i];
            mid[i] = (left[i] + right[i]) >> 1; // Floor division by 2
        }
        return (mid, side);
    }

    public static (int[] Left, int[] Right) FromMidSide(int[] mid, int[] side)
    {
        int n = mid.Length;
        int[] left = new int[n];
        int[] right = new int[n];
        for (int i = 0; i < n; i++)
        {
            int s = side[i];
            int m = (mid[i] << 1) | (s & 1);
            left[i] = (m + s) >> 1;
            right[i] = (m - s) >> 1;
        }
        return (left, right);
    }

    public static int[] EncodeFixedOrder2Residuals(int[] samples)
    {
        int[] residuals = new int[samples.Length];
        for (int i = 0; i < samples.Length; i++)
        {
            int pred = i switch
            {
                0 => 0,
                1 => samples[0],
                _ => 2 * samples[i - 1] - samples[i - 2]
            };
            residuals[i] = samples[i] - pred;
        }
        return residuals;
    }

    public static int[] DecodeFixedOrder2Residuals(int[] residuals)
    {
        int[] samples = new int[residuals.Length];
        for (int i = 0; i < residuals.Length; i++)
        {
            int pred = i switch
            {
                0 => 0,
                1 => samples[0],
                _ => 2 * samples[i - 1] - samples[i - 2]
            };
            samples[i] = residuals[i] + pred;
        }
        return samples;
    }

    public static string RiceEncode(int[] residuals, int k)
    {
        var sb = new StringBuilder();
        int mask = (1 << k) - 1;
        foreach (int r in residuals)
        {
            uint u = r >= 0 ? (uint)(r << 1) : (uint)((-r << 1) - 1);
            uint q = u >> k;
            uint rem = u & (uint)mask;

            sb.Append('0', (int)q);
            sb.Append('1');
            if (k > 0) sb.Append(Convert.ToString(rem, 2).PadLeft(k, '0'));
        }
        return sb.ToString();
    }

    public static int[] RiceDecode(string bits, int count, int k)
    {
        int[] residuals = new int[count];
        int pos = 0;
        for (int i = 0; i < count; i++)
        {
            int q = 0;
            while (bits[pos++] == '0') q++;

            uint rem = 0;
            for (int b = 0; b < k; b++)
            {
                rem = (rem << 1) | (uint)(bits[pos++] - '0');
            }

            uint u = ((uint)q << k) | rem;
            residuals[i] = (u & 1) == 0 ? (int)(u >> 1) : -(int)((u + 1) >> 1);
        }
        return residuals;
    }

    public static void Main()
    {
        // Smooth correlated stereo sine-like wave
        int n = 64;
        int[] left = new int[n];
        int[] right = new int[n];
        for (int i = 0; i < n; i++)
        {
            left[i] = (int)(1000 * Math.Sin(i * 0.2));
            right[i] = (int)(950 * Math.Sin(i * 0.2) + 20 * Math.Cos(i * 0.1));
        }

        var (mid, side) = ToMidSide(left, right);
        int[] resMid = EncodeFixedOrder2Residuals(mid);
        int[] resSide = EncodeFixedOrder2Residuals(side);

        string bitsMid = RiceEncode(resMid, k: 4);
        string bitsSide = RiceEncode(resSide, k: 3);

        int[] decMid = DecodeFixedOrder2Residuals(RiceDecode(bitsMid, n, k: 4));
        int[] decSide = DecodeFixedOrder2Residuals(RiceDecode(bitsSide, n, k: 3));
        var (recL, recR) = FromMidSide(decMid, decSide);

        bool exact = left.AsSpan().SequenceEqual(recL) && right.AsSpan().SequenceEqual(recR);
        int rawBits = n * 2 * 16;
        int compressedBits = bitsMid.Length + bitsSide.Length;
        Console.WriteLine($"Raw: {rawBits} bits | Compressed: {compressedBits} bits | Exact match: {exact}");
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
