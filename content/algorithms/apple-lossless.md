---
title: "Apple Lossless"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Apple Lossless (ALAC) is a lossless audio coding format that combines channel decorrelation, integer linear prediction, and adaptive Golomb–Rice entropy coding."
tags: ["Algorithms", "Compression"]
keywords: ["Apple Lossless", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/apple-lossless.png"
    alt: "Apple Lossless algorithm thumbnail"
---

**Apple Lossless Audio Codec (ALAC)**—also known as **Apple Lossless**—is a lossless digital audio compression format developed by Apple in 2004 and open-sourced under the Apache 2.0 license in 2011. Typically stored inside MP4 (`.m4a`) or Core Audio Format (`.caf`) containers, ALAC compresses PCM audio to roughly $40\%$–$60\%$ of its original size while reconstructing the exact bit-for-bit waveform upon decoding.

## Algorithmic Pipeline

{{< algo-sim algo="apple-lossless" family="compression" gif="../../algorithms/gifs/apple-lossless.gif" alt="Step-by-step visualization of Apple Lossless" >}}

Like FLAC and other modern lossless audio codecs, ALAC does not discard perceptual frequencies (unlike lossy AAC or MP3). Instead, it removes statistical redundancy in three stages:

### 1. Channel Decorrelation

For stereo audio $(L, R)$, left and right channels are usually strongly correlated. ALAC transforms them into a mid/difference representation using an integer mixing factor $m$:

$$
R' = L - R, \qquad L' = L - \left\lfloor \frac{m \cdot R'}{2^w} \right\rfloor
$$

When $m = 0$, the channels are coded independently; when $m > 0$, correlated energy is concentrated into $L'$ while $R'$ shrinks toward zero.

### 2. Integer Linear Prediction

Each channel is divided into frames (typically $4096$ samples). A $p$-th order finite impulse response (FIR) predictor estimates sample $x[n]$ from its $p$ predecessors using integer coefficients $a_1, \dots, a_p$ and a right-shift $s$:

$$
\hat{x}[n] = \left\lfloor \frac{\sum_{k=1}^{p} a_k\, x[n - k]}{2^s} \right\rfloor, \qquad e[n] = x[n] - \hat{x}[n]
$$

ALAC adapts the predictor coefficients on the fly using a sign-based LMS update on the prediction residual $e[n]$, keeping residuals small and centered around zero.

### 3. Adaptive Golomb–Rice Coding

Signed residuals $e[n]$ are mapped to non-negative integers via **ZigZag encoding**:

$$
z(e) = \begin{cases}
2e & \text{if } e \ge 0 \cr
-2e - 1 & \text{if } e < 0
\end{cases}
$$

Each non-negative integer $z$ is split using a Rice parameter $k$ into a quotient $q = \lfloor z / 2^k \rfloor$ (written in unary) and a remainder $r = z \bmod 2^k$ (written in $k$-bit binary). The parameter $k$ adapts after each sample based on a running average of recent residuals.

## Specifications and Trade-offs

- **Audio support**: Up to $8$ channels, bit depths of $16$, $20$, $24$, and $32$ bits, and sample rates up to $384\text{ kHz}$.
- **Complexity**: Encoding and decoding run in $O(N \cdot p)$ time for $N$ samples and predictor order $p$, with $O(p)$ working memory per frame.
- **Trade-offs vs. FLAC**:
  - ALAC's adaptive prediction and MP4 container integration make it native to Apple ecosystems (iOS, macOS, AirPlay).
  - ALAC typically requires more CPU cycles to decode than FLAC and lacks built-in per-frame CRC or stream-level MD5 checksums in the codec bitstream.

## C# Implementation

The following C# implementation demonstrates the core lossless audio compression pipeline used by ALAC-style codecs: integer linear prediction, ZigZag residual mapping, and Golomb–Rice bit-level encoding/decoding.

```csharp
using System;
using System.Collections.Generic;

public static class LosslessAudioCodec
{
    public static byte[] Encode(short[] samples, int riceK = 4)
    {
        var bits = new List<int>();

        // Store sample count (4 bytes) and Rice parameter (1 byte)
        byte[] header = new byte[5];
        BitConverter.TryWriteBytes(header.AsSpan(0, 4), samples.Length);
        header[4] = (byte)riceK;

        int prev = 0;
        foreach (short sample in samples)
        {
            // Order-1 linear prediction: x_hat[n] = x[n - 1]
            int residual = sample - prev;
            prev = sample;

            uint zz = ZigZagEncode(residual);
            WriteGolombRice(bits, zz, riceK);
        }

        int payloadBytes = (bits.Count + 7) / 8;
        byte[] output = new byte[header.Length + payloadBytes];
        Array.Copy(header, output, header.Length);

        for (int i = 0; i < bits.Count; i++)
        {
            if (bits[i] == 1)
                output[header.Length + (i / 8)] |= (byte)(1 << (7 - (i % 8)));
        }

        return output;
    }

    public static short[] Decode(ReadOnlySpan<byte> encoded)
    {
        if (encoded.Length < 5)
            throw new ArgumentException("Invalid encoded stream.", nameof(encoded));

        int count = BitConverter.ToInt32(encoded.Slice(0, 4));
        int riceK = encoded[4];
        var samples = new short[count];

        int bitPos = 0;
        int totalBits = (encoded.Length - 5) * 8;

        int ReadBit()
        {
            if (bitPos >= totalBits)
                throw new InvalidOperationException("Unexpected end of stream.");
            int b = encoded[5 + (bitPos / 8)];
            int bit = (b >> (7 - (bitPos % 8))) & 1;
            bitPos++;
            return bit;
        }

        int prev = 0;
        for (int i = 0; i < count; i++)
        {
            uint zz = ReadGolombRice(ReadBit, riceK);
            int residual = ZigZagDecode(zz);
            int reconstructed = prev + residual;
            samples[i] = (short)reconstructed;
            prev = reconstructed;
        }

        return samples;
    }

    private static uint ZigZagEncode(int value) =>
        (uint)((value << 1) ^ (value >> 31));

    private static int ZigZagDecode(uint value) =>
        (int)((value >> 1) ^ -(int)(value & 1));

    private static void WriteGolombRice(List<int> bits, uint value, int k)
    {
        uint q = value >> k;
        uint r = value & ((1u << k) - 1);

        // Unary quotient: q ones followed by a 0 stop bit
        for (uint i = 0; i < q; i++) bits.Add(1);
        bits.Add(0);

        // Binary remainder: k bits MSB-first
        for (int i = k - 1; i >= 0; i--)
            bits.Add((int)((r >> i) & 1));
    }

    private static uint ReadGolombRice(Func<int> readBit, int k)
    {
        uint q = 0;
        while (readBit() == 1) q++;

        uint r = 0;
        for (int i = 0; i < k; i++)
            r = (r << 1) | (uint)readBit();

        return (q << k) | r;
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
