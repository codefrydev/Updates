---
title: "Portable Network Graphics"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "PNG lossless raster image format: chunk structure, scanline filtering, DEFLATE compression, and a C# PNG header/chunk reader."
tags: ["Algorithms", "Compression", "Graphics"]
keywords: ["PNG", "Portable Network Graphics", "DEFLATE", "IHDR", "C#"]
cover:
    image: "algorithms/covers/portable-network-graphics.png"
    alt: "Portable Network Graphics algorithm thumbnail"
---

**Portable Network Graphics (PNG)** is a lossless raster-graphics file format supporting palette-based, grayscale, and RGBA truecolor images using **DEFLATE** compression and predictive scanline filtering.

## Format Structure

{{< algo-sim algo="portable-network-graphics" family="compression" gif="../../algorithms/gifs/portable-network-graphics.gif" alt="Step-by-step visualization of Portable Network Graphics" >}}

Every PNG file begins with the 8-byte signature `89 50 4E 47 0D 0A 1A 0A`, followed by self-describing **chunks**:

1. **Length** (4 bytes, big-endian): Byte length of the chunk data.
2. **Chunk Type** (4 ASCII bytes): e.g., `IHDR` (image header), `PLTE` (palette), `IDAT` (compressed pixel data), `IEND` (end marker).
3. **Chunk Data** (`Length` bytes).
4. **CRC-32** (4 bytes): Checksum over `Chunk Type + Chunk Data`.

## Compression Pipeline

1. **Scanline Filtering**: Before compression, each scanline is transformed using one of 5 predictors (`None`, `Sub`, `Up`, `Average`, `Paeth`) to make byte differences cluster near zero.
2. **DEFLATE**: Filtered scanlines are compressed into `IDAT` chunks using LZ77 + Huffman coding.
3. **Adam7 Interlacing** (optional): 7-pass progressive rendering order.

## C# Implementation (PNG Chunk & `IHDR` Reader)

```csharp
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Text;

public static class PngInspector
{
    private static ReadOnlySpan<byte> Signature => new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

    public sealed record PngInfo(int Width, int Height, byte BitDepth, byte ColorType, List<(string Type, int Length)> Chunks);

    public static PngInfo ReadInfo(ReadOnlySpan<byte> pngBytes)
    {
        if (pngBytes.Length < 8 || !pngBytes.Slice(0, 8).SequenceEqual(Signature))
            throw new FormatException("Invalid PNG signature.");

        int offset = 8;
        int width = 0, height = 0;
        byte bitDepth = 0, colorType = 0;
        var chunks = new List<(string, int)>();

        while (offset + 12 <= pngBytes.Length)
        {
            int length = BinaryPrimitives.ReadInt32BigEndian(pngBytes.Slice(offset, 4));
            string type = Encoding.ASCII.GetString(pngBytes.Slice(offset + 4, 4));
            var data = pngBytes.Slice(offset + 8, length);

            chunks.Add((type, length));

            if (type == "IHDR" && length >= 13)
            {
                width = BinaryPrimitives.ReadInt32BigEndian(data.Slice(0, 4));
                height = BinaryPrimitives.ReadInt32BigEndian(data.Slice(4, 4));
                bitDepth = data[8];
                colorType = data[9];
            }

            offset += 12 + length;
            if (type == "IEND") break;
        }

        return new PngInfo(width, height, bitDepth, colorType, chunks);
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
