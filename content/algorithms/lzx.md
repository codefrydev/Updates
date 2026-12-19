---
title: "LZX"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "An LZ77-family compression algorithm combining a large sliding window, recent-offset cache, Huffman coding, and x86 E8 call translation."
tags: ["Algorithms", "Compression"]
keywords: ["LZX", "LZ77", "E8 filter", "CAB", "WIM", "CHM", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/lzx.png"
    alt: "LZX algorithm thumbnail"
---

**LZX** is an LZ77-based lossless compression algorithm invented by Jonathan Forbes and Tomi Poutanen in the mid-1990s. Originally released for the Amiga archiver of the same name, LZX was later adopted by Microsoft for Cabinet (`.cab`), Compressed HTML Help (`.chm`), Windows Imaging Format (`.wim`), and NTFS CompactOS compression.

## Key Enhancements Over DEFLATE

{{< algo-sim algo="lzx" family="compression" gif="../../algorithms/gifs/lzx.gif" alt="Step-by-step visualization of LZX" >}}

While DEFLATE is limited to a $32\text{ KiB}$ sliding window and encodes every match distance independently, LZX improves compression ratio on both general data and executable binaries through four mechanisms:

1. **Large Variable Sliding Window**: Amiga LZX used a $64\text{ KiB}$ window, while Microsoft LZX supports power-of-two windows from $32\text{ KiB}$ up to $2\text{ MiB}$.
2. **Recent-Offset LRU Queue (`R0`, `R1`, `R2`)**: LZX caches the three most recently used match offsets. When a match reuses one of these offsets (common in structured records and tables), it is encoded as a 2-bit slot reference rather than a full distance value.
3. **E8 Call-Instruction Preprocessing**: Before LZ77 matching, an optional filter scans x86 machine code for `0xE8` (`CALL rel32`) opcodes and converts their 32-bit relative displacements into absolute target addresses:

   $$\text{addr}_{\text{abs}} = \text{addr}_{\text{rel}} + \text{offset}$$

   Multiple calls to the same function now share identical operand bytes, dramatically increasing LZ77 match lengths in executables.
4. **Separate Huffman Trees & Chunk Resets**: LZX uses canonical Huffman trees for literals/match-headers, extra match lengths, and low-order offset alignment bits. In random-access formats like CHM, the stream resets every $64\text{ KiB}$ (and aligns to 16-bit boundaries every $32\text{ KiB}$) to enable seeking without decompressing from byte $0$.

## C# Implementation

The following C# implementation demonstrates LZX's two signature building blocks: reversible **E8 relative-to-absolute address translation** and **LZ77 compression with a 3-slot `R0`/`R1`/`R2` recent-offset cache**.

```csharp
using System;
using System.Buffers.Binary;
using System.Collections.Generic;

public static class LzxCoreCodec
{
    public readonly record struct Token(bool IsMatch, byte Literal, int Length, int OffsetOrSlot, bool UsesRecentSlot);

    /// <summary>
    /// Converts x86 0xE8 relative CALL operands to absolute addresses (forward) or back (inverse).
    /// </summary>
    public static void TransformE8(Span<byte> data, int fileSize, bool forward)
    {
        if (data.Length < 10)
        {
            return;
        }

        int limit = data.Length - 10;
        for (int i = 0; i <= limit; i++)
        {
            if (data[i] != 0xE8)
            {
                continue;
            }

            int val = BinaryPrimitives.ReadInt32LittleEndian(data.Slice(i + 1, 4));
            if (forward)
            {
                if (val >= -i && val < fileSize - i)
                {
                    int abs = val >= 0 ? val + i : val + fileSize;
                    BinaryPrimitives.WriteInt32LittleEndian(data.Slice(i + 1, 4), abs);
                }
            }
            else
            {
                if (val >= 0 && val < fileSize)
                {
                    int rel = val < i ? val - fileSize : val - i;
                    BinaryPrimitives.WriteInt32LittleEndian(data.Slice(i + 1, 4), rel);
                }
            }

            i += 4;
        }
    }

    public static List<Token> CompressWithRecentOffsets(ReadOnlySpan<byte> input, int windowSize = 32768)
    {
        var tokens = new List<Token>();
        int[] recent = { 1, 1, 1 }; // R0, R1, R2
        int pos = 0;

        while (pos < input.Length)
        {
            int bestLen = 0;
            int bestOffset = 0;
            int startMin = Math.Max(0, pos - windowSize);

            for (int start = pos - 1; start >= startMin; start--)
            {
                int len = 0;
                while (pos + len < input.Length && input[start + len] == input[pos + len])
                {
                    len++;
                }

                if (len > bestLen)
                {
                    bestLen = len;
                    bestOffset = pos - start;
                }
            }

            if (bestLen >= 3)
            {
                int slot = Array.IndexOf(recent, bestOffset);
                if (slot >= 0)
                {
                    tokens.Add(new Token(true, 0, bestLen, slot, true));
                    // Swap matched slot with R0.
                    (recent[0], recent[slot]) = (recent[slot], recent[0]);
                }
                else
                {
                    tokens.Add(new Token(true, 0, bestLen, bestOffset, false));
                    recent[2] = recent[1];
                    recent[1] = recent[0];
                    recent[0] = bestOffset;
                }

                pos += bestLen;
            }
            else
            {
                tokens.Add(new Token(false, input[pos], 1, 0, false));
                pos++;
            }
        }

        return tokens;
    }

    public static byte[] DecompressWithRecentOffsets(IEnumerable<Token> tokens)
    {
        var output = new List<byte>();
        int[] recent = { 1, 1, 1 };

        foreach (Token token in tokens)
        {
            if (!token.IsMatch)
            {
                output.Add(token.Literal);
                continue;
            }

            int offset;
            if (token.UsesRecentSlot)
            {
                int slot = token.OffsetOrSlot;
                offset = recent[slot];
                (recent[0], recent[slot]) = (recent[slot], recent[0]);
            }
            else
            {
                offset = token.OffsetOrSlot;
                recent[2] = recent[1];
                recent[1] = recent[0];
                recent[0] = offset;
            }

            int copyStart = output.Count - offset;
            for (int i = 0; i < token.Length; i++)
            {
                output.Add(output[copyStart + i]);
            }
        }

        return output.ToArray();
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
