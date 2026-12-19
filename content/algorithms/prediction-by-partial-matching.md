---
title: "Prediction by partial matching"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Prediction by partial matching (PPM) is an adaptive statistical data compression technique that predicts symbols using variable-order Markov contexts."
tags: ["Algorithms", "Compression"]
keywords: ["Prediction by partial matching", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/prediction-by-partial-matching.png"
    alt: "Prediction by partial matching algorithm thumbnail"
---

**Prediction by partial matching (PPM)** is an adaptive statistical data compression algorithm introduced by John Cleary and Ian Witten in 1984. PPM predicts the probability distribution of the next symbol $x_t$ using the $k$ preceding symbols (its **context**), then encodes the symbol with an **arithmetic coder** (or range coder).

A bounded model with maximum context length $n$ is denoted **PPM($n$)**, while **PPM\*** allows unbounded context lengths.

## How PPM Works

{{< algo-sim algo="prediction-by-partial-matching" family="compression" gif="../../algorithms/gifs/prediction-by-partial-matching.gif" alt="Step-by-step visualization of Prediction by partial matching" >}}

Given a maximum order $n$, PPM maintains frequency counts for contexts of length $k = n, n-1, \dots, 0$:

1. **Longest Context Lookup**: Start at order $k = n$ using the last $n$ symbols as the context.
2. **Symbol Prediction or Escape**:
   - If the target symbol $s$ has been seen in this context, encode $s$ using its estimated conditional probability $P(s \mid \text{context}_k)$ and stop.
   - Otherwise, emit a special **escape** symbol with probability $P(\text{esc} \mid \text{context}_k)$ and **back off** to order $k - 1$.
3. **Order $-1$ Fallback**: If no order $0 \dots n$ context has seen $s$, order $-1$ assigns a uniform probability $1 / \lvert\Sigma\rvert$ over all symbols in the alphabet $\Sigma$ (typically $1/256$ for bytes).
4. **Update & Exclusion**: Increment the frequency of $s$ in all visited contexts. With **exclusion**, symbols already present in higher-order contexts (that were ruled out by emitting an escape) are excluded from lower-order probability denominators, sharpening the distribution.

### The Zero-Frequency Problem

Estimating $P(\text{esc})$—how much probability mass to reserve for unseen symbols—strongly impacts compression. Common estimators for a context with total count $C$ and $d$ distinct observed symbols include:

| Method | $P(\text{esc})$ | $P(s)$ for count $c_s > 0$ |
| :--- | :--- | :--- |
| **PPMA** | $\frac{1}{C + 1}$ | $\frac{c_s}{C + 1}$ |
| **PPMB** | $\frac{d}{C}$ | $\frac{c_s - 1}{C}$ |
| **PPMC** | $\frac{d}{C + d}$ | $\frac{c_s}{C + d}$ |
| **PPMD** | $\frac{d / 2}{C}$ | $\frac{c_s - 0.5}{C}$ |

## Complexity and Trade-offs

- **Compression vs. Speed**: PPM achieves strong lossless compression on text (typically ~2.0–2.3 bits/char on mixed English text), outperforming LZ77/DEFLATE, at the cost of higher memory usage (context tries) and slower symmetric encode/decode speeds.
- **Practical Variants**: **PPMd** (Dmitry Shkarin's PPMII with information inheritance) is used in `.rar`, `.7z`, and `.zip` archives. PPM's context-modeling ideas also inspired **PAQ** context mixing and the **Dasher** predictive text-entry interface.

## C# Implementation

Below is a compact **PPMC** predictor and byte-level probability estimator demonstrating variable-order context lookup, escape backoff, and exclusion.

```csharp
using System;
using System.Collections.Generic;

public sealed class PpmModel
{
    private readonly int _maxOrder;
    private readonly Dictionary<string, Dictionary<byte, int>> _contexts = new();

    public PpmModel(int maxOrder = 3)
    {
        _maxOrder = maxOrder;
    }

    public (int orderUsed, double totalBits) EncodeEstimate(ReadOnlySpan<byte> data)
    {
        double bits = 0.0;
        int lastOrder = 0;

        for (int i = 0; i < data.Length; i++)
        {
            byte symbol = data[i];
            var excluded = new HashSet<byte>();
            bool encoded = false;

            int startOrder = Math.Min(_maxOrder, i);
            for (int order = startOrder; order >= 0; order--)
            {
                string key = MakeKey(data, i - order, order);
                if (!_contexts.TryGetValue(key, out var counts) || counts.Count == 0)
                    continue;

                int total = 0;
                int distinct = 0;
                foreach (var kv in counts)
                {
                    if (!excluded.Contains(kv.Key))
                    {
                        total += kv.Value;
                        distinct++;
                    }
                }

                if (total == 0)
                    continue;

                if (counts.TryGetValue(symbol, out int symCount) && !excluded.Contains(symbol))
                {
                    double p = (double)symCount / (total + distinct);
                    bits += -Math.Log2(p);
                    lastOrder = order;
                    encoded = true;
                    break;
                }
                else
                {
                    double pEsc = (double)distinct / (total + distinct);
                    bits += -Math.Log2(pEsc);
                    foreach (byte b in counts.Keys)
                        excluded.Add(b);
                }
            }

            if (!encoded)
            {
                int remainingAlphabet = Math.Max(1, 256 - excluded.Count);
                bits += Math.Log2(remainingAlphabet);
                lastOrder = -1;
            }

            UpdateContexts(data, i, symbol);
        }

        return (lastOrder, bits);
    }

    private void UpdateContexts(ReadOnlySpan<byte> data, int index, byte symbol)
    {
        int maxOrd = Math.Min(_maxOrder, index);
        for (int order = 0; order <= maxOrd; order++)
        {
            string key = MakeKey(data, index - order, order);
            if (!_contexts.TryGetValue(key, out var counts))
            {
                counts = new Dictionary<byte, int>();
                _contexts[key] = counts;
            }
            counts[symbol] = counts.GetValueOrDefault(symbol) + 1;
        }
    }

    private static string MakeKey(ReadOnlySpan<byte> data, int start, int length)
    {
        if (length == 0) return string.Empty;
        return Convert.ToHexString(data.Slice(start, length));
    }

    public static void Main()
    {
        byte[] sample = System.Text.Encoding.ASCII.GetBytes(
            "prediction by partial matching predicts symbols using partial context matching");
        var model = new PpmModel(maxOrder: 3);
        var (_, estimatedBits) = model.EncodeEstimate(sample);

        Console.WriteLine($"Input: {sample.Length * 8} bits -> PPM(3) entropy estimate: {estimatedBits:F1} bits " +
                          $"({estimatedBits / sample.Length:F2} bpc)");
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
