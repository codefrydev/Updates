---
title: "Brotli"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A lossless data compression algorithm and format (RFC 7932) combining LZ77, canonical Huffman coding, 2nd-order context modeling, and a 120 KiB static dictionary."
tags: ["Algorithms", "Compression"]
keywords: ["Brotli", "RFC 7932", "LZ77", "Huffman coding", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/brotli.png"
    alt: "Brotli algorithm thumbnail"
---

**Brotli** (standardized in **RFC 7932**) is a general-purpose lossless data compression algorithm and bitstream format developed by Jyrki Alakuijala and Zoltán Szabadka at Google. It combines **LZ77** backward-reference matching, **canonical Huffman coding**, **2nd-order context modeling**, and a **predefined static dictionary**, achieving significantly better compression ratios than Deflate (`gzip`) at comparable decompression speeds.

## How It Works

{{< algo-sim algo="brotli" family="compression" gif="../../algorithms/gifs/brotli.gif" alt="Step-by-step visualization of Brotli" >}}

Brotli divides an input stream into **meta-blocks** (up to $16\text{ MiB}$ each) and compresses each block using several coordinated techniques:

1. **Predefined Static Dictionary ($\approx 120\text{ KiB}$):** Unlike Deflate, Brotli embeds over $13{,}000$ common words, phrases, and HTML/JS/CSS substrings along with $121$ word-transformation rules (such as capitalization, prefixing, and suffixing). Even short inputs benefit immediately without waiting for the sliding window to warm up.
2. **Large LZ77 Sliding Window:** Backward references can span from $1\text{ KiB}$ up to $16\text{ MiB}$ ($2^{24} - 16$ bytes, compared to Deflate's $32\text{ KiB}$ window), allowing long-range duplicate elimination.
3. **2nd-Order Context Modeling:** Literal symbols and copy distances are partitioned into contexts based on the two preceding bytes (or block type), and each context selects its own Huffman tree via a move-to-front queue.
4. **Joint Entropy & Distance Ring Buffer:** Insert-and-copy lengths are encoded jointly, and a 4-entry ring buffer tracks recent copy distances so repeated offsets (e.g., structured records or tables) encode in fewer bits.

## Properties & Trade-offs

| Property | Brotli (RFC 7932) | Deflate (`gzip`) |
| --- | --- | --- |
| Sliding window size | Up to $16\text{ MiB}$ | $32\text{ KiB}$ |
| Static dictionary | $\approx 120\text{ KiB}$ built-in | None |
| Context modeling | 2nd-order literal & distance contexts | Single tree per block |
| Quality levels | $0$–$11$ | $1$–$9$ |
| Typical web savings vs. `gzip` | $\sim 15\text{–}20\%$ smaller (HTML, CSS, JS) | Baseline |

**Trade-offs:** High-quality Brotli compression (levels $9$–$11$) is substantially slower than `gzip`, making it ideal for static asset pre-compression (CDNs, WOFF2 fonts, static web bundles). Lower levels ($4$–$6$) match `gzip` encoding speed while still delivering superior compression for dynamic HTTP (`Content-Encoding: br`) responses.

## C# Implementation

.NET provides native RFC 7932 support in `System.IO.Compression` via `BrotliEncoder` and `BrotliDecoder`.

```csharp
using System;
using System.IO.Compression;
using System.Text;

public static class BrotliCodecExample
{
    public static byte[] Compress(ReadOnlySpan<byte> input, int quality = 6, int windowBits = 22)
    {
        int maxCompressedSize = BrotliEncoder.GetMaxCompressedLength(input.Length);
        byte[] buffer = new byte[maxCompressedSize];

        using var encoder = new BrotliEncoder(quality, windowBits);
        var status = encoder.Compress(input, buffer, out int bytesConsumed, out int bytesWritten, isFinalBlock: true);

        if (status != System.Buffers.OperationStatus.Done || bytesConsumed != input.Length)
            throw new InvalidOperationException($"Brotli compression failed with status {status}.");

        return buffer.AsSpan(0, bytesWritten).ToArray();
    }

    public static byte[] Decompress(ReadOnlySpan<byte> compressed)
    {
        using var decoder = new BrotliDecoder();
        byte[] output = new byte[Math.Max(compressed.Length * 4, 256)];
        int totalWritten = 0;

        while (true)
        {
            var status = decoder.Decompress(
                compressed,
                output.AsSpan(totalWritten),
                out int bytesConsumed,
                out int bytesWritten);

            compressed = compressed.Slice(bytesConsumed);
            totalWritten += bytesWritten;

            if (status == System.Buffers.OperationStatus.Done)
                return output.AsSpan(0, totalWritten).ToArray();

            if (status == System.Buffers.OperationStatus.DestinationTooSmall)
            {
                Array.Resize(ref output, output.Length * 2);
                continue;
            }

            throw new InvalidOperationException($"Brotli decompression failed with status {status}.");
        }
    }

    public static void Main()
    {
        string text = string.Join(" ", System.Linq.Enumerable.Repeat(
            "Brotli combines LZ77, Huffman coding, and 2nd-order context modeling.", 10));

        byte[] raw = Encoding.UTF8.GetBytes(text);
        byte[] compressed = Compress(raw);
        byte[] restored = Decompress(compressed);

        Console.WriteLine($"Original: {raw.Length} B, Compressed: {compressed.Length} B");
        Console.WriteLine($"Round-trip match: {raw.AsSpan().SequenceEqual(restored)}");
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
