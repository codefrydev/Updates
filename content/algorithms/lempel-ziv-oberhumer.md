---
title: "Lempel–Ziv–Oberhumer"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "LZO is a fast, block-based lossless compression algorithm engineered for extremely high decompression speed and zero extra decompression memory."
tags: ["Algorithms", "Compression"]
keywords: ["LZO", "Lempel–Ziv–Oberhumer", "Fast compression", "LZ77", "Compression"]
cover:
    image: "algorithms/covers/lempel-ziv-oberhumer.png"
    alt: "Lempel–Ziv–Oberhumer algorithm thumbnail"
---

**Lempel–Ziv–Oberhumer** (**LZO**) is a lossless, block-based data compression algorithm developed by Markus Oberhumer in 1996. Unlike algorithms optimized purely for compression ratio (such as LZMA or bzip2), LZO prioritizes **decompression speed** and **minimal memory overhead**.

## Design and Properties

{{< algo-sim algo="lempel-ziv-oberhumer" family="compression" gif="../../algorithms/gifs/lempel-ziv-oberhumer.gif" alt="Step-by-step visualization of Lempel–Ziv–Oberhumer" >}}

LZO belongs to the LZ77 family: it compresses a block of bytes into alternating runs of **unmatched literals** and **copy matches** referencing earlier bytes in a sliding window.

Key characteristics include:

- **Zero-allocation decompression:** Decoding requires only the source and destination buffers—no auxiliary dictionary or heap allocations.
- **High speed:** Compression is substantially faster than DEFLATE (`gzip`), and decompression approaches memory-copy bandwidth (second only to newer designs like LZ4).
- **Bounded worst-case expansion:** Incompressible data expands by at most $\approx \frac{1}{64}$ of the original block size (plus a small constant header/trailer).
- **Configurable compression levels:** Higher levels (e.g., `LZO1X-999`) spend more CPU time searching for longer matches during compression without slowing down decompression.
- **In-place decompression:** With a small buffer margin, LZO supports decompressing overlapping source and destination regions.

## Applications

Because of its speed and tiny footprint, LZO is widely used in systems software:

- **Linux kernel:** Used in `zram` (RAM compression), `zswap`, `btrfs`, `SquashFS`, and `initramfs` images.
- **Command-line archiving:** `lzop` provides a `gzip`-like interface with roughly a tenth of the CPU usage.
- **Multimedia:** FFmpeg's `libavutil` includes an LZO decompressor for lossless video codecs.

> [!WARNING]
> Compressing encrypted payloads (such as VPN traffic) with LZO or any length-reducing compressor can leak plaintext information via ciphertext-length side-channel attacks (e.g., CRIME/VORACLE).

## C# Implementation

The following self-contained C# implementation demonstrates an **LZO-style block codec** using a 16 KB hash table for fast 3-byte match lookup during compression and a zero-allocation byte-stream decoder during decompression.

```csharp
using System;
using System.Collections.Generic;
using System.Text;

public static class LzoStyleCodec
{
    private const int WindowMask = 0x3FFF; // 16 KB sliding window
    private const int MinMatch = 3;

    // Packet tags:
    // 0x00..0x7F (tag = len - 1): literal run of (tag + 1) bytes (1..128)
    // 0x80..0xFF: match of length ((tag & 0x7F) + 3) at 2-byte big-endian offset
    public static byte[] Compress(ReadOnlySpan<byte> input)
    {
        if (input.IsEmpty) return Array.Empty<byte>();

        var output = new List<byte>(input.Length);
        var hashTable = new int[4096];
        Array.Fill(hashTable, -1);

        int pos = 0;
        int literalStart = 0;

        while (pos + MinMatch <= input.Length)
        {
            int hash = ((input[pos] << 4) ^ (input[pos + 1] << 2) ^ input[pos + 2]) & 0xFFF;
            int candidate = hashTable[hash];
            hashTable[hash] = pos;

            int distance = pos - candidate;
            if (candidate >= 0 && distance > 0 && distance <= WindowMask &&
                input[candidate] == input[pos] &&
                input[candidate + 1] == input[pos + 1] &&
                input[candidate + 2] == input[pos + 2])
            {
                // Flush pending literals.
                EmitLiterals(output, input[literalStart..pos]);

                int matchLen = MinMatch;
                int maxLen = Math.Min(130, input.Length - pos);
                while (matchLen < maxLen && input[candidate + matchLen] == input[pos + matchLen])
                    matchLen++;

                output.Add((byte)(0x80 | (matchLen - MinMatch)));
                output.Add((byte)(distance >> 8));
                output.Add((byte)(distance & 0xFF));

                pos += matchLen;
                literalStart = pos;
            }
            else
            {
                pos++;
            }
        }

        EmitLiterals(output, input[literalStart..]);
        return output.ToArray();
    }

    public static byte[] Decompress(ReadOnlySpan<byte> compressed, int expectedLength)
    {
        var output = new byte[expectedLength];
        int inPos = 0;
        int outPos = 0;

        while (inPos < compressed.Length)
        {
            byte tag = compressed[inPos++];
            if ((tag & 0x80) == 0)
            {
                int litLen = tag + 1;
                compressed.Slice(inPos, litLen).CopyTo(output.AsSpan(outPos));
                inPos += litLen;
                outPos += litLen;
            }
            else
            {
                int matchLen = (tag & 0x7F) + MinMatch;
                int distance = (compressed[inPos] << 8) | compressed[inPos + 1];
                inPos += 2;

                // Byte-by-byte copy handles overlapping matches (distance < matchLen).
                int src = outPos - distance;
                for (int i = 0; i < matchLen; i++)
                    output[outPos++] = output[src + i];
            }
        }

        return output;
    }

    private static void EmitLiterals(List<byte> output, ReadOnlySpan<byte> literals)
    {
        int offset = 0;
        while (offset < literals.Length)
        {
            int chunk = Math.Min(128, literals.Length - offset);
            output.Add((byte)(chunk - 1));
            for (int i = 0; i < chunk; i++)
                output.Add(literals[offset + i]);
            offset += chunk;
        }
    }
}

public static class Program
{
    public static void Main()
    {
        string text = "LZO_FAST_COMPRESSION_LZO_FAST_COMPRESSION_LZO_FAST_COMPRESSION!";
        byte[] raw = Encoding.UTF8.GetBytes(text);
        byte[] compressed = LzoStyleCodec.Compress(raw);
        byte[] restored = LzoStyleCodec.Decompress(compressed, raw.Length);

        Console.WriteLine($"Original: {raw.Length} bytes, Compressed: {compressed.Length} bytes");
        Console.WriteLine($"Round-trip OK: {raw.AsSpan().SequenceEqual(restored)}");
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
