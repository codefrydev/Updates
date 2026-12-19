---
title: "LZJB"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A fast, lightweight LZ77-family lossless compression algorithm designed by Jeff Bonwick for ZFS."
tags: ["Algorithms", "Compression"]
keywords: ["LZJB", "ZFS", "LZRW1", "Lempel-Ziv", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/lzjb.png"
    alt: "LZJB algorithm thumbnail"
---

**LZJB** (Lempel–Ziv–Jeff Bonwick) is a fast, byte-oriented lossless compression algorithm created by Jeff Bonwick for Solaris crash dumps and the ZFS file system. Derived from Ross Williams's **LZRW1**, LZJB trades maximum compression ratio for high throughput, minimal memory footprint, and simplicity.

## How LZJB Works

{{< algo-sim algo="lzjb" family="compression" gif="../../algorithms/gifs/lzjb.gif" alt="Step-by-step visualization of LZJB" >}}

LZJB operates on fixed-size blocks and encodes a stream of **copymap** control bytes, each governing the next 8 items (from least-significant bit to most-significant bit):

- **Bit = `0` (Literal)**: Emit 1 raw byte.
- **Bit = `1` (Match)**: Emit a 2-byte big-endian back-reference `(len, offset)` representing a match of length $3$ to $66$ bytes at a backward distance of $1$ to $1023$ bytes:
  - Upper 6 bits of the 16-bit token: $\ell - \text{MATCH\_MIN}$ (where $\text{MATCH\_MIN} = 3$, $\text{MATCH\_MAX} = 66$).
  - Lower 10 bits of the 16-bit token: backward offset $d \in [1, 1023]$.

### Single-Probe Hash Match Finder

To keep compression $O(n)$ with tiny constant factors, LZJB maintains a small hash table (`lempel`, $256$ entries) mapping 3-byte prefixes to their most recent input offset:

$$h(s_0, s_1, s_2) = \left(\left(\text{seed} \gg 9\right) \oplus \text{seed}\right) \bmod 256, \quad \text{where } \text{seed} = (s_0 \ll 16) \mid (s_1 \ll 8) \mid s_2$$

Instead of searching a chain of candidates, LZJB checks only the single candidate stored at `lempel[h]`. If the candidate is within $1023$ bytes and shares at least $3$ bytes, a match is emitted; otherwise, a literal byte is written.

### Complexity and Trade-offs

| Metric | Value | Notes |
| :--- | :--- | :--- |
| Time | $O(n)$ | Single hash probe per input byte; zero-allocation decompression |
| Space | $O(1)$ | Fixed 256-entry hash table ($\approx 1\text{ KiB}$) during compression |
| Max lookback | $1023$ bytes | 10-bit offset field |
| Match length | $3$ to $66$ bytes | 6-bit length field |

Because of its $1023$-byte window and single-probe hash, LZJB is much faster than DEFLATE (`gzip`) while achieving moderate compression. In modern ZFS deployments, LZ4 has largely superseded LZJB for even better speed and ratio.

## C# Implementation

The following C# implementation matches the standard ZFS LZJB byte-stream format.

```csharp
using System;
using System.Collections.Generic;

public static class LzjbCodec
{
    private const int MatchBits = 6;
    private const int MatchMin = 3;
    private const int MatchMax = (1 << MatchBits) + (MatchMin - 1); // 66
    private const int OffsetMask = (1 << (16 - MatchBits)) - 1;     // 1023
    private const int LempelSize = 256;

    public static byte[] Compress(ReadOnlySpan<byte> src)
    {
        var dst = new List<byte>(src.Length);
        int[] lempel = new int[LempelSize];
        int srcPos = 0;
        byte copymask = 1 << 7;
        int copymapIndex = 0;

        while (srcPos < src.Length)
        {
            if ((copymask <<= 1) == 0)
            {
                copymask = 1;
                copymapIndex = dst.Count;
                dst.Add(0);
            }

            if (srcPos > src.Length - MatchMax)
            {
                dst.Add(src[srcPos++]);
                continue;
            }

            int hash = (src[srcPos] << 16) + (src[srcPos + 1] << 8) + src[srcPos + 2];
            hash += hash >> 9;
            hash += hash >> 5;
            hash &= LempelSize - 1;

            int offset = (srcPos - lempel[hash]) & OffsetMask;
            lempel[hash] = srcPos;
            int candidate = srcPos - offset;

            if (offset > 0 && candidate >= 0 &&
                src[candidate] == src[srcPos] &&
                src[candidate + 1] == src[srcPos + 1] &&
                src[candidate + 2] == src[srcPos + 2])
            {
                dst[copymapIndex] |= copymask;
                int mlen = MatchMin;
                while (mlen < MatchMax && srcPos + mlen < src.Length && src[candidate + mlen] == src[srcPos + mlen])
                {
                    mlen++;
                }

                dst.Add((byte)(((mlen - MatchMin) << (8 - MatchBits)) | (offset >> 8)));
                dst.Add((byte)(offset & 0xFF));
                srcPos += mlen;
            }
            else
            {
                dst.Add(src[srcPos++]);
            }
        }

        return dst.ToArray();
    }

    public static byte[] Decompress(ReadOnlySpan<byte> src, int expectedLength)
    {
        byte[] dst = new byte[expectedLength];
        int srcPos = 0;
        int dstPos = 0;
        byte copymap = 0;
        int copymask = 1 << 7;

        while (dstPos < expectedLength && srcPos < src.Length)
        {
            if ((copymask <<= 1) == (1 << 8))
            {
                copymask = 1;
                copymap = src[srcPos++];
            }

            if ((copymap & copymask) != 0)
            {
                int b0 = src[srcPos++];
                int b1 = src[srcPos++];
                int mlen = (b0 >> (8 - MatchBits)) + MatchMin;
                int offset = ((b0 << 8) | b1) & OffsetMask;
                int copyPos = dstPos - offset;

                if (copyPos < 0)
                {
                    throw new InvalidOperationException("Corrupt LZJB stream: invalid back-reference.");
                }

                for (int i = 0; i < mlen && dstPos < expectedLength; i++)
                {
                    dst[dstPos++] = dst[copyPos + i];
                }
            }
            else
            {
                dst[dstPos++] = src[srcPos++];
            }
        }

        return dst;
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
