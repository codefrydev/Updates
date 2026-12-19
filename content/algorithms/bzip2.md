---
title: "Bzip2"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "bzip2 is a block-sorting lossless compression algorithm and file format combining RLE, Burrows–Wheeler transform, Move-to-Front, and multi-table Huffman coding."
tags: ["Algorithms", "Compression"]
keywords: ["bzip2", "Burrows–Wheeler transform", "Move-to-Front", "Huffman coding", "Compression"]
cover:
    image: "algorithms/covers/bzip2.png"
    alt: "Bzip2 algorithm thumbnail"
---

**bzip2** is a lossless data compression algorithm and file format (`.bz2`) designed by Julian Seward. Unlike dictionary-based compressors such as `gzip` (DEFLATE), `bzip2` processes data in independent blocks of $100\text{–}900\,\text{kB}$ using a **Burrows–Wheeler transform (BWT)** pipeline. It typically achieves higher compression ratios than DEFLATE on text and structured data, at the cost of slower compression speed and higher memory usage.

## Compression Pipeline

{{< algo-sim algo="bzip2" family="compression" gif="../../algorithms/gifs/bzip2.gif" alt="Step-by-step visualization of Bzip2" >}}

During compression, each block passes through the following stages (decompression executes them in reverse):

1. **Initial Run-Length Encoding (RLE1)**: Any run of $4$ to $255$ identical bytes is replaced by the first $4$ bytes followed by a repeat-count byte in $[0, 251]$.
2. **Burrows–Wheeler Transform (BWT)**: The block is sorted by its cyclic rotations, producing a permutation of the same length with long runs of identical bytes, plus a 24-bit `origPtr` index for inversion.
3. **Move-to-Front (MTF) Transform**: Each byte is replaced by its current index in a 256-entry list, and that byte is moved to index $0$. Repeated bytes from the BWT become runs of `0`s.
4. **Zero Run-Length Encoding (RLE2 with `RUNA` / `RUNB`)**: Runs of `0`s from MTF are encoded using two special symbols, `RUNA` (value $0$) and `RUNB` (value $1$), in **bijective base-2** numeration. If the $k$-th symbol ($k \ge 0$) in a run is $d_k \in \{\text{RUNA}, \text{RUNB}\}$, the run length $L$ is:
   $$L = \sum_{k=0}^{m-1} c_k \cdot 2^k, \quad c_k = \begin{cases} 1 & \text{if } d_k = \text{RUNA} \cr 2 & \text{if } d_k = \text{RUNB} \end{cases}$$
   Because `0` is never emitted directly, MTF indices $1 \dots 255$ map to symbol values $2 \dots 256$ (or $2 \dots n$ for $n$ distinct bytes), and the end-of-block marker `EOB` takes $n+1$.
5. **Multi-Table Canonical Huffman Coding**: Up to $2\text{–}6$ Huffman tables are constructed per block. Every $50$ symbols, the encoder selects the best-fitting table using a zero-terminated unary selector into an MTF list of tables. Code bit-lengths are delta-encoded, and active byte values are stored using a sparse $16 \times 16$ bitmap.

## Stream & Block Format

A `.bz2` stream is bit-aligned with no inter-block byte padding:

- **Stream Header** (4 bytes): Magic `'B'`, `'Z'`, version `'h'` (Huffman), and block-size digit `'1'`–`'9'` ($100\text{–}900\,\text{kB}$).
- **Compressed Blocks**: Each begins with the 48-bit magic `0x314159265359` (BCD digits of $\pi$), a 32-bit block CRC, `origPtr`, sparse symbol bitmap, Huffman tables/selectors, and the Huffman-coded bitstream.
- **End-of-Stream Marker**: 48-bit magic `0x177245385090` (BCD digits of $\sqrt{\pi}$) followed by a 32-bit combined stream CRC.

## Complexity & Trade-offs

| Property | `bzip2` | `DEFLATE` (`gzip`) | `LZMA` (`xz`) |
| --- | --- | --- | --- |
| Compression Ratio | High (strong on text) | Moderate | Very High |
| Compression Speed | Slow | Fast | Very Slow |
| Decompression Speed | Moderate | Very Fast | Fast |
| Memory Usage | $O(\text{block size})$ ($\le 900\,\text{kB}$ block) | Low ($\sim 32\,\text{kB}$ window) | High (MBs dictionary) |

- **Parallelism & Recovery**: Because each block is self-contained (with its own CRC and Huffman tables), multi-threaded implementations (`pbzip2`, `lbzip2`) and cluster frameworks (Hadoop, Spark) can split and decompress `.bz2` files in parallel, and `bzip2recover` can salvage undamaged blocks from corrupted archives.

## C# Implementation

The following C# implementation demonstrates `bzip2`'s RLE1 stage, Move-to-Front transform, and bijective base-2 `RUNA`/`RUNB` zero-run encoding and decoding.

```csharp
using System;
using System.Collections.Generic;

public static class Bzip2PipelineStages
{
    public const int RunA = 0;
    public const int RunB = 1;

    // Stage 1: RLE1 (runs of 4..255 identical bytes -> 4 copies + count)
    public static byte[] EncodeRle1(ReadOnlySpan<byte> input)
    {
        var output = new List<byte>(input.Length);
        int i = 0;
        while (i < input.Length)
        {
            byte b = input[i];
            int run = 1;
            while (i + run < input.Length && input[i + run] == b && run < 255)
                run++;

            int emit = Math.Min(run, 4);
            for (int k = 0; k < emit; k++)
                output.Add(b);

            if (run >= 4)
                output.Add((byte)(run - 4));

            i += run;
        }
        return output.ToArray();
    }

    public static byte[] DecodeRle1(ReadOnlySpan<byte> input)
    {
        var output = new List<byte>(input.Length);
        int i = 0;
        while (i < input.Length)
        {
            byte b = input[i];
            int run = 1;
            while (i + run < input.Length && input[i + run] == b && run < 4)
                run++;

            for (int k = 0; k < run; k++)
                output.Add(b);

            i += run;
            if (run == 4 && i < input.Length)
            {
                int extra = input[i++];
                for (int k = 0; k < extra; k++)
                    output.Add(b);
            }
        }
        return output.ToArray();
    }

    // Stages 3 & 4: Move-to-Front + bijective base-2 RUNA/RUNB zero-run encoding
    public static int[] EncodeMtfWithZeroRuns(ReadOnlySpan<byte> bwtBlock, byte[] alphabet)
    {
        byte[] mtf = (byte[])alphabet.Clone();
        var symbols = new List<int>(bwtBlock.Length);
        int zeroRun = 0;

        foreach (byte b in bwtBlock)
        {
            int idx = Array.IndexOf(mtf, b);
            if (idx < 0)
                throw new ArgumentException("Byte not present in alphabet.");

            if (idx == 0)
            {
                zeroRun++;
            }
            else
            {
                FlushZeroRun(zeroRun, symbols);
                zeroRun = 0;

                // Move mtf[idx] to front
                for (int j = idx; j > 0; j--)
                    mtf[j] = mtf[j - 1];
                mtf[0] = b;

                symbols.Add(idx + 1); // Shift non-zero MTF indices by +1
            }
        }

        FlushZeroRun(zeroRun, symbols);
        symbols.Add(alphabet.Length + 1); // End-of-block (EOB)
        return symbols.ToArray();
    }

    public static byte[] DecodeMtfWithZeroRuns(ReadOnlySpan<int> symbols, byte[] alphabet)
    {
        byte[] mtf = (byte[])alphabet.Clone();
        var output = new List<byte>();
        int eob = alphabet.Length + 1;
        int i = 0;

        while (i < symbols.Length)
        {
            int sym = symbols[i];
            if (sym == eob)
                break;

            if (sym == RunA || sym == RunB)
            {
                int runLength = 0;
                int power = 1;
                while (i < symbols.Length && (symbols[i] == RunA || symbols[i] == RunB))
                {
                    runLength += (symbols[i] == RunA ? 1 : 2) * power;
                    power <<= 1;
                    i++;
                }

                for (int k = 0; k < runLength; k++)
                    output.Add(mtf[0]);
            }
            else
            {
                int idx = sym - 1;
                byte b = mtf[idx];
                for (int j = idx; j > 0; j--)
                    mtf[j] = mtf[j - 1];
                mtf[0] = b;

                output.Add(b);
                i++;
            }
        }

        return output.ToArray();
    }

    private static void FlushZeroRun(int runLength, List<int> symbols)
    {
        while (runLength > 0)
        {
            runLength--;
            symbols.Add((runLength & 1) == 0 ? RunA : RunB);
            runLength >>= 1;
        }
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
