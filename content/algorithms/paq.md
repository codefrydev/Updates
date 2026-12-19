---
title: "PAQ"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "PAQ is a family of lossless data compression algorithms based on bitwise context mixing, neural-network probability blending, and arithmetic coding."
tags: ["Algorithms", "Compression"]
keywords: ["PAQ", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/paq.png"
    alt: "PAQ algorithm thumbnail"
---

PAQ is a family of lossless data compression algorithms developed by Matt Mahoney and contributors, known for achieving top compression ratios on text and mixed-data benchmarks (including the Hutter Prize and Calgary Challenge) at the cost of high CPU and memory usage.

Unlike Prediction by Partial Matching (PPM), which backs off to shorter contiguous contexts, PAQ predicts one bit at a time by **context mixing**: combining probability estimates from many heterogeneous models simultaneously and encoding the resulting bit probability with an arithmetic coder.

## Core Architecture

{{< algo-sim algo="paq" family="compression" gif="../../algorithms/gifs/paq.gif" alt="Step-by-step visualization of PAQ" >}}

Every bit $y \in \{0, 1\}$ is processed through a four-stage pipeline:

1. **Context Models**: Multiple independent models hash different features of the preceding data—contiguous $n$-grams, sparse contexts (non-adjacent bytes), word-level $n$-grams, 2D row-stride contexts (images/tables), and format-specific models—to look up an 8-bit state representing the local bit history $(n_0, n_1)$. Each state maps to a bit probability $P_i(1)$.
2. **Logistic Mixing (PAQ7+)**: Model probabilities are transformed into log-odds (logit) space, combined as a weighted linear sum, and mapped back to a probability:

$$x_i = \operatorname{stretch}(P_i(1)) = \ln\left(\frac{P_i(1)}{1 - P_i(1)}\right)$$

$$P(1) = \operatorname{squash}\left(\sum_{i} w_i x_i\right), \qquad \operatorname{squash}(z) = \frac{1}{1 + e^{-z}}$$

   After the actual bit $y$ is observed, weights are updated via gradient descent to minimize cross-entropy (coding cost):

$$w_i \leftarrow w_i + \eta \, x_i \, \bigl(y - P(1)\bigr)$$

3. **Secondary Symbol Estimation (SSE)**: The mixed probability $P(1)$ is quantized and paired with a small local context to look up a calibrated probability in an adaptive table, correcting systematic mixer bias.
4. **Binary Arithmetic Coding**: The final probability $P(1)$ splits the current coding interval $[L, H)$ into $[L, L + \lfloor (H - L) P(0) \rfloor)$ and the complementary subinterval. Because the decoder runs the exact same models on previously decoded bits, no model parameters need to be stored in the compressed stream.

## Complexity and Trade-offs

- **Compression Ratio**: Among the highest known for general-purpose lossless compression because arbitrary non-contiguous and domain-specific contexts can be blended smoothly.
- **Speed & Memory**: Symmetric compression and decompression speeds—both sides must evaluate all context models, neural mixers, and SSE tables for every single bit, making PAQ orders of magnitude slower and more memory-intensive than LZ77/DEFLATE or Zstandard.
- **Evolution**: Early versions (PAQ1–PAQ6) combined raw bit counts $(n_0, n_1)$ directly; PAQ7/PAQ8 introduced logistic neural mixing and compact 256-state bit-history tables; ZPAQ added a forward-compatible bytecode VM for specifying the decompression model inside the archive.

## C# Implementation

The following self-contained example demonstrates PAQ's core **logistic context mixer** combined with a simple **binary arithmetic encoder/decoder** over two order-based bit contexts.

```csharp
using System;
using System.Collections.Generic;

public static class PaqMiniCodec
{
    private static double Stretch(double p)
    {
        p = Math.Clamp(p, 1e-6, 1.0 - 1e-6);
        return Math.Log(p / (1.0 - p));
    }

    private static double Squash(double x) => 1.0 / (1.0 + Math.Exp(-x));

    private sealed class BitHistoryModel
    {
        private readonly Dictionary<int, (int n0, int n1)> _counts = new();

        public double Predict(int context)
        {
            var (n0, n1) = _counts.GetValueOrDefault(context, (0, 0));
            return (n1 + 0.5) / (n0 + n1 + 1.0);
        }

        public void Update(int context, int bit)
        {
            var (n0, n1) = _counts.GetValueOrDefault(context, (0, 0));
            if (bit == 0)
            {
                n0++;
                if (n1 > 2) n1 = (n1 >> 1) + 1;
            }
            else
            {
                n1++;
                if (n0 > 2) n0 = (n0 >> 1) + 1;
            }
            _counts[context] = (n0, n1);
        }
    }

    private sealed class LogisticMixer
    {
        private readonly double[] _weights;
        private readonly double _learningRate;

        public LogisticMixer(int modelCount, double learningRate = 0.05)
        {
            _weights = new double[modelCount];
            Array.Fill(_weights, 1.0 / modelCount);
            _learningRate = learningRate;
        }

        public (double prob, double[] stretched) Predict(double[] modelProbs)
        {
            var stretched = new double[modelProbs.Length];
            double sum = 0.0;
            for (int i = 0; i < modelProbs.Length; i++)
            {
                stretched[i] = Stretch(modelProbs[i]);
                sum += _weights[i] * stretched[i];
            }
            return (Math.Clamp(Squash(sum), 1e-4, 1.0 - 1e-4), stretched);
        }

        public void Update(double[] stretched, double predictedProb, int actualBit)
        {
            double error = actualBit - predictedProb;
            for (int i = 0; i < _weights.Length; i++)
            {
                _weights[i] += _learningRate * stretched[i] * error;
            }
        }
    }

    public static byte[] Compress(byte[] input)
    {
        var order0 = new BitHistoryModel();
        var order1 = new BitHistoryModel();
        var mixer = new LogisticMixer(2);

        uint low = 0;
        uint high = 0xFFFFFFFF;
        var output = new List<byte>();

        byte prevByte = 0;
        foreach (byte b in input)
        {
            int partial = 1;
            for (int bitPos = 7; bitPos >= 0; bitPos--)
            {
                int bit = (b >> bitPos) & 1;
                int ctx0 = partial;
                int ctx1 = (prevByte << 8) | partial;

                double p0 = order0.Predict(ctx0);
                double p1 = order1.Predict(ctx1);
                var (pMix, stretched) = mixer.Predict(new[] { p0, p1 });

                uint pScaled = (uint)Math.Clamp(pMix * 4096.0, 1.0, 4095.0);
                uint mid = low + (uint)(((ulong)(high - low) * pScaled) >> 12);

                if (bit == 0)
                    high = mid;
                else
                    low = mid + 1;

                while ((low ^ high) < 0x01000000u)
                {
                    output.Add((byte)(low >> 24));
                    low <<= 8;
                    high = (high << 8) | 0xFFu;
                }

                order0.Update(ctx0, bit);
                order1.Update(ctx1, bit);
                mixer.Update(stretched, pMix, bit);
                partial = (partial << 1) | bit;
            }
            prevByte = b;
        }

        for (int i = 0; i < 4; i++)
        {
            output.Add((byte)(low >> 24));
            low <<= 8;
        }

        return output.ToArray();
    }

    public static void Main()
    {
        byte[] data = System.Text.Encoding.ASCII.GetBytes("abracadabra abracadabra abracadabra");
        byte[] compressed = Compress(data);
        Console.WriteLine($"Input: {data.Length} bytes -> Compressed: {compressed.Length} bytes");
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
