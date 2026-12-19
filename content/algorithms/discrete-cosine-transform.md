---
title: "Discrete cosine transform"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A real-valued Fourier-related transform (DCT-II / IDCT-III) with strong energy compaction, foundational to JPEG, MPEG, H.26x, and MDCT audio codecs."
tags: ["Algorithms", "Numerical"]
keywords: ["Discrete cosine transform", "Algorithms", "Numerical"]
cover:
    image: "algorithms/covers/discrete-cosine-transform.png"
    alt: "Discrete cosine transform algorithm thumbnail"
---

The **Discrete Cosine Transform (DCT)** expresses a finite sequence of real numbers as a weighted sum of cosine basis functions oscillating at distinct frequencies. Unlike the Discrete Fourier Transform (DFT), which uses complex exponentials and implies a periodic extension (often introducing jump discontinuities at block boundaries), the DCT uses only real arithmetic and implies an **even-symmetric** boundary extension. That smoothness concentrates most signal energy into a handful of low-frequency coefficients—a property called **energy compaction** that underpins JPEG, MPEG, H.264/HEVC, and (via the overlapping MDCT) MP3, AAC, and Opus.

## Orthonormal DCT-II and Inverse (DCT-III)

{{< algo-sim algo="discrete-cosine-transform" family="numerical" gif="../../algorithms/gifs/discrete-cosine-transform.gif" alt="Step-by-step visualization of Discrete cosine transform" >}}

Among the eight standard DCT variants, **DCT-II** is the standard forward transform and **DCT-III** is its inverse (**IDCT**). For an input sequence $x_0, x_1, \dots, x_{N-1}$, the orthonormal 1D DCT-II is:

$$X_k = \alpha_k \sum_{n=0}^{N-1} x_n \cos\left(\frac{\pi}{N}\left(n + \frac{1}{2}\right)k\right), \qquad k = 0, \dots, N-1$$

where the normalization factor $\alpha_k$ makes the transform matrix orthogonal ($\mathbf{C}^{-1} = \mathbf{C}^T$):

$$\alpha_k = \begin{cases} \sqrt{\frac{1}{N}} & k = 0 \cr \sqrt{\frac{2}{N}} & k > 0 \end{cases}$$

The inverse transform (orthonormal DCT-III) reconstructs $x_n$ exactly:

$$x_n = \sum_{k=0}^{N-1} \alpha_k X_k \cos\left(\frac{\pi}{N}\left(n + \frac{1}{2}\right)k\right), \qquad n = 0, \dots, N-1$$

### 2D Separable DCT

For an $N \times N$ image block (such as $8 \times 8$ in JPEG), the 2D DCT-II is separable: apply the 1D DCT-II to every row, then apply the 1D DCT-II to every column. The $(0, 0)$ coefficient is the **DC** (mean intensity) term, while increasing $(k_1, k_2)$ indices represent higher spatial frequencies.

## Complexity and Trade-offs

- **Direct evaluation**: $O(N^2)$ for 1D, and $O(N^3)$ for 2D via row-column separation (already fast for fixed $8 \times 8$ blocks).
- **Fast Cosine Transform (FCT)**: Factoring the cosine matrix like a Cooley–Tukey FFT reduces 1D complexity to $O(N \log N)$ and 2D complexity to $O(N^2 \log N)$.
- **Trade-offs**: Quantizing high-frequency DCT coefficients yields high compression ratios, but aggressive quantization on independent blocks produces visible **blocking artifacts** and ringing ("mosquito noise") near sharp edges.

## C# Implementation

```csharp
using System;

public static class DiscreteCosineTransform
{
    public static double[] Forward1D(ReadOnlySpan<double> input)
    {
        int n = input.Length;
        double[] output = new double[n];
        double factor0 = Math.Sqrt(1.0 / n);
        double factorK = Math.Sqrt(2.0 / n);

        for (int k = 0; k < n; k++)
        {
            double sum = 0.0;
            for (int i = 0; i < n; i++)
            {
                sum += input[i] * Math.Cos(Math.PI * (i + 0.5) * k / n);
            }
            output[k] = (k == 0 ? factor0 : factorK) * sum;
        }

        return output;
    }

    public static double[] Inverse1D(ReadOnlySpan<double> coeffs)
    {
        int n = coeffs.Length;
        double[] output = new double[n];
        double factor0 = Math.Sqrt(1.0 / n);
        double factorK = Math.Sqrt(2.0 / n);

        for (int i = 0; i < n; i++)
        {
            double sum = factor0 * coeffs[0];
            for (int k = 1; k < n; k++)
            {
                sum += factorK * coeffs[k] * Math.Cos(Math.PI * (i + 0.5) * k / n);
            }
            output[i] = sum;
        }

        return output;
    }

    /// <summary>
    /// Separable 2D orthonormal DCT-II on an N x N block.
    /// </summary>
    public static double[,] Forward2D(double[,] block)
    {
        int rows = block.GetLength(0);
        int cols = block.GetLength(1);
        double[,] temp = new double[rows, cols];
        double[,] result = new double[rows, cols];

        double[] rowBuf = new double[cols];
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++) rowBuf[c] = block[r, c];
            double[] transformed = Forward1D(rowBuf);
            for (int c = 0; c < cols; c++) temp[r, c] = transformed[c];
        }

        double[] colBuf = new double[rows];
        for (int c = 0; c < cols; c++)
        {
            for (int r = 0; r < rows; r++) colBuf[r] = temp[r, c];
            double[] transformed = Forward1D(colBuf);
            for (int r = 0; r < rows; r++) result[r, c] = transformed[r];
        }

        return result;
    }

    public static double[,] Inverse2D(double[,] coeffs)
    {
        int rows = coeffs.GetLength(0);
        int cols = coeffs.GetLength(1);
        double[,] temp = new double[rows, cols];
        double[,] result = new double[rows, cols];

        double[] rowBuf = new double[cols];
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++) rowBuf[c] = coeffs[r, c];
            double[] restored = Inverse1D(rowBuf);
            for (int c = 0; c < cols; c++) temp[r, c] = restored[c];
        }

        double[] colBuf = new double[rows];
        for (int c = 0; c < cols; c++)
        {
            for (int r = 0; r < rows; r++) colBuf[r] = temp[r, c];
            double[] restored = Inverse1D(colBuf);
            for (int r = 0; r < rows; r++) result[r, c] = restored[r];
        }

        return result;
    }

    public static void Main()
    {
        double[] signal = { 10, 12, 15, 19, 22, 24, 25, 25 };
        double[] dct = Forward1D(signal);
        double[] reconstructed = Inverse1D(dct);

        Console.WriteLine("DCT-II:        " + string.Join(", ", Array.ConvertAll(dct, v => v.ToString("F2"))));
        Console.WriteLine("Reconstructed: " + string.Join(", ", Array.ConvertAll(reconstructed, v => v.ToString("F2"))));
    }
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})
