---
title: "Interpolation search"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Interpolation search locates a target key in a sorted array of numerical values by estimating its position via linear interpolation."
tags: ["Algorithms", "Data Structures"]
keywords: ["Interpolation search", "Algorithms", "Data Structures"]
cover:
    image: "algorithms/covers/interpolation-search.png"
    alt: "Interpolation search algorithm thumbnail"
---

**Interpolation search** is a searching algorithm for sorted arrays whose keys are numerical (or can be mapped to numbers). First described by W. W. Peterson in 1957, it models how a person searches a sorted directory: instead of always probing the midpoint like Binary Search, it estimates where the target key should lie based on the values at the current bounds.

## How It Works

{{< algo-sim algo="interpolation-search" family="search" gif="../../algorithms/gifs/interpolation-search.gif" alt="Step-by-step visualization of Interpolation search" >}}

Given a sorted array $A$ and a target value $x$ within $[A[\text{low}], A[\text{high}]]$:

1. If $A[\text{low}] = A[\text{high}]$, check whether $A[\text{low}] = x$ and return `low` or `-1` (preventing division by zero).
2. Estimate the probe index $p$ by linear interpolation:
   $$p = \text{low} + \left\lfloor \frac{(x - A[\text{low}]) \cdot (\text{high} - \text{low})}{A[\text{high}] - A[\text{low}]} \right\rfloor$$
3. Compare $A[p]$ with $x$:
   - If $A[p] = x$, return $p$.
   - If $A[p] < x$, set $\text{low} = p + 1$.
   - If $A[p] > x$, set $\text{high} = p - 1$.
4. Repeat while $\text{low} \le \text{high}$ and $A[\text{low}] \le x \le A[\text{high}]$.

## Complexity and Trade-Offs

| Metric | Interpolation Search | Binary Search |
| :--- | :--- | :--- |
| **Average Time (Uniform)** | $O(\log \log n)$ | $O(\log n)$ |
| **Worst-Case Time** | $O(n)$ | $O(\log n)$ |
| **Auxiliary Space** | $O(1)$ | $O(1)$ |
| **Key Requirement** | Numerical, near-uniform | Any total order |

- **When it excels**: Large, uniformly distributed sorted datasets where each probe is expensive (e.g., disk-backed or paged files) and reducing the probe count from $\approx 20$ to $\approx 3\text{–}4$ outweighs the extra multiplication/division per step.
- **When it degrades**: Non-uniform or exponentially growing distributions (such as $\{1, 2, 4, 8, \dots, 2^n\}$) cause the linear estimate to hug one end of the interval, degrading to $O(n)$ comparisons.
- **Duplicate keys**: Standard interpolation search returns *an* index matching $x$, not necessarily the first or last occurrence in a run of duplicates.

## C# Implementation

The implementation below uses `long` arithmetic for the interpolation numerator to prevent integer overflow on large arrays or wide key ranges:

```csharp
using System;

public static class InterpolationSearcher
{
    public static int Search(int[] array, int target)
    {
        if (array is null) throw new ArgumentNullException(nameof(array));
        if (array.Length == 0) return -1;

        int low = 0;
        int high = array.Length - 1;

        while (low <= high && target >= array[low] && target <= array[high])
        {
            if (array[low] == array[high])
            {
                return array[low] == target ? low : -1;
            }

            long numerator = (long)(target - array[low]) * (high - low);
            long denominator = (long)array[high] - array[low];
            int pos = low + (int)(numerator / denominator);

            if (array[pos] == target)
            {
                return pos;
            }

            if (array[pos] < target)
            {
                low = pos + 1;
            }
            else
            {
                high = pos - 1;
            }
        }

        return -1;
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})
