---
title: "Speex"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Speex is an open-source, patent-free speech codec based on Code Excited Linear Prediction (CELP), designed for VoIP and low-bitrate voice compression."
tags: ["Algorithms", "Compression"]
keywords: ["Speex", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/speex.png"
    alt: "Speex algorithm thumbnail"
---

**Speex** is an open-source, royalty-free audio compression format and speech codec developed by the Xiph.org Foundation for Voice over IP (VoIP) and file-based speech storage. It is designed to operate inside the Ogg container format (or directly over RTP) and has been superseded by Opus for modern applications.

Unlike cellular speech codecs that prioritize resilience to bit errors, Speex targets packet-switched networks (such as UDP/IP) where packets either arrive intact or are dropped entirely. To achieve high intelligibility at low bitrates, Speex uses **Code Excited Linear Prediction (CELP)**.

## How CELP in Speex Works

{{< algo-sim algo="speex" family="compression" gif="../../algorithms/gifs/speex.gif" alt="Step-by-step visualization of Speex" >}}

Human speech can be modeled as an excitation signal (vocal cord pulses or turbulent noise) passed through a time-varying vocal tract filter. Speex encodes short frames of audio (typically $20\text{ ms}$, with a look-ahead window for filter interpolation) through the following stages:

1. **Linear Predictive Coding (LPC) Analysis:** For each frame, the encoder computes autocorrelation coefficients from the windowed speech signal and solves the Yule–Walker equations via the Levinson–Durbin recursion to obtain an all-pole synthesis filter:
   $$H(z) = \frac{1}{1 - \sum_{i=1}^{p} a_i z^{-i}}$$
   where $p$ is the LPC order (typically $10$ for narrowband). Filter coefficients are converted to Line Spectral Pairs (LSP) for quantization stability.
2. **Pitch (Long-Term) Prediction:** Periodic voiced sounds (vowels) are modeled by searching a delay (pitch lag) and gain against past excitation samples (adaptive codebook).
3. **Fixed Codebook Search:** The remaining residual (unvoiced fricatives, transients) is matched against a structured algebraic codebook (ACELP-style) by minimizing perceptually weighted error.
4. **Perceptual Weighting & Post-Filtering:** The encoder shapes quantization noise into formant regions where human hearing masks it; the decoder applies an optional perceptual enhancement post-filter to improve subjective clarity.

## Modes and Properties

Speex supports three sampling rates and flexible rate control:

| Mode | Sampling Rate | Frame Size | Algorithmic Delay | Bitrate Range |
| :--- | :--- | :--- | :--- | :--- |
| Narrowband (NB) | $8\text{ kHz}$ | $20\text{ ms}$ ($160$ samples) | $30\text{ ms}$ | $2.15\text{–}24.6\text{ kbps}$ |
| Wideband (WB) | $16\text{ kHz}$ | $20\text{ ms}$ ($320$ samples) | $34\text{ ms}$ | $4\text{–}44.2\text{ kbps}$ |
| Ultra-wideband (UWB) | $32\text{ kHz}$ | $20\text{ ms}$ ($640$ samples) | $34\text{ ms}$ | $4\text{–}44.2\text{ kbps}$ |

### Key Features

- **Quality & Complexity:** Quality is parameterized from $0$ to $10$ (integer for CBR, float for VBR). Encoder search complexity ranges from $1$ to $10$, trading CPU time (roughly $5\times$ higher at $10$ vs. $1$) for $1\text{–}2\text{ dB}$ better SNR.
- **Rate Control (CBR / VBR / ABR):** Constant Bit-Rate (CBR) guarantees a fixed packet size; Variable Bit-Rate (VBR) allocates more bits to vowels/transients and fewer to fricatives; Average Bit-Rate (ABR) dynamically tunes VBR quality to hit a target average rate.
- **VAD, DTX, and CNG:** Voice Activity Detection identifies silence/background noise; Discontinuous Transmission (DTX) halts transmission during stationary noise, using $5$-bit comfort noise generation (CNG) frames in file mode.

## Trade-offs and Applications

- **Advantages:** Patent-free BSD license, embedded narrowband/wideband scalability in one bitstream, low algorithmic delay ($30\text{–}34\text{ ms}$), and built-in packet loss concealment (PLC).
- **Limitations:** Poor performance on music or non-speech audio compared to transform codecs; officially obsoleted by **Opus**, which combines SILK (speech) and CELT (music) with lower latency and better quality across all bitrates.

## C# Implementation

The following C# implementation demonstrates the core **LPC analysis and synthesis** pipeline used in CELP speech codecs like Speex: computing frame autocorrelation, solving for LPC filter coefficients via Levinson–Durbin recursion, extracting the residual excitation, and reconstructing the speech frame.

```csharp
using System;

public static class SpeexLpcCodec
{
    /// <summary>
    /// Computes LPC coefficients a[1..order] using the Levinson-Durbin recursion.
    /// Returns the prediction error energy.
    /// </summary>
    public static double ComputeLpc(ReadOnlySpan<double> frame, int order, double[] lpcCoeffs)
    {
        int n = frame.Length;
        var r = new double[order + 1];

        for (int lag = 0; lag <= order; lag++)
        {
            double sum = 0.0;
            for (int i = 0; i < n - lag; i++)
            {
                sum += frame[i] * frame[i + lag];
            }
            r[lag] = sum;
        }

        if (r[0] <= 1e-12)
        {
            Array.Clear(lpcCoeffs, 0, lpcCoeffs.Length);
            return 0.0;
        }

        var a = new double[order + 1];
        var aPrev = new double[order + 1];
        double error = r[0];

        for (int i = 1; i <= order; i++)
        {
            double acc = r[i];
            for (int j = 1; j < i; j++)
            {
                acc -= aPrev[j] * r[i - j];
            }

            double k = acc / error;
            a[i] = k;

            for (int j = 1; j < i; j++)
            {
                a[j] = aPrev[j] - k * aPrev[i - j];
            }

            error *= 1.0 - k * k;
            Array.Copy(a, aPrev, i + 1);
        }

        for (int i = 1; i <= order; i++)
        {
            lpcCoeffs[i - 1] = a[i];
        }

        return error;
    }

    /// <summary>
    /// Analysis filter: computes the residual excitation e[n] = s[n] - sum(a_i * s[n - i]).
    /// </summary>
    public static double[] EncodeResidual(ReadOnlySpan<double> frame, ReadOnlySpan<double> lpcCoeffs)
    {
        int n = frame.Length;
        int order = lpcCoeffs.Length;
        var residual = new double[n];

        for (int i = 0; i < n; i++)
        {
            double pred = 0.0;
            for (int j = 0; j < order && i - j - 1 >= 0; j++)
            {
                pred += lpcCoeffs[j] * frame[i - j - 1];
            }
            residual[i] = frame[i] - pred;
        }

        return residual;
    }

    /// <summary>
    /// Synthesis filter: reconstructs speech s[n] = e[n] + sum(a_i * s[n - i]).
    /// </summary>
    public static double[] DecodeFrame(ReadOnlySpan<double> residual, ReadOnlySpan<double> lpcCoeffs)
    {
        int n = residual.Length;
        int order = lpcCoeffs.Length;
        var output = new double[n];

        for (int i = 0; i < n; i++)
        {
            double pred = 0.0;
            for (int j = 0; j < order && i - j - 1 >= 0; j++)
            {
                pred += lpcCoeffs[j] * output[i - j - 1];
            }
            output[i] = residual[i] + pred;
        }

        return output;
    }

    public static void Main()
    {
        // Synthetic voiced speech frame (160 samples = 20 ms at 8 kHz)
        const int frameSize = 160;
        const int lpcOrder = 10;
        var frame = new double[frameSize];

        for (int i = 0; i < frameSize; i++)
        {
            double t = i / 8000.0;
            frame[i] = Math.Sin(2 * Math.PI * 180 * t) + 0.4 * Math.Sin(2 * Math.PI * 540 * t);
        }

        var lpc = new double[lpcOrder];
        double errEnergy = ComputeLpc(frame, lpcOrder, lpc);
        double[] residual = EncodeResidual(frame, lpc);
        double[] reconstructed = DecodeFrame(residual, lpc);

        double maxError = 0.0;
        for (int i = 0; i < frameSize; i++)
        {
            maxError = Math.Max(maxError, Math.Abs(frame[i] - reconstructed[i]));
        }

        Console.WriteLine($"Prediction error energy: {errEnergy:F6}");
        Console.WriteLine($"Max reconstruction error: {maxError:E2}");
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
