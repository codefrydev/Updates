---
title: "Monkey's Audio"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Monkey's Audio (.ape) is a lossless audio compression algorithm and file format using stereo decorrelation, adaptive linear prediction, and range coding."
tags: ["Algorithms", "Compression"]
keywords: ["Monkey's Audio", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/monkeys-audio.png"
    alt: "Monkey's Audio algorithm thumbnail"
---

**Monkey's Audio** (`.ape`) is a lossless audio compression algorithm and file format designed to compress pulse-code modulated (PCM) audio to roughly half its original size without discarding any sample data. Since version 10.18 (2023), the reference implementation has been licensed under the 3-Clause BSD License.

## How Monkey's Audio Works

{{< algo-sim algo="monkeys-audio" family="compression" gif="../../algorithms/gifs/monkeys-audio.gif" alt="Step-by-step visualization of Monkey's Audio" >}}

Monkey's Audio achieves high compression ratios by stacking decorrelation, adaptive filtering, and entropy coding:

1. **Stereo Mid–Side Decorrelation:** Left ($L$) and right ($R$) channels are reversibly transformed into a mid/average channel $X$ and a side/difference channel $Y$:

$$Y = L - R, \qquad X = R + \left\lfloor \frac{Y}{2} \right\rfloor$$

2. **Fixed and Adaptive Linear Prediction:** Each channel passes through a fixed first-order predictor followed by cascaded adaptive offset filters (and, at higher compression levels, neural-network-style adaptive predictors with windows up to $1024$ samples). The encoder predicts each sample $\hat{x}[n]$ from recent history and computes the residual $e[n] = x[n] - \hat{x}[n]$.
3. **Range Coding:** The small integer residuals are compressed using an adaptive **range coder** (an integer arithmetic coder), which packs fractional-bit probabilities more tightly than Huffman or fixed Rice coding.
4. **Integrity Verification:** Frames include a truncated CRC-32 checksum for locating corruption, and the file header stores an MD5 hash of the uncompressed audio stream.

## Properties and Trade-offs

- **Compression Ratio:** Typically achieves **~50%** of raw PCM size (often slightly smaller than FLAC or ALAC on complex music).
- **Symmetric Decoding Cost:** Unlike FLAC—where encoding effort barely affects decoding speed—Monkey's Audio's deep adaptive filters must be executed symmetrically by the decoder. High compression modes (`Extra High` / `Insane`) can strain low-power embedded players.
- **Error Resilience:** Supports error detection via frame CRCs and file MD5, though not forward error correction.

## C# Implementation (Adaptive Integer Audio Predictor)

The following C# implementation demonstrates the core lossless pipeline of Monkey's Audio: reversible stereo mid–side decorrelation paired with an adaptive sign-LMS integer linear predictor for exact round-trip reconstruction.

```csharp
using System;

namespace Algorithms.Compression;

public static class MonkeysAudioStylePredictor
{
    /// <summary>
    /// Transforms stereo PCM into decorrelated residuals using mid-side lifting
    /// and a 4-tap adaptive sign-LMS integer predictor.
    /// </summary>
    public static int[] EncodeStereoResiduals(ReadOnlySpan<short> interleavedStereo)
    {
        if (interleavedStereo.Length % 2 != 0)
            throw new ArgumentException("Stereo input must contain pairs of samples.");

        int frames = interleavedStereo.Length / 2;
        var residuals = new int[frames * 2];

        var midFilter = new AdaptiveIntPredictor(order: 4);
        var sideFilter = new AdaptiveIntPredictor(order: 4);

        for (int i = 0; i < frames; i++)
        {
            int left = interleavedStereo[2 * i];
            int right = interleavedStereo[2 * i + 1];

            int side = left - right;
            int mid = right + (side >> 1);

            residuals[2 * i] = midFilter.EncodeSample(mid);
            residuals[2 * i + 1] = sideFilter.EncodeSample(side);
        }

        return residuals;
    }

    public static short[] DecodeStereoResiduals(ReadOnlySpan<int> residuals)
    {
        if (residuals.Length % 2 != 0)
            throw new ArgumentException("Residual buffer must contain pairs of samples.");

        int frames = residuals.Length / 2;
        var pcm = new short[frames * 2];

        var midFilter = new AdaptiveIntPredictor(order: 4);
        var sideFilter = new AdaptiveIntPredictor(order: 4);

        for (int i = 0; i < frames; i++)
        {
            int mid = midFilter.DecodeSample(residuals[2 * i]);
            int side = sideFilter.DecodeSample(residuals[2 * i + 1]);

            int right = mid - (side >> 1);
            int left = right + side;

            pcm[2 * i] = (short)left;
            pcm[2 * i + 1] = (short)right;
        }

        return pcm;
    }

    private sealed class AdaptiveIntPredictor(int order)
    {
        private readonly int[] _history = new int[order];
        private readonly int[] _weights = new int[order];

        public int EncodeSample(int sample)
        {
            int pred = Predict();
            int residual = sample - pred;
            Update(sample, residual);
            return residual;
        }

        public int DecodeSample(int residual)
        {
            int pred = Predict();
            int sample = pred + residual;
            Update(sample, residual);
            return sample;
        }

        private int Predict()
        {
            long dot = 0;
            for (int k = 0; k < _history.Length; k++)
                dot += (long)_history[k] * _weights[k];
            return (int)(dot >> 10);
        }

        private void Update(int sample, int residual)
        {
            int step = Math.Sign(residual);
            for (int k = _history.Length - 1; k >= 0; k--)
            {
                _weights[k] += step * Math.Sign(_history[k]);
                _history[k] = k == 0 ? sample : _history[k - 1];
            }
        }
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
