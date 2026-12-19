---
title: "Radix sort"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Non-comparative linear-time sorting algorithm that distributes keys into buckets digit by digit."
tags: ["Algorithms", "Sorting"]
keywords: ["Radix sort", "Algorithms", "Sorting"]
cover:
    image: "algorithms/covers/radix-sort.png"
    alt: "Radix sort algorithm thumbnail"
---

**Radix sort** is a non-comparative sorting algorithm that orders keys by grouping them into buckets according to individual digits or bit slices, rather than comparing elements pairwise. By bypassing the $\Omega(n \log n)$ comparison lower bound, radix sort achieves linear time for fixed-width integers and short strings.

## LSD vs. MSD Radix Sort

{{< algo-sim algo="radix-sort" family="sorting" gif="../../algorithms/gifs/radix-sort.gif" alt="Step-by-step visualization of Radix sort" >}}

Radix sort can process digits in two directions:

- **Least Significant Digit (LSD):** Processes digits from right to left using a **stable** subroutine (typically counting sort) on each digit. Because stability preserves the relative order established by less significant digits, the entire array is sorted after $d$ passes. LSD is iterative, cache-friendly, and naturally suited to fixed-width integers.
- **Most Significant Digit (MSD):** Processes digits from left to right, partitioning keys into buckets and recursively sorting each bucket on the next digit. MSD can terminate early on single-element buckets and suits variable-length strings, though it incurs recursion overhead and is not in-place if stability is required.

### Example (LSD Base 10)

Sorting `[170, 45, 75, 90, 2, 802, 2, 66]` over 3 decimal digits:

1. **Ones digit:** `[170, 90, 2, 802, 2, 45, 75, 66]`
2. **Tens digit:** `[2, 802, 2, 45, 66, 170, 75, 90]`
3. **Hundreds digit:** `[2, 2, 45, 66, 75, 90, 170, 802]`

## Complexity and Trade-offs

Let $n$ be the number of keys, $d$ the number of digits per key, and $k$ the radix (base).

| Metric | LSD Radix Sort | Comparison Sorts (Quicksort / Mergesort) |
| :--- | :--- | :--- |
| **Time complexity** | $\Theta\bigl(d(n + k)\bigr)$ | $\Omega(n \log n)$ |
| **Auxiliary space** | $O(n + k)$ | $O(\log n)$ to $O(n)$ |
| **Stability** | Stable | Depends on algorithm |
| **Key requirement** | Fixed-length or lexicographic digits | Any total order comparator |

**Choosing the radix $k$:** Using a byte-sized radix ($k = 256$, 8 bits per pass) sorts 32-bit integers in just $d = 4$ passes and 64-bit integers in $8$ passes, while keeping the count table small enough to fit in L1 CPU cache. When $n$ is very small, the constant overhead of counting and scattering makes insertion sort or quicksort faster; hybrid implementations switch to insertion sort on small MSD buckets.

## C# Implementation (Base-256 LSD for Signed 32-bit Integers)

Flipping the sign bit (`(uint)value ^ 0x8000_0000u`) maps signed `int` values monotonically into unsigned 32-bit integers, allowing 4-pass byte-wise LSD radix sort in $\Theta(n)$ time:

```csharp
using System;

public static class RadixSort
{
    public static void Sort(int[] array)
    {
        if (array.Length <= 1)
        {
            return;
        }

        int n = array.Length;
        var buffer = new int[n];
        var counts = new int[256];

        for (int shift = 0; shift < 32; shift += 8)
        {
            Array.Clear(counts, 0, counts.Length);

            for (int i = 0; i < n; i++)
            {
                uint key = unchecked((uint)array[i]) ^ 0x8000_0000u;
                int bucket = (int)((key >> shift) & 0xFFu);
                counts[bucket]++;
            }

            // Prefix sums give starting offsets for each bucket
            int offset = 0;
            for (int b = 0; b < 256; b++)
            {
                int count = counts[b];
                counts[b] = offset;
                offset += count;
            }

            for (int i = 0; i < n; i++)
            {
                uint key = unchecked((uint)array[i]) ^ 0x8000_0000u;
                int bucket = (int)((key >> shift) & 0xFFu);
                buffer[counts[bucket]++] = array[i];
            }

            Array.Copy(buffer, array, n);
        }
    }

    public static void Main()
    {
        int[] data = { 170, -45, 75, -90, 2, 802, 2, 66, int.MinValue, 0 };
        Sort(data);
        Console.WriteLine(string.Join(", ", data));
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})
