---
title: "Lzop"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Lempel–Ziv–Oberhumer (LZO) and lzop: a block-based lossless compression algorithm engineered for ultra-fast decompression."
tags: ["Algorithms", "Compression"]
keywords: ["LZO", "lzop", "Lempel-Ziv-Oberhumer", "Fast compression", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/lzop.png"
    alt: "Lzop algorithm thumbnail"
---

**LZO** (**Lempel–Ziv–Oberhumer**) is a lossless, block-based data compression algorithm developed by Markus Oberhumer in 1996, and **`lzop`** is its command-line file compressor. LZO is engineered for **extremely fast decompression** with zero auxiliary memory allocation during decoding.

## Design and Mechanics

{{< algo-sim algo="lzop" family="compression" gif="../../algorithms/gifs/lzop.gif" alt="Step-by-step visualization of Lzop" >}}

LZO is an LZ77-family byte-aligned compressor that encodes each independent block as a sequence of **literal runs** and **match copies** (references to earlier bytes in the same block):

1. **Byte-Aligned Instruction Stream**: Unlike DEFLATE, which packs variable-bit Huffman codes, LZO uses byte-aligned opcodes for literal lengths, match lengths, and backward distances. This eliminates bit-shifting overhead during decoding.
2. **Tiered Match Encoding**: Short, nearby matches (the most common case) are encoded in just 2 bytes; medium-distance matches ($M_3$, up to $16\text{ KiB}$) and long-distance matches ($M_4$, up to $48\text{ KiB}$) use compact multi-byte headers with variable-length extension bytes (`0x00` bytes adding $+255$ to length).
3. **Zero-Allocation / In-Place Decompression**: The decoder requires only the source and destination buffers (no hash table or dictionary). LZO also supports overlapping in-place decompression when the compressed block is placed at the end of the output buffer.
4. **Bounded Expansion**: On incompressible data, LZO expands a block of size $N$ to at most $N + \lfloor N / 16 \rfloor + 64 + 3$ bytes (roughly $1/64$ overhead on large blocks).

## Trade-offs and Applications

- **Strengths**: Very high decompression throughput, tiny code size, and deterministic memory usage—ideal for kernel and embedded systems.
- **Weaknesses**: Lower compression ratio than DEFLATE, Zstandard, or LZMA; slightly slower than LZ4 on modern CPUs.
- **Real-world uses**: Linux kernel subsystems (`btrfs`, `SquashFS`, `initrd`/`initramfs`, `zram` via LZO-RLE, and `zswap`), `lzop` archiving, and real-time video/network streams.

## C# Implementation

The following C# implementation demonstrates an LZO-style byte-aligned block compressor and zero-allocation decompressor using a hash-table match finder and variable-length literal/match tokens.

```csharp
using System;
using System.Collections.Generic;

public static class LzoStyleCodec
{
    private const int HashBits = 14;
    private const int HashSize = 1 << HashBits;
    private const int MaxDistance = 65535;
    private const int MinMatch = 3;

    public static byte[] Compress(ReadOnlySpan<byte> src)
    {
        if (src.IsEmpty)
        {
            return Array.Empty<byte>();
        }

        var dst = new List<byte>(src.Length);
        int[] head = new int[HashSize];
        Array.Fill(head, -1);

        int pos = 0;
        int literalStart = 0;

        while (pos + MinMatch <= src.Length)
        {
            int h = Hash3(src, pos);
            int candidate = head[h];
            head[h] = pos;

            int dist = pos - candidate;
            if (candidate >= 0 && dist > 0 && dist <= MaxDistance &&
                src[candidate] == src[pos] &&
                src[candidate + 1] == src[pos + 1] &&
                src[candidate + 2] == src[pos + 2])
            {
                int matchLen = MinMatch;
                while (pos + matchLen < src.Length && src[candidate + matchLen] == src[pos + matchLen])
                {
                    matchLen++;
                }

                EmitLiteralRun(dst, src.Slice(literalStart, pos - literalStart));
                EmitMatch(dst, dist, matchLen);

                pos += matchLen;
                literalStart = pos;
            }
            else
            {
                pos++;
            }
        }

        if (literalStart < src.Length)
        {
            EmitLiteralRun(dst, src.Slice(literalStart));
        }

        return dst.ToArray();
    }

    public static byte[] Decompress(ReadOnlySpan<byte> src, int expectedLength)
    {
        byte[] dst = new byte[expectedLength];
        int srcPos = 0;
        int dstPos = 0;

        while (srcPos < src.Length)
        {
            byte tag = src[srcPos++];
            if ((tag & 0x80) == 0)
            {
                // Literal run: 0xxxxxxx (length - 1 in low 7 bits, extended if 0x7F).
                int litLen = (tag & 0x7F) + 1;
                if ((tag & 0x7F) == 0x7F)
                {
                    litLen += ReadVarInt(src, ref srcPos);
                }

                src.Slice(srcPos, litLen).CopyTo(dst.AsSpan(dstPos));
                srcPos += litLen;
                dstPos += litLen;
            }
            else
            {
                // Match: 1xxxxxxx (length - MinMatch in low 7 bits) + 2-byte little-endian distance.
                int matchLen = (tag & 0x7F) + MinMatch;
                if ((tag & 0x7F) == 0x7F)
                {
                    matchLen += ReadVarInt(src, ref srcPos);
                }

                int dist = src[srcPos++] | (src[srcPos++] << 8);
                int copyPos = dstPos - dist;
                for (int i = 0; i < matchLen; i++)
                {
                    dst[dstPos++] = dst[copyPos + i];
                }
            }
        }

        return dst;
    }

    private static void EmitLiteralRun(List<byte> dst, ReadOnlySpan<byte> literals)
    {
        if (literals.IsEmpty)
        {
            return;
        }

        int lenMinusOne = literals.Length - 1;
        if (lenMinusOne < 0x7F)
        {
            dst.Add((byte)lenMinusOne);
        }
        else
        {
            dst.Add(0x7F);
            WriteVarInt(dst, lenMinusOne - 0x7F);
        }

        for (int i = 0; i < literals.Length; i++)
        {
            dst.Add(literals[i]);
        }
    }

    private static void EmitMatch(List<byte> dst, int dist, int matchLen)
    {
        int lenMinusMin = matchLen - MinMatch;
        if (lenMinusMin < 0x7F)
        {
            dst.Add((byte)(0x80 | lenMinusMin));
        }
        else
        {
            dst.Add(0xFF);
            WriteVarInt(dst, lenMinusMin - 0x7F);
        }

        dst.Add((byte)(dist & 0xFF));
        dst.Add((byte)(dist >> 8));
    }

    private static void WriteVarInt(List<byte> dst, int value)
    {
        while (value >= 0x80)
        {
            dst.Add((byte)((value & 0x7F) | 0x80));
            value >>= 7;
        }
        dst.Add((byte)value);
    }

    private static int ReadVarInt(ReadOnlySpan<byte> src, ref int pos)
    {
        int result = 0;
        int shift = 0;
        while (true)
        {
            byte b = src[pos++];
            result |= (b & 0x7F) << shift;
            if ((b & 0x80) == 0)
            {
                return result;
            }
            shift += 7;
        }
    }

    private static int Hash3(ReadOnlySpan<byte> s, int i)
    {
        uint v = (uint)(s[i] | (s[i + 1] << 8) | (s[i + 2] << 16));
        return (int)((v * 2654435761u) >> (32 - HashBits));
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
