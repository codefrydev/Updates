---
title: "Golomb coding"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A lossless entropy coding scheme for non-negative integers following a geometric distribution, splitting values into a unary quotient and a truncated-binary remainder."
tags: ["Algorithms", "Compression"]
keywords: ["Golomb coding", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/golomb-coding.png"
    alt: "Golomb coding algorithm thumbnail"
---

**Golomb coding** (invented by Solomon W. Golomb in 1966) is a lossless, prefix-free entropy coding method for non-negative integers. It is **optimal** (matching Huffman coding over an infinite alphabet) when the input symbols follow a **geometric distribution** $P(x) = p(1 - p)^x$—that is, when small integers occur much more frequently than large ones.

When the tunable divisor parameter $M$ is restricted to a power of two ($M = 2^k$), the method specializes to **Rice coding**, which avoids division/modulo operations in favor of fast bit shifts and masks.

## How Golomb Coding Works

{{< algo-sim algo="golomb-coding" family="compression" gif="../../algorithms/gifs/golomb-coding.gif" alt="Step-by-step visualization of Golomb coding" >}}

Given a tunable integer parameter $M \ge 1$, any non-negative integer $x \ge 0$ is split into:

$$q = \left\lfloor \frac{x}{M} \right\rfloor, \qquad r = x \bmod M$$

The codeword is the concatenation of two self-delimiting parts:

1. **Quotient $q$ (Unary code):** Write $q$ ones (`1`) followed by a single terminating `0` bit (or vice versa).
2. **Remainder $r$ (Truncated binary code):** Let $b = \lfloor \log_2 M \rfloor$ and cutoff $c = 2^{b+1} - M$.
   - If $r < c$, encode $r$ using $b$ bits.
   - If $r \ge c$, encode $r + c$ using $b + 1$ bits.

For **Rice coding** ($M = 2^b$), $c = 2^{b+1} - 2^b = 2^b = M$, so $r < c$ always holds and $r$ is simply written as $b$ raw bits.

### Optimal Parameter $M$

For a geometric distribution with $P(x = 0) = p$, the optimal Golomb parameter is:

$$M = \left\lceil \frac{-\ln(2 - p)}{\ln(1 - p)} \right\rceil$$

### Signed Integers (ZigZag Mapping)

To encode signed integers (such as prediction residuals), values are mapped to non-negative integers via **overlap-and-interleave (ZigZag) encoding**:

$$z(n) = \begin{cases} 2n & \text{if } n \ge 0 \cr -2n - 1 & \text{if } n < 0 \end{cases}$$

which produces the sequence $0 \mapsto 0,\; -1 \mapsto 1,\; 1 \mapsto 2,\; -2 \mapsto 3,\; 2 \mapsto 4, \dots$

## Properties, Trade-offs, and Applications

- **No code table overhead:** Unlike Huffman coding, Golomb–Rice requires transmitting only a single parameter $M$ (or adapting $k$ on the fly), making it ideal for streaming and block-based codecs.
- **Time and space:** Encoding and decoding each symbol takes $O(q + b)$ bit operations and $O(1)$ memory.
- **Limitations:** If an input contains unexpectedly large outliers ($x \gg M$), the unary prefix $q$ can become very long; practical codecs (like JPEG-LS) cap $q$ and fall back to an escape code.
- **Applications:** Lossless audio codecs (FLAC, Apple Lossless, Shorten), lossless image codecs (JPEG-LS, FELICS), and point-cloud compression (MPEG G-PCC).

## C# Implementation

The following C# implementation provides a complete bit-level **Golomb–Rice encoder and decoder** (supporting arbitrary $M \ge 1$, with Rice coding as $M = 2^k$) plus ZigZag mapping for signed integers.

```csharp
using System;
using System.Collections.Generic;

public static class GolombCodec
{
    public static List<bool> Encode(int value, int m)
    {
        if (value < 0) throw new ArgumentOutOfRangeException(nameof(value));
        if (m < 1) throw new ArgumentOutOfRangeException(nameof(m));

        var bits = new List<bool>();
        int q = value / m;
        int r = value % m;

        // 1. Unary quotient: q ones followed by a 0
        for (int i = 0; i < q; i++)
            bits.Add(true);
        bits.Add(false);

        // 2. Truncated binary remainder
        if (m > 1)
        {
            int b = (int)Math.Floor(Math.Log2(m));
            int cutoff = (1 << (b + 1)) - m;

            if (r < cutoff)
            {
                WriteBits(bits, r, b);
            }
            else
            {
                WriteBits(bits, r + cutoff, b + 1);
            }
        }

        return bits;
    }

    public static int Decode(IReadOnlyList<bool> bits, ref int bitIndex, int m)
    {
        if (m < 1) throw new ArgumentOutOfRangeException(nameof(m));

        // 1. Read unary quotient
        int q = 0;
        while (bitIndex < bits.Count && bits[bitIndex])
        {
            q++;
            bitIndex++;
        }
        bitIndex++; // Skip terminating 0

        if (m == 1)
            return q;

        // 2. Read truncated binary remainder
        int b = (int)Math.Floor(Math.Log2(m));
        int cutoff = (1 << (b + 1)) - m;

        int r = ReadBits(bits, ref bitIndex, b);
        if (r >= cutoff)
        {
            int nextBit = bits[bitIndex++] ? 1 : 0;
            r = ((r << 1) | nextBit) - cutoff;
        }

        return q * m + r;
    }

    public static int ZigZagEncode(int n) => n >= 0 ? 2 * n : -2 * n - 1;
    public static int ZigZagDecode(int z) => (z & 1) == 0 ? z >> 1 : -((z + 1) >> 1);

    private static void WriteBits(List<bool> bits, int value, int count)
    {
        for (int i = count - 1; i >= 0; i--)
            bits.Add(((value >> i) & 1) != 0);
    }

    private static int ReadBits(IReadOnlyList<bool> bits, ref int bitIndex, int count)
    {
        int result = 0;
        for (int i = 0; i < count; i++)
            result = (result << 1) | (bits[bitIndex++] ? 1 : 0);
        return result;
    }

    public static void Main()
    {
        const int m = 10;
        int[] samples = { 0, 3, 42, 7, 15 };
        var stream = new List<bool>();

        foreach (int x in samples)
            stream.AddRange(Encode(x, m));

        Console.WriteLine($"Encoded {samples.Length} integers into {stream.Count} bits.");

        int idx = 0;
        var decoded = new List<int>();
        while (idx < stream.Count)
            decoded.Add(Decode(stream, ref idx, m));

        Console.WriteLine("Decoded: " + string.Join(", ", decoded));
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
