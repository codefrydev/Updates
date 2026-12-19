---
title: "Adam7 algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Adam7 is a 2D progressive interlacing algorithm used in PNG images that partitions a raster image into seven subimages across an 8x8 repeating grid."
tags: ["Algorithms", "Compression"]
keywords: ["Adam7 algorithm", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/adam7-algorithm.png"
    alt: "Adam7 algorithm algorithm thumbnail"
---

**Adam7** is a two-dimensional progressive interlacing algorithm used in the Portable Network Graphics (PNG) format. Named after Adam M. Costello (who proposed it in 1995) and its seven passes, it partitions a raster image into seven disjoint subimages by tiling an $8 \times 8$ pass-assignment matrix across the image.

By transmitting and decoding the subimages in pass order ($1$ through $7$), a decoder can render a coarse full-frame preview after receiving only $1/64$ ($1.5625\%$) of the pixels, and refine it progressively in both horizontal and vertical dimensions.

## The $8 \times 8$ Interlacing Pattern

{{< algo-sim algo="adam7-algorithm" family="compression" gif="../../algorithms/gifs/adam7-algorithm.gif" alt="Step-by-step visualization of Adam7 algorithm" >}}

Every pixel at coordinates $(x, y)$ belongs to pass $M[y \bmod 8][x \bmod 8]$, where $M$ is the $8 \times 8$ matrix:

$$
M = \begin{pmatrix}
1 & 6 & 4 & 6 & 2 & 6 & 4 & 6 \cr
7 & 7 & 7 & 7 & 7 & 7 & 7 & 7 \cr
5 & 6 & 5 & 6 & 5 & 6 & 5 & 6 \cr
7 & 7 & 7 & 7 & 7 & 7 & 7 & 7 \cr
3 & 6 & 4 & 6 & 3 & 6 & 4 & 6 \cr
7 & 7 & 7 & 7 & 7 & 7 & 7 & 7 \cr
5 & 6 & 5 & 6 & 5 & 6 & 5 & 6 \cr
7 & 7 & 7 & 7 & 7 & 7 & 7 & 7
\end{pmatrix}
$$

Each pass $p \in \{1, \dots, 7\}$ forms a rectangular grid of pixels defined by a starting offset $(x_0, y_0)$ and a stride $(\Delta x, \Delta y)$:

| Pass | Offset $(x_0, y_0)$ | Stride $(\Delta x, \Delta y)$ | Pixels per $8 \times 8$ block | Cumulative pixels |
| :--- | :--- | :--- | :--- | :--- |
| 1 | $(0, 0)$ | $(8, 8)$ | $1$ | $1.5625\%$ ($1/64$) |
| 2 | $(4, 0)$ | $(8, 8)$ | $1$ | $3.125\%$ ($2/64$) |
| 3 | $(0, 4)$ | $(4, 8)$ | $2$ | $6.25\%$ ($4/64$) |
| 4 | $(2, 0)$ | $(4, 4)$ | $4$ | $12.5\%$ ($8/64$) |
| 5 | $(0, 2)$ | $(2, 4)$ | $8$ | $25.0\%$ ($16/64$) |
| 6 | $(1, 0)$ | $(2, 2)$ | $16$ | $50.0\%$ ($32/64$) |
| 7 | $(0, 1)$ | $(1, 2)$ | $32$ | $100.0\%$ ($64/64$) |

For an image of width $W$ and height $H$, pass $p$ contains:

$$
W_p = \left\lceil \frac{W - x_0}{\Delta x} \right\rceil, \qquad H_p = \left\lceil \frac{H - y_0}{\Delta y} \right\rceil
$$

pixels (if $x_0 \ge W$ or $y_0 \ge H$, the pass is empty and omitted).

## Properties and Trade-offs

- **2D vs. 1D interlacing**: Unlike GIF's 4-pass vertical-only interlacing (which transmits full-width rows starting at $12.5\%$ of the image), Adam7 subdivides both axes. Early passes have $1:1$ or $2:1$ aspect ratios, allowing viewers to use nearest-neighbor block fill or bicubic interpolation for a recognizable preview much sooner.
- **Complexity**: Interlacing and deinterlacing visit each pixel exactly once, running in $\Theta(W \cdot H)$ time and $\Theta(W \cdot H)$ space for the image buffer.
- **Compression trade-off**: Splitting an image into seven smaller subimages reduces spatial correlation between adjacent pixels in early passes and adds per-scanline filter-type overhead in PNG. As a result, Adam7-interlaced PNGs are typically $5\%$–$15\%$ larger than non-interlaced PNGs of the same image.

## C# Implementation

The following self-contained C# implementation partitions a 2D pixel array into the seven Adam7 passes and reconstructs the image from those passes.

```csharp
using System;
using System.Collections.Generic;

public static class Adam7
{
    public readonly record struct PassSpec(int X0, int Y0, int XStep, int YStep);

    public static readonly PassSpec[] Passes =
    {
        new(0, 0, 8, 8), // Pass 1
        new(4, 0, 8, 8), // Pass 2
        new(0, 4, 4, 8), // Pass 3
        new(2, 0, 4, 4), // Pass 4
        new(0, 2, 2, 4), // Pass 5
        new(1, 0, 2, 2), // Pass 6
        new(0, 1, 1, 2), // Pass 7
    };

    public static List<int[,]> Interlace(int[,] image)
    {
        int height = image.GetLength(0);
        int width = image.GetLength(1);
        var subimages = new List<int[,]>(Passes.Length);

        foreach (var pass in Passes)
        {
            if (pass.X0 >= width || pass.Y0 >= height)
            {
                subimages.Add(new int[0, 0]);
                continue;
            }

            int passWidth = (width - pass.X0 + pass.XStep - 1) / pass.XStep;
            int passHeight = (height - pass.Y0 + pass.YStep - 1) / pass.YStep;
            var sub = new int[passHeight, passWidth];

            for (int py = 0, y = pass.Y0; y < height; py++, y += pass.YStep)
            {
                for (int px = 0, x = pass.X0; x < width; px++, x += pass.XStep)
                {
                    sub[py, px] = image[y, x];
                }
            }

            subimages.Add(sub);
        }

        return subimages;
    }

    public static int[,] Deinterlace(IReadOnlyList<int[,]> subimages, int width, int height)
    {
        if (subimages.Count != Passes.Length)
            throw new ArgumentException($"Expected {Passes.Length} passes.", nameof(subimages));

        var output = new int[height, width];

        for (int p = 0; p < Passes.Length; p++)
        {
            var pass = Passes[p];
            var sub = subimages[p];
            int passHeight = sub.GetLength(0);
            int passWidth = sub.GetLength(1);

            for (int py = 0; py < passHeight; py++)
            {
                int y = pass.Y0 + py * pass.YStep;
                for (int px = 0; px < passWidth; px++)
                {
                    int x = pass.X0 + px * pass.XStep;
                    output[y, x] = sub[py, px];
                }
            }
        }

        return output;
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
