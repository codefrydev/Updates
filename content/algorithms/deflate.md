---
title: "DEFLATE"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Lossless data compression algorithm (RFC 1951) combining LZ77 sliding-window back-references with canonical Huffman coding."
tags: ["Algorithms", "Compression"]
keywords: ["DEFLATE", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/deflate.png"
    alt: "DEFLATE algorithm thumbnail"
---

**DEFLATE** (specified in RFC 1951) is a lossless data compression algorithm that combines **LZ77** dictionary-based duplicate string elimination with **Huffman coding** for bit-level entropy reduction. It forms the compression core of `zlib`, `gzip`, PNG images, and ZIP archives.

## How DEFLATE Works

{{< algo-sim algo="deflate" family="compression" gif="../../algorithms/gifs/deflate.gif" alt="Step-by-step visualization of DEFLATE" >}}

DEFLATE processes an input byte stream as a sequence of independent or linked **blocks**. Bitstreams are packed in little-endian bit order (least significant bit first within each byte).

### 1. Block Header

Every block begins with a 3-bit header:
- `BFINAL` (1 bit): `1` if this is the final block of the stream, `0` otherwise.
- `BTYPE` (2 bits): Encoding mode for the block:
  - `00`: **Stored (uncompressed)**. Aligns to the next byte boundary, writes a 16-bit length `LEN`, its one's complement `NLEN`, and up to $65,535$ raw bytes. Used for incompressible data.
  - `01`: **Static Huffman**. Uses fixed, predefined Huffman code tables specified by RFC 1951. Optimal for small payloads where transmitting a custom tree would cost more than it saves.
  - `10`: **Dynamic Huffman**. Encodes custom canonical Huffman code-length tables in the block header, tailored to the symbol frequencies of that block.
  - `11`: Reserved (invalid).

### 2. LZ77 Duplicate String Elimination

Within compressed blocks (`01` and `10`), the encoder searches a **32 KiB sliding window** of previously seen uncompressed bytes for repeating substrings:
- Matches are emitted as `(length, distance)` back-references:
  - **Length**: $3$ to $258$ bytes.
  - **Distance**: $1$ to $32,768$ bytes backward into the sliding window (even across block boundaries).
- If `distance < length`, the match overlaps itself, naturally encoding run-length repetitions (e.g., `distance = 1, length = 9` repeats the preceding byte 9 times).

### 3. Canonical Huffman Bit Reduction

Literals and LZ77 match tokens are encoded using two canonical Huffman trees:

1. **Literal/Length alphabet** ($288$ symbols, `0..285` valid):
   - `0..255`: Literal byte values.
   - `256`: End-of-block marker.
   - `257..285`: Match length codes, each paired with $0$ to $5$ extra bits to cover lengths $3\text{--}258$.
2. **Distance alphabet** ($32$ symbols, `0..29` valid):
   - `0..3`: Distances $1\text{--}4$ ($0$ extra bits).
   - `4..29`: Distances $5\text{--}32,768$ with extra bits. For distance code $n \ge 2$, the number of extra bits is:

$$\text{extra}(n) = \left\lfloor \frac{n}{2} \right\rfloor - 1$$

Because canonical Huffman codes are uniquely determined by each symbol's code bit-length, dynamic blocks only transmit the bit-length sequences (themselves run-length encoded and Huffman-coded).

## Complexity and Trade-offs

- **Compression time**: Dominated by LZ77 string matching. Using hash chains over 3-byte prefixes gives typical $O(N)$ to $O(N \cdot W_{\text{chain}})$ time for input length $N$, configurable via effort levels (`0`–`9` in `zlib`).
- **Decompression (Inflate) time**: Strictly $O(N)$ with minimal memory overhead—only the 32 KiB sliding window and small Huffman lookup tables are required.
- **Trade-offs**: Higher compression levels (e.g., Zopfli, `libdeflate`) spend more CPU finding optimal LZ77 parses and block boundaries while producing streams readable by any standard Inflate decoder.

## C# Implementation

The .NET standard library provides RFC 1951 compression via `System.IO.Compression.DeflateStream`. Below is a complete example demonstrating both standard DEFLATE round-tripping and the core LZ77 sliding-window tokenizer that feeds DEFLATE's symbol stream.

```csharp
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;

public static class DeflateCodec
{
    public static byte[] Compress(byte[] data, CompressionLevel level = CompressionLevel.Optimal)
    {
        using var output = new MemoryStream();
        using (var deflate = new DeflateStream(output, level, leaveOpen: true))
        {
            deflate.Write(data, 0, data.Length);
        }
        return output.ToArray();
    }

    public static byte[] Decompress(byte[] compressed)
    {
        using var input = new MemoryStream(compressed);
        using var deflate = new DeflateStream(input, CompressionMode.Decompress);
        using var output = new MemoryStream();
        deflate.CopyTo(output);
        return output.ToArray();
    }

    /// <summary>
    /// Minimal LZ77 tokenizer illustrating how DEFLATE finds (length, distance) matches
    /// within a 32 KiB sliding window before Huffman coding.
    /// </summary>
    public static List<(bool IsMatch, byte Literal, int Length, int Distance)> TokenizeLz77(ReadOnlySpan<byte> data)
    {
        const int WindowSize = 32768;
        const int MinMatch = 3;
        const int MaxMatch = 258;

        var tokens = new List<(bool, byte, int, int)>();
        int pos = 0;

        while (pos < data.Length)
        {
            int bestLen = 0;
            int bestDist = 0;
            int windowStart = Math.Max(0, pos - WindowSize);

            for (int cand = pos - 1; cand >= windowStart; cand--)
            {
                int len = 0;
                int limit = Math.Min(MaxMatch, data.Length - pos);
                while (len < limit && data[cand + len] == data[pos + len])
                    len++;

                if (len >= MinMatch && len > bestLen)
                {
                    bestLen = len;
                    bestDist = pos - cand;
                    if (bestLen == MaxMatch) break;
                }
            }

            if (bestLen >= MinMatch)
            {
                tokens.Add((true, 0, bestLen, bestDist));
                pos += bestLen;
            }
            else
            {
                tokens.Add((false, data[pos], 0, 0));
                pos++;
            }
        }

        return tokens;
    }

    public static void Main()
    {
        string text = "DEFLATE combines LZ77 and Huffman coding. DEFLATE combines LZ77 and Huffman coding.";
        byte[] raw = Encoding.UTF8.GetBytes(text);

        var tokens = TokenizeLz77(raw);
        Console.WriteLine($"Raw bytes: {raw.Length}, LZ77 tokens: {tokens.Count}");

        byte[] compressed = Compress(raw);
        byte[] restored = Decompress(compressed);
        Console.WriteLine($"DEFLATE bytes: {compressed.Length}, Match: {Encoding.UTF8.GetString(restored) == text}");
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
