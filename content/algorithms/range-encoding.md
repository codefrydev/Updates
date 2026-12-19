---
title: "Range encoding"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Entropy coding algorithm that encodes a symbol stream into a single sub-interval using byte-wise renormalization."
tags: ["Algorithms", "Compression"]
keywords: ["Range encoding", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/range-encoding.png"
    alt: "Range encoding algorithm thumbnail"
---

**Range encoding** (or **range coding**) is a lossless entropy coding method that maps an entire sequence of symbols into a single sub-interval $[L, L + R)$ of a fixed-precision integer range, achieving compression ratios arbitrarily close to the Shannon entropy limit $H = -\sum_i p_i \log_2 p_i$ bits per symbol.

Unlike Huffman coding—which assigns each symbol an integer number of bits and therefore wastes capacity when probabilities are not powers of two—range encoding represents fractional bits naturally across symbols.

## How It Works

{{< algo-sim algo="range-encoding" family="compression" gif="../../algorithms/gifs/range-encoding.gif" alt="Step-by-step visualization of Range encoding" >}}

Given an alphabet with cumulative frequency table $C[s] = \sum_{k < s} f[k]$ and total frequency $T = \sum_k f[k]$:

1. **Initialize** the interval to $L = 0$ and $R = 2^{32} - 1$.
2. **Narrow the interval** for each symbol $s$:

$$\begin{aligned}
\text{step} &= \left\lfloor \frac{R}{T} \right\rfloor, \cr
L &\leftarrow L + C[s] \cdot \text{step}, \cr
R &\leftarrow f[s] \cdot \text{step}.
\end{aligned}$$

3. **Renormalize:** Whenever the top byte of $L$ and $L + R - 1$ match—i.e., $(L \oplus (L + R - 1)) < 2^{24}$—that leading byte is finalized. Emit it to the output stream and shift both $L$ and $R$ left by 8 bits.
4. **Underflow guard:** If $R < 2^{16}$ while $L$ and $L + R - 1$ still straddle a $2^{24}$ boundary, clamp $R$ to $(-L) \bmod 2^{16}$ so the interval fits inside a single top-byte block, then emit and shift.
5. **Flush:** After all symbols are encoded, emit the remaining 4 bytes of $L$.

The decoder maintains the exact same $(L, R)$ state alongside a 32-bit lookahead register `code` initialized from the first 4 compressed bytes, locating each symbol via $\lfloor (\text{code} - L) / \text{step} \rfloor$.

## Range Encoding vs. Arithmetic Coding

| Feature | Range Encoding | Bit-wise Arithmetic Coding |
| :--- | :--- | :--- |
| **Renormalization unit** | Byte (8 bits) or digit in base $b$ | Single bit |
| **Throughput** | Higher (fewer branches and shifts) | Lower (per-bit renormalization) |
| **Precision overhead** | Slightly higher due to byte clamping | Minimal |
| **Patent history** | Historically popularized as a patent-free alternative | Earlier patents have since expired |

In practice, byte-wise range coders (such as those used in LZMA, Zstandard/FSE variants, and Brotli's predecessors) trade a negligible fraction of a percent in compression ratio for substantially faster encoding and decoding loops.

## C# Implementation

The following self-contained C# implementation provides a carryless 32-bit byte-wise range encoder and decoder over a static frequency model:

```csharp
using System;
using System.Collections.Generic;
using System.Text;

public static class RangeCodec
{
    private const uint Top = 1u << 24;
    private const uint Bot = 1u << 16;

    public sealed class FrequencyModel
    {
        public uint[] Frequencies { get; }
        public uint[] Cumulative { get; }
        public uint Total { get; }

        public FrequencyModel(uint[] frequencies)
        {
            Frequencies = frequencies;
            Cumulative = new uint[frequencies.Length + 1];
            for (int i = 0; i < frequencies.Length; i++)
            {
                Cumulative[i + 1] = Cumulative[i] + frequencies[i];
            }
            Total = Cumulative[^1];
            if (Total == 0 || Total >= Bot)
            {
                throw new ArgumentException("Total frequency must be in [1, 65535].");
            }
        }
    }

    public static byte[] Encode(ReadOnlySpan<int> symbols, FrequencyModel model)
    {
        uint low = 0;
        uint range = uint.MaxValue;
        var output = new List<byte>();

        foreach (int sym in symbols)
        {
            uint step = range / model.Total;
            low += model.Cumulative[sym] * step;
            range = model.Frequencies[sym] * step;

            while ((low ^ (low + range - 1)) < Top || range < Bot)
            {
                if ((low ^ (low + range - 1)) >= Top)
                {
                    range = (uint)(-(int)low) & (Bot - 1);
                }

                output.Add((byte)(low >> 24));
                low <<= 8;
                range <<= 8;
            }
        }

        for (int i = 0; i < 4; i++)
        {
            output.Add((byte)(low >> 24));
            low <<= 8;
        }

        return output.ToArray();
    }

    public static int[] Decode(ReadOnlySpan<byte> compressed, int symbolCount, FrequencyModel model)
    {
        uint low = 0;
        uint range = uint.MaxValue;
        uint code = 0;
        int pos = 0;

        for (int i = 0; i < 4; i++)
        {
            code = (code << 8) | (pos < compressed.Length ? compressed[pos++] : (byte)0);
        }

        var result = new int[symbolCount];
        for (int k = 0; k < symbolCount; k++)
        {
            uint step = range / model.Total;
            uint target = (code - low) / step;

            int sym = 0;
            while (model.Cumulative[sym + 1] <= target)
            {
                sym++;
            }

            result[k] = sym;
            low += model.Cumulative[sym] * step;
            range = model.Frequencies[sym] * step;

            while ((low ^ (low + range - 1)) < Top || range < Bot)
            {
                if ((low ^ (low + range - 1)) >= Top)
                {
                    range = (uint)(-(int)low) & (Bot - 1);
                }

                byte nextByte = pos < compressed.Length ? compressed[pos++] : (byte)0;
                code = (code << 8) | nextByte;
                low <<= 8;
                range <<= 8;
            }
        }

        return result;
    }

    public static void Main()
    {
        // Skewed distribution: A (60%), B (20%), C (20%)
        var model = new FrequencyModel(new uint[] { 6, 2, 2 });
        string input = "AAAABAAABAAACAAAAABAA";
        int[] symbols = Array.ConvertAll(input.ToCharArray(), c => c - 'A');

        byte[] encoded = Encode(symbols, model);
        int[] decoded = Decode(encoded, symbols.Length, model);

        var sb = new StringBuilder();
        foreach (int s in decoded)
        {
            sb.Append((char)('A' + s));
        }

        Console.WriteLine($"Input ({input.Length} bytes) -> Compressed ({encoded.Length} bytes)");
        Console.WriteLine($"Round-trip match: {sb.ToString() == input}");
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
