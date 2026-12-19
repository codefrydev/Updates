---
title: "Lempel–Ziv–Markov chain algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "LZMA is a high-ratio lossless compression algorithm combining a large-dictionary LZ77 matcher with a context-modeled adaptive binary range coder."
tags: ["Algorithms", "Compression"]
keywords: ["LZMA", "Lempel–Ziv–Markov chain algorithm", "Range coding", "7-Zip", "Compression"]
cover:
    image: "algorithms/covers/lempel-ziv-markov-chain-algorithm.png"
    alt: "Lempel–Ziv–Markov chain algorithm algorithm thumbnail"
---

The **Lempel–Ziv–Markov chain algorithm** (**LZMA**) is a lossless data compression algorithm developed by Igor Pavlov for 7-Zip (1998). It achieves significantly higher compression ratios than DEFLATE (`gzip`) and `bzip2` while maintaining fast decompression.

## Architecture Overview

{{< algo-sim algo="lempel-ziv-markov-chain-algorithm" family="compression" gif="../../algorithms/gifs/lempel-ziv-markov-chain-algorithm.gif" alt="Step-by-step visualization of Lempel–Ziv–Markov chain algorithm" >}}

LZMA pairs two stages:

1. **LZ77-style dictionary matching:** Searches a sliding window (up to 4 GB) using hash chains, binary trees, or Patricia trees, and tracks the four most recent match distances (`rep0`–`rep3`) so repeated offsets can be coded compactly.
2. **Context-modeled binary range coding:** Instead of Huffman coding whole bytes, LZMA encodes each decision bit using a separate adaptive probability model conditioned on the current state, dictionary position bits (`pos_state`), and previous byte bits.

### Packet Types

The LZ77 stream emits seven packet types:

- `LIT`: A single literal byte.
- `MATCH`: A new `(length, distance)` pair.
- `SHORTREP`: A 1-byte match at the most recent distance `rep0`.
- `LONGREP[0..3]`: A match of length $\ge 2$ reusing one of the four most recent distances (`rep0`–`rep3`), promoting the used distance to the front.

## Adaptive Binary Range Coding

At its lowest level, LZMA represents each bit's probability of being `0` as an 11-bit integer $p \in [0, 2048]$ (initialized to $2^{10} = 1024$, i.e., $0.5$). The decoder maintains two 32-bit unsigned integers: `range` and `code`.

When `range` drops below $2^{24}$, both `range` and `code` are shifted left by 8 bits and the next compressed byte is shifted into `code`. For each bit:

$$\text{bound} = \left\lfloor \frac{\text{range}}{2^{11}} \right\rfloor \cdot p$$

- If $\text{code} < \text{bound}$, the decoded bit is `0`:
  $$\text{range} \leftarrow \text{bound}, \qquad p \leftarrow p + \left\lfloor \frac{2^{11} - p}{2^5} \right\rfloor$$
- Otherwise, the decoded bit is `1`:
  $$\text{range} \leftarrow \text{range} - \text{bound}, \qquad \text{code} \leftarrow \text{code} - \text{bound}, \qquad p \leftarrow p - \left\lfloor \frac{p}{2^5} \right\rfloor$$

## LZMA2

**LZMA2** wraps multiple independent LZMA and uncompressed chunks into a single stream. It improves handling of incompressible data (which can be stored verbatim without expansion) and enables multithreaded compression and decompression across chunks, making it the default in `.xz` and modern `.7z` archives.

## Trade-offs

| Property | Characteristics |
| :--- | :--- |
| Compression ratio | Very high (exceeds DEFLATE and bzip2) |
| Compression speed / RAM | Slow and memory-heavy during encoding (up to $10\times$ dictionary size) |
| Decompression speed / RAM | Fast; memory dominated by dictionary size; small decoder footprint (~5 KB) |

## C# Implementation

Below is a complete, compilable C# implementation of LZMA's **adaptive binary range encoder and decoder** (with 11-bit probability models and 5-bit adaptation rate), demonstrating the core bit-level entropy engine used by LZMA.

```csharp
using System;
using System.Collections.Generic;
using System.IO;

public sealed class LzmaRangeEncoder
{
    private const int NumBitModelTotalBits = 11;
    private const uint BitModelTotal = 1u << NumBitModelTotalBits;
    private const int NumMoveBits = 5;

    private ulong _low;
    private uint _range = 0xFFFF_FFFF;
    private byte _cache;
    private uint _cacheSize = 1;
    private readonly MemoryStream _output = new();

    public void EncodeBit(ref ushort prob, int bit)
    {
        uint bound = (_range >> NumBitModelTotalBits) * prob;
        if (bit == 0)
        {
            _range = bound;
            prob += (ushort)((BitModelTotal - prob) >> NumMoveBits);
        }
        else
        {
            _low += bound;
            _range -= bound;
            prob -= (ushort)(prob >> NumMoveBits);
        }

        if (_range < 0x0100_0000)
        {
            _range <<= 8;
            ShiftLow();
        }
    }

    public byte[] Finish()
    {
        for (int i = 0; i < 5; i++)
            ShiftLow();
        return _output.ToArray();
    }

    private void ShiftLow()
    {
        uint lowHi = (uint)(_low >> 32);
        if (lowHi != 0 || _low < 0xFF00_0000)
        {
            byte temp = _cache;
            do
            {
                _output.WriteByte((byte)(temp + lowHi));
                temp = 0xFF;
            } while (--_cacheSize != 0);
            _cache = (byte)((uint)_low >> 24);
        }
        _cacheSize++;
        _low = (uint)_low << 8;
    }
}

public sealed class LzmaRangeDecoder
{
    private const int NumBitModelTotalBits = 11;
    private const uint BitModelTotal = 1u << NumBitModelTotalBits;
    private const int NumMoveBits = 5;

    private readonly byte[] _input;
    private int _pos;
    private uint _range = 0xFFFF_FFFF;
    private uint _code;

    public LzmaRangeDecoder(byte[] input)
    {
        _input = input;
        // Skip first byte (ignored by LZMA range stream), read next 4 big-endian bytes.
        _pos = 1;
        for (int i = 0; i < 4; i++)
            _code = (_code << 8) | ReadByte();
    }

    public int DecodeBit(ref ushort prob)
    {
        uint bound = (_range >> NumBitModelTotalBits) * prob;
        int bit;
        if (_code < bound)
        {
            _range = bound;
            prob += (ushort)((BitModelTotal - prob) >> NumMoveBits);
            bit = 0;
        }
        else
        {
            _range -= bound;
            _code -= bound;
            prob -= (ushort)(prob >> NumMoveBits);
            bit = 1;
        }

        if (_range < 0x0100_0000)
        {
            _range <<= 8;
            _code = (_code << 8) | ReadByte();
        }

        return bit;
    }

    private byte ReadByte() => _pos < _input.Length ? _input[_pos++] : (byte)0;
}

public static class Program
{
    public static void Main()
    {
        // Encode a skewed bit stream (90% zeros) with a single adaptive context.
        var bits = new int[200];
        var rng = new Random(42);
        for (int i = 0; i < bits.Length; i++)
            bits[i] = rng.NextDouble() < 0.9 ? 0 : 1;

        ushort encProb = 1024; // 0.5 initial probability
        var encoder = new LzmaRangeEncoder();
        foreach (int b in bits)
            encoder.EncodeBit(ref encProb, b);
        byte[] compressed = encoder.Finish();

        ushort decProb = 1024;
        var decoder = new LzmaRangeDecoder(compressed);
        var decoded = new int[bits.Length];
        for (int i = 0; i < decoded.Length; i++)
            decoded[i] = decoder.DecodeBit(ref decProb);

        bool exactMatch = true;
        for (int i = 0; i < bits.Length; i++)
            if (bits[i] != decoded[i]) exactMatch = false;

        Console.WriteLine($"Input bits: {bits.Length} ({bits.Length / 8} bytes)");
        Console.WriteLine($"Compressed: {compressed.Length} bytes, Exact match: {exactMatch}");
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
