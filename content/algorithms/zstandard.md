---
title: "Zstandard"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A fast lossless compression algorithm combining LZ77 dictionary matching with Finite State Entropy (tANS) and Huffman coding."
tags: ["Algorithms", "Compression"]
keywords: ["Zstandard", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/zstandard.png"
    alt: "Zstandard algorithm thumbnail"
---

**Zstandard** (**zstd**), designed by Yann Collet and standardized in **RFC 8878**, is a lossless data compression algorithm built to match or exceed the compression ratio of DEFLATE/zlib while achieving substantially faster compression and decompression speeds. It pairs an **LZ77** match-finding stage with a two-part entropy coding stage combining **Huffman coding** and **Finite State Entropy (FSE)**, a fast table-based variant of Asymmetric Numeral Systems (**tANS**).

## Architecture

{{< algo-sim algo="zstandard" family="compression" gif="../../algorithms/gifs/zstandard.gif" alt="Step-by-step visualization of Zstandard" >}}

Zstandard processes data in independent **frames** containing one or more **blocks** (raw, RLE, or compressed). Inside each compressed block, the data is split into two streams:

### 1. LZ77 Sequence Generation

An LZ77 parser scans the input using a sliding window (from kilobytes up to 128 MiB in `--long` mode) and emits a sequence of tuples:

$$(\text{literal\_length},\; \text{literals},\; \text{match\_length},\; \text{offset}).$$

To compress structured data efficiently, Zstandard maintains a **3-entry repeat-offset cache** (`rep0`, `rep1`, `rep2`) for recently used match distances, avoiding full offset encoding for recurring record strides. It also supports **pre-trained dictionaries** to dramatically improve compression on small messages (e.g., JSON payloads or log lines).

### 2. Two-Tier Entropy Coding

- **Literals:** Raw unmatched bytes are compressed with a canonical **Huffman code** (often split into 4 parallel streams for superscalar decoding).
- **Sequences (`literal_length`, `match_length`, `offset` codes):** Encoded using **Finite State Entropy (FSE / tANS)**, which achieves fractional-bit precision close to arithmetic coding while decoding with a single table lookup and bit-shift per symbol (no integer division).

$$\text{FSE step: } \text{symbol} \leftarrow \text{table}[\text{state}].\text{symbol}, \quad \text{state} \leftarrow \text{table}[\text{state}].\text{base} + \operatorname{ReadBits}(\text{table}[\text{state}].\text{nbBits}).$$

## Performance and Trade-offs

| Metric | Characteristics |
| :--- | :--- |
| Compression Levels | `-7` (ultra-fast) to `22` (ultra-high ratio) |
| Decompression Speed | Nearly constant across all compression levels (~hundreds of MB/s to >1 GB/s per core) |
| Ratio vs. DEFLATE | Typically 10–25% smaller at equivalent speed, or 3–5× faster at equivalent ratio |
| Applications | Linux/FreeBSD kernels, HTTP `Content-Encoding: zstd`, RocksDB, Parquet, OS packages |

## C# Implementation

The following C# code implements Zstandard's core **LZ77 sequence pipeline with repeat-offset caching** (including exact round-trip encoding and decoding of literal/match sequences):

```csharp
using System;
using System.Collections.Generic;

public static class ZstdSequenceCore
{
    public readonly record struct Sequence(
        byte[] Literals,
        int MatchLength,
        int EncodedOffset); // 1..3 => repeat offset cache, >=4 => actual offset + 3

    /// <summary>
    /// Compresses input bytes into LZ77 sequences using a 3-entry repeat-offset cache
    /// (the core sequence representation used before FSE/Huffman entropy coding).
    /// </summary>
    public static List<Sequence> EncodeSequences(
        ReadOnlySpan<byte> input,
        int minMatch = 4,
        int windowSize = 32768)
    {
        var sequences = new List<Sequence>();
        var head = new Dictionary<uint, int>();
        int[] repOffsets = { 1, 4, 8 };

        int pos = 0;
        int literalStart = 0;

        while (pos + minMatch <= input.Length)
        {
            uint hash4 = BitConverter.ToUInt32(input.Slice(pos, 4));
            bool found = head.TryGetValue(hash4, out int candidate);
            head[hash4] = pos;

            int offset = pos - candidate;
            if (found && offset > 0 && offset <= windowSize)
            {
                int matchLen = 0;
                while (pos + matchLen < input.Length &&
                       input[candidate + matchLen] == input[pos + matchLen])
                {
                    matchLen++;
                }

                if (matchLen >= minMatch)
                {
                    byte[] literals = input.Slice(literalStart, pos - literalStart).ToArray();
                    int encodedOffset = EncodeRepeatOffset(offset, literals.Length == 0, repOffsets);
                    sequences.Add(new Sequence(literals, matchLen, encodedOffset));

                    pos += matchLen;
                    literalStart = pos;
                    continue;
                }
            }

            pos++;
        }

        if (literalStart < input.Length)
        {
            sequences.Add(new Sequence(input[literalStart..].ToArray(), 0, 0));
        }

        return sequences;
    }

    public static byte[] DecodeSequences(IEnumerable<Sequence> sequences)
    {
        var output = new List<byte>();
        int[] repOffsets = { 1, 4, 8 };

        foreach (var seq in sequences)
        {
            output.AddRange(seq.Literals);

            if (seq.MatchLength > 0)
            {
                int offset = DecodeRepeatOffset(
                    seq.EncodedOffset,
                    seq.Literals.Length == 0,
                    repOffsets);

                int matchStart = output.Count - offset;
                for (int i = 0; i < seq.MatchLength; i++)
                {
                    output.Add(output[matchStart + i]);
                }
            }
        }

        return output.ToArray();
    }

    private static int EncodeRepeatOffset(int offset, bool zeroLiterals, int[] rep)
    {
        if (!zeroLiterals)
        {
            if (offset == rep[0]) return 1;
            if (offset == rep[1]) { (rep[0], rep[1]) = (rep[1], rep[0]); return 2; }
            if (offset == rep[2]) { int tmp = rep[2]; rep[2] = rep[1]; rep[1] = rep[0]; rep[0] = tmp; return 3; }
        }
        else
        {
            if (offset == rep[1]) { (rep[0], rep[1]) = (rep[1], rep[0]); return 1; }
            if (offset == rep[2]) { int tmp = rep[2]; rep[2] = rep[1]; rep[1] = rep[0]; rep[0] = tmp; return 2; }
            if (offset == rep[0] - 1 && offset > 0)
            {
                rep[2] = rep[1]; rep[1] = rep[0]; rep[0] = offset;
                return 3;
            }
        }

        rep[2] = rep[1];
        rep[1] = rep[0];
        rep[0] = offset;
        return offset + 3;
    }

    private static int DecodeRepeatOffset(int encodedOffset, bool zeroLiterals, int[] rep)
    {
        int offset;
        if (encodedOffset > 3)
        {
            offset = encodedOffset - 3;
            rep[2] = rep[1];
            rep[1] = rep[0];
            rep[0] = offset;
            return offset;
        }

        int idx = encodedOffset - 1;
        if (zeroLiterals)
            idx++;

        if (idx == 0)
            return rep[0];

        offset = idx == 3 ? rep[0] - 1 : rep[idx];
        if (idx == 1)
        {
            (rep[0], rep[1]) = (rep[1], rep[0]);
        }
        else
        {
            rep[2] = rep[1];
            rep[1] = rep[0];
            rep[0] = offset;
        }
        return offset;
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
