---
title: "Context-adaptive binary arithmetic coding"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Context-adaptive binary arithmetic coding (CABAC) is a lossless entropy coding algorithm used in H.264/AVC, HEVC, and VVC video compression."
tags: ["Algorithms", "Compression"]
keywords: ["Context-adaptive binary arithmetic coding", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/context-adaptive-binary-arithmetic-coding.png"
    alt: "Context-adaptive binary arithmetic coding algorithm thumbnail"
---

**Context-adaptive binary arithmetic coding (CABAC)** is a lossless entropy coding algorithm standardized in H.264/AVC, HEVC (H.265), and VVC (H.266) video codecs. It achieves roughly 9–14% better bitrate compression than Huffman-based Context-Adaptive Variable-Length Coding (CAVLC) by combining three ideas: binarization of syntax elements, adaptive context-based probability modeling, and multiplication-free binary arithmetic coding.

## Encoding Pipeline

{{< algo-sim algo="context-adaptive-binary-arithmetic-coding" family="compression" gif="../../algorithms/gifs/context-adaptive-binary-arithmetic-coding.gif" alt="Step-by-step visualization of Context-adaptive binary arithmetic coding" >}}

CABAC processes each syntax element (such as a quantized transform coefficient or motion vector difference) in three stages:

### 1. Binarization

Arithmetic coding is restricted to binary symbols (`0` and `1`), called **bins**. Non-binary syntax elements are first mapped to a prefix-free binary string using schemes such as:

- **Unary / Truncated Unary** codes for small integers.
- **Exp-Golomb** codes for large magnitudes (e.g., motion vector differences).
- **Fixed-Length** codes for uniform syntax flags.

### 2. Context Modeling

For each bin position, CABAC selects a **context model** based on the syntax element type, the bin index, and previously coded neighboring elements (for example, the $L_1$ norm of adjacent motion vector differences).

Each context model stores two pieces of state:
- **MPS:** The Most Probable Symbol (`0` or `1`).
- **State index $\sigma \in \{0, \dots, 63\}$:** A quantized index representing the probability $p_{\text{LPS}}$ of the Least Probable Symbol (LPS).

After coding a bin, the context model adapts immediately via a state-transition table: observing MPS increments $\sigma$ (making $p_{\text{LPS}}$ smaller), whereas observing LPS decrements $\sigma$ (or flips MPS if $\sigma = 0$).

### 3. Multiplication-Free Binary Arithmetic Coding

Instead of multiplying the current interval range $R$ by $p_{\text{LPS}}$, CABAC quantizes the upper bits of $R$ into 4 buckets and looks up $R_{\text{LPS}}$ in a precomputed $64 \times 4$ table:

$$
R_{\text{LPS}} = \text{RangeTabLPS}[\sigma][(R \gg 6) \mathbin{\&} 3], \qquad R_{\text{MPS}} = R - R_{\text{LPS}}
$$

- If the bin equals **MPS**, the lower bound $L$ stays unchanged and $R \leftarrow R_{\text{MPS}}$.
- If the bin equals **LPS**, $L \leftarrow L + R_{\text{MPS}}$ and $R \leftarrow R_{\text{LPS}}$.

Whenever $R < 256$, both $L$ and $R$ are doubled (**renormalization**) and resolved bits are emitted to the output bitstream. Uniformly distributed bins (such as sign bits) use a **bypass mode** that halves the interval with a simple shift, skipping context updates.

## Complexity and Trade-offs

- **Compression Efficiency:** Achieves near-entropy coding rates because fractional bit costs per bin are accumulated across symbols and probabilities adapt rapidly to local video statistics.
- **Sequential Bottleneck:** Each bin depends on the previous bin's updated interval $(L, R)$ and context state, making CABAC inherently sequential and harder to parallelize than CAVLC. Codecs mitigate this via slice-level or wavefront parallel processing.
- **Hardware Friendliness:** Replacing multiplications with small lookup tables and bit shifts keeps the core arithmetic engine fast in ASICs and CPUs.

## C# Implementation

The following C# implementation illustrates the core CABAC M-coder engine: context state updates, lookup-table range subdivision without multiplication, renormalization with carry handling, and bypass coding.

```csharp
using System;
using System.Collections.Generic;

public sealed class CabacEncoder
{
    // Simplified 8-state LPS probability table (quantized to 4 range buckets)
    private static readonly int[,] RangeTabLps =
    {
        { 128, 176, 208, 240 },
        { 100, 138, 164, 190 },
        {  78, 108, 128, 148 },
        {  60,  84, 100, 116 },
        {  46,  64,  76,  88 },
        {  34,  48,  58,  66 },
        {  24,  34,  40,  46 },
        {  16,  22,  26,  30 }
    };

    public struct ContextModel
    {
        public int State; // 0..7
        public int Mps;   // 0 or 1
    }

    private int _low;
    private int _range = 510;
    private int _outstandingBits;
    private bool _firstBit = true;
    private readonly List<int> _bits = new();

    public void EncodeBin(int bin, ref ContextModel ctx)
    {
        int qRangeIdx = (_range >> 6) & 3;
        int rLps = RangeTabLps[ctx.State, qRangeIdx];
        _range -= rLps;

        if (bin == ctx.Mps)
        {
            if (ctx.State < 7) ctx.State++;
        }
        else
        {
            _low += _range;
            _range = rLps;
            if (ctx.State == 0)
                ctx.Mps ^= 1;
            else
                ctx.State--;
        }

        Renormalize();
    }

    public void EncodeBypass(int bin)
    {
        _low <<= 1;
        if (bin != 0) _low += _range;

        if (_low >= 1024)
        {
            PutBit(1);
            _low -= 1024;
        }
        else if (_low < 512)
        {
            PutBit(0);
        }
        else
        {
            _low -= 512;
            _outstandingBits++;
        }
    }

    public byte[] Flush()
    {
        _range -= 2;
        _low += _range;
        _range = 2;
        Renormalize();
        PutBit((_low >> 9) & 1);
        _bits.Add((_low >> 8) & 1);

        // Pack bits into bytes
        int byteCount = (_bits.Count + 7) / 8;
        var output = new byte[byteCount];
        for (int i = 0; i < _bits.Count; i++)
            if (_bits[i] != 0)
                output[i >> 3] |= (byte)(1 << (7 - (i & 7)));
        return output;
    }

    private void Renormalize()
    {
        while (_range < 256)
        {
            if (_low < 256)
            {
                PutBit(0);
            }
            else if (_low >= 512)
            {
                PutBit(1);
                _low -= 512;
            }
            else
            {
                _low -= 256;
                _outstandingBits++;
            }
            _range <<= 1;
            _low <<= 1;
        }
    }

    private void PutBit(int bit)
    {
        if (!_firstBit)
            _bits.Add(bit);
        else
            _firstBit = false;

        while (_outstandingBits > 0)
        {
            _bits.Add(bit ^ 1);
            _outstandingBits--;
        }
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
