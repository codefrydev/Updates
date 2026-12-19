---
title: "Bucket sort"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A distribution sorting algorithm that scatters elements into k ordered buckets, sorts each bucket individually, and concatenates them in O(n) average time."
tags: ["Algorithms", "Sorting"]
keywords: ["Bucket sort", "Bin sort", "Distribution sort", "Algorithms", "Sorting"]
cover:
    image: "algorithms/covers/bucket-sort.png"
    alt: "Bucket sort algorithm thumbnail"
---

**Bucket sort** (or **bin sort**) is a distribution sorting algorithm that partitions an array of elements into a finite number of ordered buckets, sorts each non-empty bucket individually (typically using **insertion sort**), and concatenates the sorted buckets back into the output array.

## How It Works

{{< algo-sim algo="bucket-sort" family="sorting" gif="../../algorithms/gifs/bucket-sort.gif" alt="Step-by-step visualization of Bucket sort" >}}

Given an input array $A$ of length $n$ with keys in a known or scanned range $[\min, \max]$ and $k$ buckets:

1. **Setup:** Allocate $k$ empty buckets $B_0, B_1, \dots, B_{k-1}$.
2. **Scatter:** Map each element $x \in A$ to its bucket index (for example, $b(x) = \left\lfloor \frac{k (x - \min)}{\max - \min + \varepsilon} \right\rfloor$ or $\lfloor k \cdot x \rfloor$ when $x \in [0, 1)$) and append $x$ to $B_{b(x)}$.
3. **Sort:** Sort each non-empty bucket $B_i$ individually (commonly with insertion sort).
4. **Gather:** Concatenate $B_0, B_1, \dots, B_{k-1}$ in order back into $A$.

## Complexity & Probabilistic Analysis

Assume $n$ elements are drawn independently and uniformly from $[0, 1)$ and distributed into $k$ buckets. Let $n_i$ be the number of elements in bucket $i$. Since each element lands in bucket $i$ with probability $1/k$, $n_i \sim \text{Binomial}(n, 1/k)$, and:

$$\mathbb{E}[n_i^2] = \operatorname{Var}(n_i) + (\mathbb{E}[n_i])^2 = n \cdot \frac{1}{k}\left(1 - \frac{1}{k}\right) + \frac{n^2}{k^2}$$

Using insertion sort ($O(n_i^2)$ per bucket), the total expected time across all $k$ buckets is:

$$T(n, k) = O(n) + \sum_{i=0}^{k-1} O(\mathbb{E}[n_i^2]) + O(k) = O\left(n + \frac{n^2}{k} + k\right)$$

Choosing $k = \Theta(n)$ yields **$O(n)$ expected time**.

| Property | Complexity / Value | Notes |
| --- | --- | --- |
| Best case | $\Omega(n + k)$ | Uniformly distributed elements |
| Average case | $\Theta\left(n + \frac{n^2}{k} + k\right)$ | $\Theta(n)$ when $k = \Theta(n)$ and input is uniform |
| Worst case | $O(n^2)$ (insertion sort) or $O(n \log n)$ (merge sort) | All elements cluster into a single bucket |
| Auxiliary space | $O(n + k)$ | Bucket storage |
| Stable | Yes | Provided the scatter step appends in order and the per-bucket sort is stable |

**Trade-offs & Variants:**
- **Clustering sensitivity:** If keys are heavily skewed or clustered, most elements land in one bucket. Using $O(n \log n)$ fallback sort per bucket (or adaptive quantile-based bucket boundaries) prevents $O(n^2)$ worst-case degradation.
- **Relation to Counting & Radix Sort:** When each bucket holds a single key value, bucket sort reduces to **counting sort**. Recursively applying bucket sort by digit/bit prefix yields **MSD radix sort**.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public static class BucketSorter
{
    /// <summary>
    /// Sorts an array of doubles using bucket sort with insertion sort per bucket.
    /// </summary>
    public static void Sort(double[] array, int? bucketCount = null)
    {
        ArgumentNullException.ThrowIfNull(array);
        int n = array.Length;
        if (n <= 1) return;

        int k = Math.Max(1, bucketCount ?? n);
        double min = array[0], max = array[0];
        for (int i = 1; i < n; i++)
        {
            if (array[i] < min) min = array[i];
            if (array[i] > max) max = array[i];
        }

        double range = max - min;
        if (range == 0) return; // All elements are equal

        var buckets = new List<double>[k];
        for (int i = 0; i < k; i++)
            buckets[i] = new List<double>();

        // Scatter
        foreach (double value in array)
        {
            int idx = (int)(((value - min) / range) * (k - 1));
            buckets[idx].Add(value);
        }

        // Sort each bucket and gather
        int pos = 0;
        foreach (var bucket in buckets)
        {
            InsertionSort(bucket);
            foreach (double value in bucket)
                array[pos++] = value;
        }
    }

    private static void InsertionSort(List<double> list)
    {
        for (int i = 1; i < list.Count; i++)
        {
            double key = list[i];
            int j = i - 1;
            while (j >= 0 && list[j] > key)
            {
                list[j + 1] = list[j];
                j--;
            }
            list[j + 1] = key;
        }
    }

    public static void Main()
    {
        double[] data = { 0.78, 0.17, 0.39, 0.26, 0.72, 0.94, 0.21, 0.12, 0.23, 0.68 };
        Sort(data);
        Console.WriteLine(string.Join(", ", data));
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})
