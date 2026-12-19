---
title: "Fractal compression"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A lossy image compression technique that represents self-similar regions of an image as contractive affine transformations in a partitioned iterated function system."
tags: ["Algorithms", "Compression"]
keywords: ["Fractal compression", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/fractal-compression.png"
    alt: "Fractal compression algorithm thumbnail"
---

**Fractal compression** is a lossy image compression method based on the observation that natural images and textures often exhibit **local self-similarity**: small regions of an image closely resemble scaled, rotated, and brightness-adjusted versions of larger regions elsewhere in the same image. Instead of storing pixel values or frequency coefficients, the encoder stores a compact set of contractive mathematical mappings—called **fractal codes**—whose fixed point reconstructs the image.

## Mathematical Foundation: Iterated Function Systems

{{< algo-sim algo="fractal-compression" family="compression" gif="../../algorithms/gifs/fractal-compression.gif" alt="Step-by-step visualization of Fractal compression" >}}

An **Iterated Function System (IFS)** is a finite set of contraction mappings $\{f_1, f_2, \dots, f_N\}$ on a complete metric space (such as $\mathbb{R}^2$ for binary images or $\mathbb{R}^3$ for grayscale images $(x, y, u(x, y))$). A mapping $f_i$ is a contraction if there exists a constant $s_i \in [0, 1)$ such that:

$$d(f_i(p), f_i(q)) \le s_i \, d(p, q)$$

The **Hutchinson operator** combines all mappings:

$$H(A) = \bigcup_{i=1}^N f_i(A)$$

By the Banach fixed-point theorem, $H$ has a unique compact fixed point $S$ satisfying $H(S) = S$. Starting from *any* non-empty initial image $A_0$, iterating $A_{k+1} = H(A_k)$ converges to $S$.

## Partitioned Iterated Function Systems (PIFS)

Real-world images are rarely globally self-similar, so practical fractal codecs (introduced by Arnaud Jacquin, 1992) use a **Partitioned Iterated Function System (PIFS)** that models local self-similarity between blocks:

1. **Partition into range blocks:** Divide the image into non-overlapping **range blocks** $R_i$ of size $B \times B$ (or adaptively via a quadtree).
2. **Construct domain pool:** Collect overlapping **domain blocks** $D_j$ of size $2B \times 2B$ from the same image, and downsample each $D_j$ by a factor of $2$ (typically by $2 \times 2$ averaging) to match the $B \times B$ size of $R_i$.
3. **Best affine match:** For each range block $R_i$, search the domain pool (including $8$ dihedral symmetries: $4$ rotations $\times$ $2$ reflections) for the domain block $D_j$ and affine intensity transform:
   $$T(D_j) = s \cdot \text{Sym}(D_j) + o$$
   that minimizes the squared error $\lVert R_i - T(D_j) \rVert_2^2$, where $s$ is the contrast scale ($\lvert s \rvert < 1$ to ensure contractivity) and $o$ is the luminance offset.
4. **Store fractal code:** Output $(j, \text{symmetry}, s, o)$ for each range block $R_i$.

### Decoding

To decode, start with any arbitrary $W \times H$ image (e.g., all zeros or mid-gray) and repeatedly apply the stored transformations $R_i \leftarrow s_i \cdot \text{Sym}_i(\text{Downsample}(D_{j_i})) + o_i$ for $6$–$10$ iterations. Because the mappings are contractive, the image rapidly converges to the encoded approximation.

## Properties, Trade-offs, and Applications

- **Asymmetric complexity:** Encoding is slow—$O(N_R \cdot N_D)$ block comparisons in a naive search—whereas decoding is fast, requiring only a few passes of simple affine block copies.
- **Resolution independence:** Because the transformations are defined geometrically rather than on a fixed pixel grid, a fractal-compressed image can be decoded at a higher resolution (**fractal interpolation**), producing crisp synthetic edges without blurring, though it cannot invent true lost detail.
- **Comparison with DCT/Wavelets:** At moderate compression ratios (up to ~50:1), JPEG and JPEG 2000 generally match or outperform fractal compression with far faster encoding. Fractal compression is mainly of historical and theoretical interest, as well as specialized texture synthesis and high-ratio archival scenarios.

## C# Implementation

The following C# implementation demonstrates a complete PIFS fractal encoder and iterative decoder on a 2D grayscale image.

```csharp
using System;
using System.Collections.Generic;

public record FractalTransform(int DomainX, int DomainY, int Symmetry, double Scale, double Offset);

public static class FractalCodec
{
    public static List<FractalTransform> Encode(double[,] image, int rangeSize = 4, int domainStep = 4)
    {
        int height = image.GetLength(0);
        int width = image.GetLength(1);
        int domainSize = rangeSize * 2;
        var transforms = new List<FractalTransform>();

        for (int ry = 0; ry + rangeSize <= height; ry += rangeSize)
        {
            for (int rx = 0; rx + rangeSize <= width; rx += rangeSize)
            {
                double[,] range = ExtractBlock(image, rx, ry, rangeSize);
                double bestError = double.MaxValue;
                FractalTransform best = new(0, 0, 0, 0, 0);

                for (int dy = 0; dy + domainSize <= height; dy += domainStep)
                {
                    for (int dx = 0; dx + domainSize <= width; dx += domainStep)
                    {
                        double[,] downsampled = Downsample2x(image, dx, dy, rangeSize);

                        for (int sym = 0; sym < 8; sym++)
                        {
                            double[,] transformed = ApplySymmetry(downsampled, sym);
                            (double scale, double offset, double error) = FitAffine(transformed, range);

                            if (error < bestError)
                            {
                                bestError = error;
                                best = new FractalTransform(dx, dy, sym, scale, offset);
                            }
                        }
                    }
                }

                transforms.Add(best);
            }
        }

        return transforms;
    }

    public static double[,] Decode(List<FractalTransform> transforms, int width, int height, int rangeSize = 4, int iterations = 10)
    {
        var current = new double[height, width];
        int blocksPerRow = width / rangeSize;

        for (int iter = 0; iter < iterations; iter++)
        {
            var next = new double[height, width];
            for (int idx = 0; idx < transforms.Count; idx++)
            {
                FractalTransform t = transforms[idx];
                int rx = (idx % blocksPerRow) * rangeSize;
                int ry = (idx / blocksPerRow) * rangeSize;

                double[,] downsampled = Downsample2x(current, t.DomainX, t.DomainY, rangeSize);
                double[,] oriented = ApplySymmetry(downsampled, t.Symmetry);

                for (int y = 0; y < rangeSize; y++)
                {
                    for (int x = 0; x < rangeSize; x++)
                    {
                        double val = t.Scale * oriented[y, x] + t.Offset;
                        next[ry + y, rx + x] = Math.Clamp(val, 0.0, 255.0);
                    }
                }
            }
            current = next;
        }

        return current;
    }

    private static (double scale, double offset, double error) FitAffine(double[,] domain, double[,] range)
    {
        int n = domain.GetLength(0);
        int count = n * n;
        double sumD = 0, sumR = 0, sumDD = 0, sumDR = 0;

        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < n; x++)
            {
                double d = domain[y, x];
                double r = range[y, x];
                sumD += d;
                sumR += r;
                sumDD += d * d;
                sumDR += d * r;
            }
        }

        double denom = count * sumDD - sumD * sumD;
        double scale = Math.Abs(denom) < 1e-9 ? 0.0 : (count * sumDR - sumD * sumR) / denom;
        scale = Math.Clamp(scale, -0.95, 0.95); // Enforce contractivity
        double offset = (sumR - scale * sumD) / count;

        double error = 0;
        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < n; x++)
            {
                double diff = (scale * domain[y, x] + offset) - range[y, x];
                error += diff * diff;
            }
        }

        return (scale, offset, error);
    }

    private static double[,] ExtractBlock(double[,] img, int x0, int y0, int size)
    {
        var block = new double[size, size];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                block[y, x] = img[y0 + y, x0 + x];
        return block;
    }

    private static double[,] Downsample2x(double[,] img, int x0, int y0, int targetSize)
    {
        var block = new double[targetSize, targetSize];
        for (int y = 0; y < targetSize; y++)
            for (int x = 0; x < targetSize; x++)
                block[y, x] = 0.25 * (
                    img[y0 + 2 * y, x0 + 2 * x] +
                    img[y0 + 2 * y, x0 + 2 * x + 1] +
                    img[y0 + 2 * y + 1, x0 + 2 * x] +
                    img[y0 + 2 * y + 1, x0 + 2 * x + 1]);
        return block;
    }

    private static double[,] ApplySymmetry(double[,] block, int sym)
    {
        int n = block.GetLength(0);
        var result = new double[n, n];
        bool flip = (sym & 4) != 0;
        int rot = sym & 3;

        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < n; x++)
            {
                int sx = flip ? n - 1 - x : x;
                int sy = y;
                (int rx, int ry) = rot switch
                {
                    1 => (n - 1 - sy, sx),
                    2 => (n - 1 - sx, n - 1 - sy),
                    3 => (sy, n - 1 - sx),
                    _ => (sx, sy)
                };
                result[ry, rx] = block[y, x];
            }
        }
        return result;
    }
}

public static class Program
{
    public static void Main()
    {
        const int size = 16;
        var image = new double[size, size];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                image[y, x] = ((x + y) * 15) % 256;

        List<FractalTransform> codes = FractalCodec.Encode(image, rangeSize: 4, domainStep: 4);
        double[,] decoded = FractalCodec.Decode(codes, size, size, rangeSize: 4, iterations: 12);

        double mse = 0;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                mse += Math.Pow(image[y, x] - decoded[y, x], 2);
        mse /= (size * size);

        Console.WriteLine($"Encoded {codes.Count} range blocks. Reconstruction MSE: {mse:F2}");
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
