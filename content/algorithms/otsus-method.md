---
title: "Otsu's method"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Otsu's method is an automatic image thresholding algorithm that selects an optimal intensity threshold by maximizing inter-class variance."
tags: ["Algorithms", "Numerical"]
keywords: ["Otsu's method", "Algorithms", "Numerical"]
cover:
    image: "algorithms/covers/otsus-method.png"
    alt: "Otsu's method algorithm thumbnail"
---

Otsu's method is an automatic global thresholding algorithm used in computer vision and image processing to convert a grayscale image into a binary image. Given a normalized intensity histogram with $L$ bins, it searches for a threshold $t^*$ that partitions pixels into background ($C_0 = \{0, \dots, t-1\}$) and foreground ($C_1 = \{t, \dots, L-1\}$) by minimizing intra-class intensity variance, or equivalently, maximizing inter-class variance.

Mathematically, Otsu's method is a 1D discrete analogue of Fisher's discriminant analysis and is equivalent to globally optimal 2-means clustering on the 1D intensity histogram.

## Mathematical Formulation

{{< algo-sim algo="otsus-method" family="numerical" gif="../../algorithms/gifs/otsus-method.gif" alt="Step-by-step visualization of Otsu's method" >}}

Let $P(i) = \frac{n_i}{N}$ be the normalized probability of intensity level $i \in \{0, \dots, L-1\}$, where $n_i$ is the pixel count at intensity $i$ and $N$ is the total number of pixels. For a candidate threshold $t$, the class probabilities are:

$$\omega_0(t) = \sum_{i=0}^{t-1} P(i), \qquad \omega_1(t) = \sum_{i=t}^{L-1} P(i) = 1 - \omega_0(t)$$

The class means are:

$$\mu_0(t) = \frac{1}{\omega_0(t)} \sum_{i=0}^{t-1} i \, P(i), \qquad \mu_1(t) = \frac{1}{\omega_1(t)} \sum_{i=t}^{L-1} i \, P(i)$$

The total variance $\sigma_T^2$ decomposes into the sum of the weighted intra-class variance $\sigma_W^2(t)$ and the inter-class variance $\sigma_B^2(t)$:

$$\sigma_T^2 = \omega_0(t)\sigma_0^2(t) + \omega_1(t)\sigma_1^2(t) + \omega_0(t)\omega_1(t)\bigl(\mu_0(t) - \mu_1(t)\bigr)^2$$

Since $\sigma_T^2$ is independent of $t$, minimizing $\sigma_W^2(t)$ is equivalent to maximizing the inter-class variance:

$$\sigma_B^2(t) = \omega_0(t)\omega_1(t)\bigl(\mu_0(t) - \mu_1(t)\bigr)^2$$

The optimal threshold is:

$$t^* = \arg\max_{1 \le t < L} \sigma_B^2(t)$$

By maintaining running cumulative sums of $P(i)$ and $i \, P(i)$ as $t$ sweeps from $1$ to $L-1$, each candidate threshold is evaluated in $O(1)$ time.

## Complexity

| Phase | Time Complexity | Space Complexity |
| :--- | :--- | :--- |
| Histogram construction | $O(N)$ | $O(L)$ |
| Threshold search | $O(L)$ | $O(1)$ |
| **Total** | $O(N + L)$ | $O(L)$ |

For standard 8-bit grayscale images ($L = 256$), the threshold search takes negligible time compared to scanning the $N$ pixels.

## Trade-offs and Variations

- **Strengths**: Parameter-free, deterministic, fast ($O(N + L)$), and optimal for bimodal histograms with well-separated peaks of similar variance.
- **Limitations**: Degrades under heavy noise, uneven illumination, small object-to-background area ratios, or unequal class variances (where the threshold biases toward the class with larger variance).
- **Multi-level Otsu**: Generalizes to $K$ classes by maximizing the sum of $\omega_k (\mu_k - \mu_T)^2$ over $K - 1$ thresholds, often accelerated using lookup tables or dynamic programming.
- **2D Otsu**: Pairs each pixel's intensity with its local neighborhood mean to form an $L \times L$ joint histogram, improving robustness to noise at the cost of $O(N + L^2)$ work (with summed-area tables).
- **Iterative Triclass Thresholding**: Repeatedly applies Otsu's method to the ambiguous band $[\mu_{\text{lower}}, \mu_{\text{upper}}]$ between class means to better preserve weak foreground objects.

## C# Implementation

```csharp
using System;

public static class OtsuThresholding
{
    /// <summary>
    /// Computes the optimal Otsu threshold for an 8-bit grayscale image.
    /// </summary>
    /// <param name="pixels">Grayscale pixel intensities in [0, 255].</param>
    /// <returns>Threshold t in [0, 255] maximizing inter-class variance.</returns>
    public static int ComputeThreshold(ReadOnlySpan<byte> pixels)
    {
        if (pixels.IsEmpty)
            throw new ArgumentException("Pixel buffer cannot be empty.", nameof(pixels));

        const int Levels = 256;
        Span<int> histogram = stackalloc int[Levels];
        foreach (byte value in pixels)
        {
            histogram[value]++;
        }

        double totalPixels = pixels.Length;
        double totalWeightedSum = 0.0;
        for (int i = 0; i < Levels; i++)
        {
            totalWeightedSum += i * (double)histogram[i];
        }

        double backgroundWeight = 0.0;
        double backgroundSum = 0.0;
        double maxVariance = -1.0;
        int bestThreshold = 0;

        for (int t = 0; t < Levels; t++)
        {
            backgroundWeight += histogram[t];
            if (backgroundWeight == 0)
                continue;

            double foregroundWeight = totalPixels - backgroundWeight;
            if (foregroundWeight == 0)
                break;

            backgroundSum += t * (double)histogram[t];

            double meanBackground = backgroundSum / backgroundWeight;
            double meanForeground = (totalWeightedSum - backgroundSum) / foregroundWeight;
            double diff = meanBackground - meanForeground;

            double betweenClassVariance = backgroundWeight * foregroundWeight * diff * diff;
            if (betweenClassVariance > maxVariance)
            {
                maxVariance = betweenClassVariance;
                bestThreshold = t;
            }
        }

        return bestThreshold;
    }

    public static void Main()
    {
        byte[] sample = { 12, 15, 18, 20, 22, 195, 200, 210, 220, 225 };
        int threshold = ComputeThreshold(sample);
        Console.WriteLine($"Optimal Otsu threshold: {threshold}");
    }
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})
