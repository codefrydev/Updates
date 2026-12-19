---
title: "Universal code"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A universal code is a prefix-free binary code for positive integers whose expected codeword length stays within a constant factor of the source entropy."
tags: ["Algorithms", "Compression"]
keywords: ["Universal code", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/universal-code.png"
    alt: "Universal code algorithm thumbnail"
---

In data compression, a **universal code** for positive integers is a **prefix-free** mapping $C : \mathbb{Z}^+ \to \{0, 1\}^*$ such that for **any** monotonic probability distribution $P(1) \ge P(2) \ge P(3) \ge \dots$ with finite entropy $H(P) = -\sum_{n=1}^{\infty} P(n) \log_2 P(n)$, the expected codeword length $E[L]$ is bounded by a constant multiple of the entropy:

$$
E[L] = \sum_{n=1}^{\infty} P(n)\, \lvert C(n) \rvert \le c \cdot H(P) + d
$$

for constants $c, d$ independent of $P$. A universal code is **asymptotically optimal** if $c = 1$, meaning:

$$
\lim_{H(P) \to \infty} \frac{E[L]}{H(P)} = 1
$$

Because $C$ is prefix-free, its codeword lengths $\ell(n) = \lvert C(n) \rvert$ must satisfy the **Kraft–McMillan inequality**:

$$
\sum_{n=1}^{\infty} 2^{-\ell(n)} \le 1
$$

## Common Universal Codes

{{< algo-sim algo="universal-code" family="compression" gif="../../algorithms/gifs/universal-code.gif" alt="Step-by-step visualization of Universal code" >}}

| Code | Codeword Length $\ell(n)$ for $n \ge 1$ | Asymptotically Optimal? | Key Property |
| --- | --- | --- | --- |
| **Elias gamma ($\gamma$)** | $2\lfloor \log_2 n \rfloor + 1$ | No ($c = 2$) | Simple; best for small integers ($n \le 15$) |
| **Elias delta ($\delta$)** | $\lfloor \log_2 n \rfloor + 2\lfloor \log_2(\lfloor \log_2 n \rfloor + 1) \rfloor + 1$ | Yes ($c = 1$) | Encodes bit-length in $\gamma$ instead of unary |
| **Elias omega ($\omega$)** | $\approx \log_2 n + \log_2 \log_2 n + \dots$ | Yes ($c = 1$) | Recursive length prefixing; shortest for very large $n$ |
| **Fibonacci coding** | $\approx 1.44 \log_2 n + 1$ | No | Terminates with `11`; self-synchronizing and error-resilient |
| **Levenshtein coding** | Recursive count coding | Yes ($c = 1$) | Order-preserving (lexicographic order matches numeric order) |

*(Note: **Unary coding** is **not** a universal code because $\ell(n) = n$ grows linearly rather than logarithmically, so $E[L] / H(P)$ can be arbitrarily large.)*

## How Elias Gamma and Delta Work

- **Elias $\gamma$**: Let $k = \lfloor \log_2 n \rfloor$. Write $k$ `0` bits (unary prefix for $k + 1$), followed by the $(k + 1)$-bit binary representation of $n$ (which starts with `1`).
- **Elias $\delta$**: Write $k + 1 = \lfloor \log_2 n \rfloor + 1$ using **Elias $\gamma$**, followed by the remaining $k$ lower bits of $n$ (omitting the leading `1`).

## C# Implementation

Below is a complete implementation of **Elias $\gamma$** and **Elias $\delta$** universal encoders and decoders over a bit stream.

```csharp
using System;
using System.Collections.Generic;
using System.Numerics;

public static class UniversalCodes
{
    public static byte[] EncodeGamma(ReadOnlySpan<uint> values)
    {
        var writer = new BitWriter();
        foreach (uint n in values)
        {
            if (n == 0)
                throw new ArgumentOutOfRangeException(nameof(values), "Elias codes require positive integers (>= 1).");
            WriteGamma(writer, n);
        }
        return writer.ToArray();
    }

    public static uint[] DecodeGamma(byte[] data, int count)
    {
        var reader = new BitReader(data);
        var result = new uint[count];
        for (int i = 0; i < count; i++)
            result[i] = ReadGamma(reader);
        return result;
    }

    public static byte[] EncodeDelta(ReadOnlySpan<uint> values)
    {
        var writer = new BitWriter();
        foreach (uint n in values)
        {
            if (n == 0)
                throw new ArgumentOutOfRangeException(nameof(values), "Elias codes require positive integers (>= 1).");
            WriteDelta(writer, n);
        }
        return writer.ToArray();
    }

    public static uint[] DecodeDelta(byte[] data, int count)
    {
        var reader = new BitReader(data);
        var result = new uint[count];
        for (int i = 0; i < count; i++)
            result[i] = ReadDelta(reader);
        return result;
    }

    private static void WriteGamma(BitWriter writer, uint n)
    {
        int k = BitOperations.Log2(n);
        for (int i = 0; i < k; i++)
            writer.WriteBit(0);
        writer.WriteBits(n, k + 1);
    }

    private static uint ReadGamma(BitReader reader)
    {
        int k = 0;
        while (reader.ReadBit() == 0)
            k++;
        uint lower = reader.ReadBits(k);
        return (1u << k) | lower;
    }

    private static void WriteDelta(BitWriter writer, uint n)
    {
        int k = BitOperations.Log2(n);
        WriteGamma(writer, (uint)(k + 1));
        writer.WriteBits(n & ((1u << k) - 1), k);
    }

    private static uint ReadDelta(BitReader reader)
    {
        int k = (int)ReadGamma(reader) - 1;
        uint lower = reader.ReadBits(k);
        return (1u << k) | lower;
    }

    private sealed class BitWriter
    {
        private readonly List<byte> _bytes = new();
        private byte _current;
        private int _bitCount;

        public void WriteBit(int bit)
        {
            _current = (byte)((_current << 1) | (bit & 1));
            if (++_bitCount == 8)
            {
                _bytes.Add(_current);
                _current = 0;
                _bitCount = 0;
            }
        }

        public void WriteBits(uint value, int count)
        {
            for (int i = count - 1; i >= 0; i--)
                WriteBit((int)((value >> i) & 1));
        }

        public byte[] ToArray()
        {
            if (_bitCount > 0)
                _bytes.Add((byte)(_current << (8 - _bitCount)));
            return _bytes.ToArray();
        }
    }

    private sealed class BitReader
    {
        private readonly byte[] _bytes;
        private int _bytePos;
        private int _bitPos = 8;

        public BitReader(byte[] bytes) => _bytes = bytes;

        public int ReadBit()
        {
            if (_bitPos == 8)
            {
                if (_bytePos >= _bytes.Length)
                    throw new InvalidOperationException("Unexpected end of stream.");
                _bitPos = 0;
                _bytePos++;
            }
            int bit = (_bytes[_bytePos - 1] >> (7 - _bitPos)) & 1;
            _bitPos++;
            return bit;
        }

        public uint ReadBits(int count)
        {
            uint val = 0;
            for (int i = 0; i < count; i++)
                val = (val << 1) | (uint)ReadBit();
            return val;
        }
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
