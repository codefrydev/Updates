---
title: "Arithmetic coding"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Arithmetic coding is an entropy coding method that encodes an entire message as a single subinterval of [0, 1), approaching the Shannon entropy limit."
tags: ["Algorithms", "Compression"]
keywords: ["Arithmetic coding", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/arithmetic-coding.png"
    alt: "Arithmetic coding algorithm thumbnail"
---

**Arithmetic coding** is a lossless entropy coding technique that represents an entire sequence of symbols as a single fractional number in the interval $[0, 1)$, rather than assigning a separate integer-length codeword to each symbol as Huffman coding does. By subdividing the interval in proportion to symbol probabilities, arithmetic coding approaches the theoretical Shannon entropy limit:

$$
H(X) = -\sum_{i} p_i \log_2 p_i \quad \text{bits/symbol}
$$

even when symbol probabilities are highly skewed or are not powers of $2$.

## How It Works

{{< algo-sim algo="arithmetic-coding" family="compression" gif="../../algorithms/gifs/arithmetic-coding.gif" alt="Step-by-step visualization of Arithmetic coding" >}}

Starting with the unit interval $[\text{low}, \text{high}) = [0, 1)$, each symbol narrows the active interval to a subinterval proportional to its probability. Given a cumulative probability distribution where symbol $s$ occupies $[C_s, C_s + P_s)$:

$$
\text{width} = \text{high} - \text{low}, \qquad
\text{low}' = \text{low} + \text{width} \cdot C_s, \qquad
\text{high}' = \text{low} + \text{width} \cdot (C_s + P_s)
$$

After all symbols are processed, any binary fraction inside the final $[\text{low}, \text{high})$ uniquely identifies the entire input sequence.

### Finite-Precision Integer Renormalization

Real-world implementations avoid arbitrary-precision floats by using fixed-width integers (e.g., $31$-bit unsigned intervals $[0, \text{Top}]$ where $\text{Top} = 2^{31} - 1$) with integer cumulative frequencies summing to $T$:

$$
\text{range} = \text{high} - \text{low} + 1
$$

$$
\text{high}' = \text{low} + \left\lfloor \frac{\text{range} \cdot (C_s + f_s)}{T} \right\rfloor - 1, \qquad
\text{low}' = \text{low} + \left\lfloor \frac{\text{range} \cdot C_s}{T} \right\rfloor
$$

To prevent precision loss as the interval shrinks, **renormalization** shifts bits out whenever the leading bits of $\text{low}$ and $\text{high}$ match (or straddle the midpoint):

1. **E1 ($\text{high} < \text{Half}$)**: Both bounds are in the lower half; emit `0` (plus any pending `1`s) and double both bounds.
2. **E2 ($\text{low} \ge \text{Half}$)**: Both bounds are in the upper half; emit `1` (plus any pending `0`s), subtract $\text{Half}$, and double both bounds.
3. **E3 ($\text{low} \ge \text{Quarter}$ and $\text{high} < \frac{3}{4}\text{Top}$)**: The interval straddles $\text{Half}$; increment a `pending` counter, subtract $\text{Quarter}$, and double both bounds without emitting a bit yet.

## Complexity and Trade-offs

- **Time complexity**: $O(n)$ arithmetic steps for $n$ symbols (with $O(1)$ or $O(\log |\Sigma|)$ cumulative frequency lookup).
- **Space complexity**: $O(|\Sigma|)$ for the frequency table; $O(1)$ state for the coder itself.
- **Arithmetic vs. Huffman coding**:
  - Huffman coding assigns at least $1$ bit per symbol, which wastes bandwidth on skewed binary streams (e.g., $p = 0.95$ has entropy $0.286$ bits/symbol, whereas unblocked Huffman uses $1$ bit/symbol). Arithmetic coding achieves $\approx 0.286$ bits/symbol directly.
  - Arithmetic coding cleanly decouples the **statistical model** (static, adaptive, or context-based as in CABAC) from the **bitstream coder**.
  - Trade-off: Arithmetic coding requires integer multiplications/divisions per symbol, making it slower than table-driven Huffman or Asymmetric Numeral Systems (ANS).

## C# Implementation

The following self-contained C# implementation provides a 31-bit integer arithmetic encoder and decoder with E1/E2/E3 renormalization using a static frequency model built from the input.

```csharp
using System;
using System.Collections.Generic;

public static class ArithmeticCodec
{
    private const int StateBits = 31;
    private const uint TopValue = (1u << StateBits) - 1;
    private const uint Quarter = 1u << (StateBits - 2);
    private const uint Half = 2 * Quarter;
    private const uint ThreeQuarter = 3 * Quarter;

    public static byte[] Encode(ReadOnlySpan<byte> input)
    {
        if (input.Length == 0)
            return BitConverter.GetBytes(0);

        uint[] cumFreq = BuildFrequencyTable(input, out uint[] freq);
        uint total = cumFreq[256];

        var bits = new List<int>();
        uint low = 0;
        uint high = TopValue;
        int pending = 0;

        void EmitBitWithPending(int bit)
        {
            bits.Add(bit);
            while (pending > 0)
            {
                bits.Add(bit ^ 1);
                pending--;
            }
        }

        foreach (byte sym in input)
        {
            ulong range = (ulong)high - low + 1;
            high = low + (uint)((range * cumFreq[sym + 1]) / total) - 1;
            low = low + (uint)((range * cumFreq[sym]) / total);

            while (true)
            {
                if (high < Half)
                {
                    EmitBitWithPending(0);
                }
                else if (low >= Half)
                {
                    EmitBitWithPending(1);
                    low -= Half;
                    high -= Half;
                }
                else if (low >= Quarter && high < ThreeQuarter)
                {
                    pending++;
                    low -= Quarter;
                    high -= Quarter;
                }
                else
                {
                    break;
                }

                low <<= 1;
                high = (high << 1) | 1;
            }
        }

        // Flush remaining interval
        pending++;
        EmitBitWithPending(low < Quarter ? 0 : 1);

        // Header: 4-byte length + 256 * 4-byte frequencies
        int headerSize = 4 + 256 * 4;
        int payloadBytes = (bits.Count + 7) / 8;
        byte[] output = new byte[headerSize + payloadBytes];

        BitConverter.TryWriteBytes(output.AsSpan(0, 4), input.Length);
        for (int i = 0; i < 256; i++)
            BitConverter.TryWriteBytes(output.AsSpan(4 + i * 4, 4), freq[i]);

        for (int i = 0; i < bits.Count; i++)
        {
            if (bits[i] == 1)
                output[headerSize + (i / 8)] |= (byte)(1 << (7 - (i % 8)));
        }

        return output;
    }

    public static byte[] Decode(ReadOnlySpan<byte> encoded)
    {
        if (encoded.Length < 4)
            throw new ArgumentException("Invalid encoded stream.", nameof(encoded));

        int length = BitConverter.ToInt32(encoded.Slice(0, 4));
        if (length == 0) return Array.Empty<byte>();

        int headerSize = 4 + 256 * 4;
        var cumFreq = new uint[257];
        for (int i = 0; i < 256; i++)
        {
            uint f = BitConverter.ToUInt32(encoded.Slice(4 + i * 4, 4));
            cumFreq[i + 1] = cumFreq[i] + f;
        }
        uint total = cumFreq[256];

        int bitPos = 0;
        int totalBits = (encoded.Length - headerSize) * 8;

        uint ReadBit()
        {
            if (bitPos >= totalBits) return 0;
            int b = encoded[headerSize + (bitPos / 8)];
            uint bit = (uint)((b >> (7 - (bitPos % 8))) & 1);
            bitPos++;
            return bit;
        }

        uint value = 0;
        for (int i = 0; i < StateBits; i++)
            value = (value << 1) | ReadBit();

        uint low = 0;
        uint high = TopValue;
        byte[] output = new byte[length];

        for (int i = 0; i < length; i++)
        {
            ulong range = (ulong)high - low + 1;
            uint scaled = (uint)((((ulong)value - low + 1) * total - 1) / range);

            int sym = FindSymbol(cumFreq, scaled);
            output[i] = (byte)sym;

            high = low + (uint)((range * cumFreq[sym + 1]) / total) - 1;
            low = low + (uint)((range * cumFreq[sym]) / total);

            while (true)
            {
                if (high < Half)
                {
                    // Do nothing
                }
                else if (low >= Half)
                {
                    value -= Half;
                    low -= Half;
                    high -= Half;
                }
                else if (low >= Quarter && high < ThreeQuarter)
                {
                    value -= Quarter;
                    low -= Quarter;
                    high -= Quarter;
                }
                else
                {
                    break;
                }

                low <<= 1;
                high = (high << 1) | 1;
                value = (value << 1) | ReadBit();
            }
        }

        return output;
    }

    private static uint[] BuildFrequencyTable(ReadOnlySpan<byte> input, out uint[] freq)
    {
        freq = new uint[256];
        foreach (byte b in input) freq[b]++;

        var cumFreq = new uint[257];
        for (int i = 0; i < 256; i++)
            cumFreq[i + 1] = cumFreq[i] + freq[i];
        return cumFreq;
    }

    private static int FindSymbol(uint[] cumFreq, uint scaledValue)
    {
        int lo = 0, hi = 255;
        while (lo <= hi)
        {
            int mid = lo + ((hi - lo) >> 1);
            if (cumFreq[mid + 1] <= scaledValue)
                lo = mid + 1;
            else if (cumFreq[mid] > scaledValue)
                hi = mid - 1;
            else
                return mid;
        }
        return lo;
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
