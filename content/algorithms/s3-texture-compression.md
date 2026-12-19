---
title: "S3 Texture Compression"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A family of fixed-rate lossy block compression formats (DXTn / BCn) for GPU textures enabling constant-time random-access texel decoding."
tags: ["Algorithms", "Compression"]
keywords: ["S3 Texture Compression", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/s3-texture-compression.png"
    alt: "S3 Texture Compression algorithm thumbnail"
---

**S3 Texture Compression (S3TC)**—also known as **DXTn**, **DXTC**, or **Block Compression (BCn)**—is a family of fixed-rate, lossy image compression algorithms designed for hardware-accelerated 3D graphics. Unlike variable-length codecs such as JPEG or PNG, S3TC compresses each $4 \times 4$ block of texels into a fixed-size $64$-bit or $128$-bit packet, allowing GPUs to compute the memory address of any texel in $O(1)$ time and decompress it on the fly.

---

## Block Format Overview

{{< algo-sim algo="s3-texture-compression" family="compression" gif="../../algorithms/gifs/s3-texture-compression.gif" alt="Step-by-step visualization of S3 Texture Compression" >}}

| Format | Direct3D | Block Size | Bits/Pixel | Ratio (vs. 32-bit RGBA) | Best Suited For |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **DXT1** | BC1 | 64 bits | 4 bpp | 8:1 (6:1 vs. 24-bit RGB) | Opaque RGB or 1-bit punch-through alpha |
| **DXT2 / DXT3** | BC2 | 128 bits | 8 bpp | 4:1 | Sharp alpha transitions (4-bit explicit alpha) |
| **DXT4 / DXT5** | BC3 | 128 bits | 8 bpp | 4:1 | Smooth alpha gradients (interpolated 3-bit alpha) |
| **BC4** | BC4 | 64 bits | 4 bpp | — | Single-channel grayscale / height maps |
| **BC5** | BC5 | 128 bits | 8 bpp | — | Two-channel tangent-space normal maps |
| **BC6H** | BC6H | 128 bits | 8 bpp | 6:1 (vs. 48-bit float16) | HDR RGB (`float16`) textures |
| **BC7** | BC7 | 128 bits | 8 bpp | 4:1 | High-quality RGB/RGBA with multiple modes |

*(DXT2 and DXT4 store RGB premultiplied by alpha; DXT3 and DXT5 store un-premultiplied RGB.)*

---

## How DXT1 (BC1) Works

Each $4 \times 4$ block (16 pixels) is encoded in **8 bytes**:
1. Two 16-bit **RGB565** endpoint colors $c_0$ and $c_1$ (4 bytes total).
2. A $4 \times 4$ grid of **2-bit indices** (32 bits = 4 bytes), assigning each texel an index in $\{0, 1, 2, 3\}$.

The decoder reconstructs a 4-color local palette from $c_0$ and $c_1$ (compared as unsigned 16-bit integers):

- **If $c_0 > c_1$ (4-color opaque mode):**

$$c_2 = \frac{2}{3}c_0 + \frac{1}{3}c_1, \qquad c_3 = \frac{1}{3}c_0 + \frac{2}{3}c_1$$

- **If $c_0 \le c_1$ (3-color + 1-bit alpha mode):**

$$c_2 = \frac{1}{2}c_0 + \frac{1}{2}c_1, \qquad c_3 = (0, 0, 0, 0)\text{ (transparent black)}$$

### DXT5 (BC3) Alpha Interpolation

DXT5 prepends an 8-byte alpha block: two 8-bit alpha endpoints $\alpha_0, \alpha_1$ and 16 three-bit indices (48 bits).
- If $\alpha_0 > \alpha_1$, six intermediate values $\alpha_2 \dots \alpha_7$ are linearly interpolated as $\frac{7-k}{7}\alpha_0 + \frac{k}{7}\alpha_1$ for $k = 1 \dots 6$.
- If $\alpha_0 \le \alpha_1$, four intermediate values $\alpha_2 \dots \alpha_5$ are interpolated with denominator $5$, while $\alpha_6 = 0$ and $\alpha_7 = 255$.

---

## C# Implementation: DXT1 (BC1) Block Codec

The following C# implementation provides both a **DXT1 4×4 block decoder** and a **bounding-box endpoint encoder** for 32-bit RGBA blocks.

```csharp
using System;

public static class Dxt1Codec
{
    public readonly record struct Rgba32(byte R, byte G, byte B, byte A);

    /// <summary>
    /// Encodes a 4x4 block of 16 RGBA32 pixels into an 8-byte DXT1 (BC1) block.
    /// Uses min/max RGB565 bounding-box endpoints with a 4-color ramp.
    /// </summary>
    public static void EncodeBlock(ReadOnlySpan<Rgba32> pixels16, Span<byte> outBlock8)
    {
        if (pixels16.Length < 16 || outBlock8.Length < 8)
            throw new ArgumentException("Expected 16 pixels and 8 output bytes.");

        byte minR = 255, minG = 255, minB = 255;
        byte maxR = 0, maxG = 0, maxB = 0;

        for (int i = 0; i < 16; i++)
        {
            var p = pixels16[i];
            if (p.R < minR) minR = p.R; if (p.R > maxR) maxR = p.R;
            if (p.G < minG) minG = p.G; if (p.G > maxG) maxG = p.G;
            if (p.B < minB) minB = p.B; if (p.B > maxB) maxB = p.B;
        }

        ushort c0 = PackRgb565(maxR, maxG, maxB);
        ushort c1 = PackRgb565(minR, minG, minB);

        if (c0 < c1) (c0, c1) = (c1, c0);

        Span<Rgba32> palette = stackalloc Rgba32[4];
        BuildPalette(c0, c1, palette);

        uint indices = 0;
        for (int i = 0; i < 16; i++)
        {
            uint bestIdx = 0;
            int bestDist = int.MaxValue;
            var p = pixels16[i];

            for (uint k = 0; k < 4; k++)
            {
                int dr = p.R - palette[(int)k].R;
                int dg = p.G - palette[(int)k].G;
                int db = p.B - palette[(int)k].B;
                int dist = dr * dr + dg * dg + db * db;
                if (dist < bestDist)
                {
                    bestDist = dist;
                    bestIdx = k;
                }
            }

            indices |= bestIdx << (2 * i);
        }

        outBlock8[0] = (byte)(c0 & 0xFF);
        outBlock8[1] = (byte)(c0 >> 8);
        outBlock8[2] = (byte)(c1 & 0xFF);
        outBlock8[3] = (byte)(c1 >> 8);
        outBlock8[4] = (byte)(indices & 0xFF);
        outBlock8[5] = (byte)((indices >> 8) & 0xFF);
        outBlock8[6] = (byte)((indices >> 16) & 0xFF);
        outBlock8[7] = (byte)((indices >> 24) & 0xFF);
    }

    /// <summary>
    /// Decodes an 8-byte DXT1 (BC1) block into 16 RGBA32 pixels (row-major 4x4).
    /// </summary>
    public static void DecodeBlock(ReadOnlySpan<byte> block8, Span<Rgba32> outPixels16)
    {
        if (block8.Length < 8 || outPixels16.Length < 16)
            throw new ArgumentException("Expected 8 input bytes and 16 output pixels.");

        ushort c0 = (ushort)(block8[0] | (block8[1] << 8));
        ushort c1 = (ushort)(block8[2] | (block8[3] << 8));

        Span<Rgba32> palette = stackalloc Rgba32[4];
        BuildPalette(c0, c1, palette);

        uint indices = (uint)(block8[4] | (block8[5] << 8) | (block8[6] << 16) | (block8[7] << 24));
        for (int i = 0; i < 16; i++)
        {
            int idx = (int)((indices >> (2 * i)) & 0b11);
            outPixels16[i] = palette[idx];
        }
    }

    private static void BuildPalette(ushort c0, ushort c1, Span<Rgba32> palette)
    {
        Rgba32 p0 = UnpackRgb565(c0);
        Rgba32 p1 = UnpackRgb565(c1);
        palette[0] = p0;
        palette[1] = p1;

        if (c0 > c1)
        {
            palette[2] = new Rgba32(
                (byte)((2 * p0.R + p1.R) / 3),
                (byte)((2 * p0.G + p1.G) / 3),
                (byte)((2 * p0.B + p1.B) / 3),
                255);
            palette[3] = new Rgba32(
                (byte)((p0.R + 2 * p1.R) / 3),
                (byte)((p0.G + 2 * p1.G) / 3),
                (byte)((p0.B + 2 * p1.B) / 3),
                255);
        }
        else
        {
            palette[2] = new Rgba32(
                (byte)((p0.R + p1.R) / 2),
                (byte)((p0.G + p1.G) / 2),
                (byte)((p0.B + p1.B) / 2),
                255);
            palette[3] = new Rgba32(0, 0, 0, 0);
        }
    }

    private static ushort PackRgb565(byte r, byte g, byte b) =>
        (ushort)(((r >> 3) << 11) | ((g >> 2) << 5) | (b >> 3));

    private static Rgba32 UnpackRgb565(ushort c)
    {
        byte r5 = (byte)((c >> 11) & 0x1F);
        byte g6 = (byte)((c >> 5) & 0x3F);
        byte b5 = (byte)(c & 0x1F);
        return new Rgba32(
            (byte)((r5 << 3) | (r5 >> 2)),
            (byte)((g6 << 2) | (g6 >> 4)),
            (byte)((b5 << 3) | (b5 >> 2)),
            255);
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
