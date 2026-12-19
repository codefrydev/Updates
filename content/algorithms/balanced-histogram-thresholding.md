---
title: "Balanced histogram thresholding"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Balanced histogram thresholding (BHT) is a simple automatic image thresholding method that treats the intensity histogram as a balance scale and iteratively trims the heavier side until the bounds meet."
tags: ["Algorithms", "Numerical"]
keywords: ["Balanced histogram thresholding", "Image Segmentation", "Histogram", "Thresholding"]
cover:
    image: "algorithms/covers/balanced-histogram-thresholding.png"
    alt: "Balanced histogram thresholding algorithm thumbnail"
---

**Balanced Histogram Thresholding (BHT)** is an automatic, non-parametric image segmentation algorithm that partitions a grayscale image into two classes—foreground and background—by finding an optimal intensity threshold $T$. Unlike [Otsu's method]({{< relref "otsus-method" >}}), which minimizes intra-class variance, BHT models the intensity histogram as a physical balance scale.

## How It Works

{{< algo-sim algo="balanced-histogram-thresholding" family="numerical" gif="../../algorithms/gifs/balanced-histogram-thresholding.gif" alt="Step-by-step visualization of Balanced histogram thresholding" >}}

Given a histogram $H[0 \dots L-1]$ (typically $L = 256$ for 8-bit grayscale images):

1. **Initialize bounds**: Set the left pointer $i_s$ to the first non-zero bin and the right pointer $i_e$ to the last non-zero bin.
2. **Initialize midpoint**: Set the balance pivot $i_m = \lfloor (i_s + i_e) / 2 \rfloor$.
3. **Compute weights**: Sum the histogram counts on each side of the pivot:
   $$W_L = \sum_{k=i_s}^{i_m} H[k], \qquad W_R = \sum_{k=i_m+1}^{i_e} H[k]$$
4. **Trim the heavier side**:
   - If $W_R > W_L$, remove $H[i_e]$ from $W_R$ and decrement $i_e \leftarrow i_e - 1$.
   - Otherwise ($W_L \ge W_R$), remove $H[i_s]$ from $W_L$ and increment $i_s \leftarrow i_s + 1$.
5. **Re-center the pivot**: Compute the new midpoint $i_m' = \lfloor (i_s + i_e) / 2 \rfloor$. If $i_m' \ne i_m$, transfer the bin(s) between $i_m$ and $i_m'$ from one weight sum to the other so $W_L$ and $W_R$ stay exact in $O(1)$ time per step.
6. **Terminate**: Repeat steps 4–5 until $i_s \ge i_e$. The final threshold is $T = i_m$.

## Complexity and Trade-offs

| Metric | Bound | Notes |
| --- | --- | --- |
| Time complexity | $O(N + L)$ | $O(N)$ to build the histogram for $N$ pixels; $O(L)$ to balance $L$ bins |
| Space complexity | $O(L)$ | Fixed-size histogram array (e.g., 256 integers) |

### Strengths and Limitations

- **Simplicity and speed**: Requires only integer additions and comparisons—no floating-point arithmetic, logarithms, or variance calculations.
- **Sensitivity to outliers and flat tails**: Because BHT shrinks from the outer non-zero endpoints, isolated bright or dark noise pixels can skew the initial midpoint, though the iterative trimming naturally discards sparse tails once the dense core is reached.
- **Bimodal assumption**: Like most global histogram thresholders, BHT assumes a roughly bimodal foreground/background distribution and is less effective under uneven illumination or unimodal histograms.

## C# Implementation

The following C# implementation computes the BHT threshold for an 8-bit grayscale image or precomputed histogram in $O(L)$ time after histogram construction.

```csharp
using System;

public static class BalancedHistogramThresholding
{
    /// <summary>
    /// Computes the balanced histogram threshold for a grayscale histogram.
    /// </summary>
    public static int ComputeThreshold(int[] histogram)
    {
        if (histogram == null || histogram.Length == 0)
            throw new ArgumentException("Histogram must be non-empty.", nameof(histogram));

        int start = 0;
        int end = histogram.Length - 1;

        while (start < end && histogram[start] == 0) start++;
        while (end > start && histogram[end] == 0) end--;

        if (start == end)
            return start;

        int mid = (start + end) / 2;
        long leftWeight = 0;
        long rightWeight = 0;

        for (int i = start; i <= mid; i++)
            leftWeight += histogram[i];
        for (int i = mid + 1; i <= end; i++)
            rightWeight += histogram[i];

        while (start < end)
        {
            if (rightWeight > leftWeight)
            {
                rightWeight -= histogram[end];
                end--;

                int newMid = (start + end) / 2;
                if (newMid < mid)
                {
                    // Bin 'mid' moves from left side to right side
                    leftWeight -= histogram[mid];
                    rightWeight += histogram[mid];
                    mid = newMid;
                }
            }
            else
            {
                leftWeight -= histogram[start];
                start++;

                int newMid = (start + end) / 2;
                if (newMid > mid)
                {
                    // Bin 'newMid' moves from right side to left side
                    rightWeight -= histogram[newMid];
                    leftWeight += histogram[newMid];
                    mid = newMid;
                }
            }
        }

        return mid;
    }

    public static int ComputeThresholdFromPixels(ReadOnlySpan<byte> pixels)
    {
        int[] histogram = new int[256];
        foreach (byte p in pixels)
            histogram[p]++;

        return ComputeThreshold(histogram);
    }

    public static void Main()
    {
        int[] hist = new int[256];
        // Simulated bimodal distribution: background around 40, foreground around 200
        for (int i = 30; i <= 50; i++) hist[i] = 100;
        for (int i = 190; i <= 210; i++) hist[i] = 80;

        int threshold = ComputeThreshold(hist);
        Console.WriteLine($"BHT Threshold: {threshold}");
    }
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})
