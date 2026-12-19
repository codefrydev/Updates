---
title: "Integer sorting"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Integer sorting algorithms—including counting sort, radix sort, and word-RAM range-reduction methods—beat the Ω(n log n) comparison bound using indexing and bitwise operations."
tags: ["Algorithms", "Sorting"]
keywords: ["Integer sorting", "Algorithms", "Sorting"]
cover:
    image: "algorithms/covers/integer-sorting.png"
    alt: "Integer sorting algorithm thumbnail"
---

**Integer sorting** is the problem of sorting $n$ elements by $w$-bit integer keys (or keys in the range $[0, K)$). Unlike comparison-based sorting algorithms—which are bounded below by $\Omega(n \log n)$ comparisons—integer sorting algorithms exploit **random-access indexing**, **arithmetic**, and **bitwise operations** in the Word-RAM model ($w \ge \log_2 \max(n, K)$) to achieve linear or near-linear time.

## Practical Integer Sorting Algorithms

{{< algo-sim algo="integer-sorting" family="sorting" gif="../../algorithms/gifs/integer-sorting.gif" alt="Step-by-step visualization of Integer sorting" >}}

### 1. Counting Sort and Pigeonhole Sort
When the key universe $K$ is small ($K = O(n)$), **counting sort** counts occurrences of each key in a frequency array of size $K$, computes prefix sums to determine starting output offsets, and places each element in its final position in a single stable pass.
- **Complexity**: $O(n + K)$ time and $O(n + K)$ space.

### 2. Radix Sort (LSD / MSD)
**Radix sort** decomposes each $w$-bit key into $d = \lceil w / b \rceil$ digits of $b$ bits (radix $r = 2^b$) and runs a stable counting sort on one digit per pass, typically from least significant digit (LSD) to most significant digit (MSD).
- **Complexity**: $O\left(d (n + r)\right) = O\left((n + 2^b) \cdot \frac{\log K}{b}\right)$. Choosing $b \approx \log_2 n$ gives $O(n \log_n K)$; in practice on 32-bit or 64-bit CPUs, $b = 8$ (radix $256$) keeps the frequency table in L1 cache and sorts 32-bit integers in just **4 passes**.
- **Signed Integers**: Flipping the sign bit (`(uint)x ^ 0x80000000u`) maps `int.MinValue..int.MaxValue` monotonically onto `0..uint.MaxValue`, allowing unsigned radix sort to handle negative numbers directly.

## Theoretical Word-RAM Algorithms

When $K \gg n$, practical radix sort degrades unless $b$ grows with $n$. Theoretical algorithms improve asymptotic worst-case bounds (though with higher constant factors):

| Algorithm | Time Complexity | Model / Notes |
| :--- | :--- | :--- |
| **Counting / Pigeonhole Sort** | $O(n + K)$ | Deterministic, practical for small $K$ |
| **Radix Sort** (base $n$) | $O(n \log_n K)$ | Deterministic, practical for 32/64-bit keys |
| **van Emde Boas / Y-fast Trie** | $O(n \log \log K)$ | Priority-queue sort (randomized space for Y-fast) |
| **Kirkpatrick–Reisch** | $O(n \log \log_n K)$ | Recursive $\sqrt{K}$ range reduction |
| **Fusion Tree Sort** | $O(n \log n / \log \log n)$ | Trans-dichotomous (independent of $K$) |
| **Han–Thorup (2002)** | $O(n \sqrt{\log \log n})$ | Randomized Word-RAM |

## Trade-offs

- **Cache locality**: Comparison sorts like Quicksort or Timsort have sequential memory access patterns, whereas large-radix counting passes can suffer cache misses. For small $n$ ($n < 100$), insertion sort or `Array.Sort` (Introsort) is often faster.
- **Key types**: IEEE 754 floating-point numbers can also be integer-sorted after a monotonic bit-level transform (flipping all bits if negative, or just the sign bit if non-negative).

## C# Implementation

The following C# implementation provides both **Counting Sort** (for bounded non-negative keys) and a **4-pass Base-256 LSD Radix Sort** that handles all signed 32-bit integers:

```csharp
using System;

public static class IntegerSorting
{
    /// <summary>
    /// Stable counting sort for non-negative integers in [0, maxKey].
    /// Time: O(n + maxKey), Space: O(n + maxKey).
    /// </summary>
    public static int[] CountingSort(ReadOnlySpan<int> input, int maxKey)
    {
        if (input.Length == 0) return [];

        var counts = new int[maxKey + 1];
        foreach (int key in input)
        {
            counts[key]++;
        }

        // Prefix sums -> starting positions
        int total = 0;
        for (int k = 0; k <= maxKey; k++)
        {
            int c = counts[k];
            counts[k] = total;
            total += c;
        }

        var output = new int[input.Length];
        foreach (int key in input)
        {
            output[counts[key]++] = key;
        }

        return output;
    }

    /// <summary>
    /// In-place-style 4-pass LSD Radix Sort (base 256) for signed 32-bit integers.
    /// Time: O(n), Auxiliary Space: O(n).
    /// </summary>
    public static void RadixSortSigned(int[] data)
    {
        int n = data.Length;
        if (n <= 1) return;

        var buffer = new int[n];
        var counts = new int[256];

        for (int pass = 0; pass < 4; pass++)
        {
            int shift = pass * 8;
            Array.Clear(counts);

            for (int i = 0; i < n; i++)
            {
                uint key = unchecked((uint)data[i]) ^ 0x80000000u;
                counts[(key >> shift) & 0xFF]++;
            }

            int offset = 0;
            for (int b = 0; b < 256; b++)
            {
                int c = counts[b];
                counts[b] = offset;
                offset += c;
            }

            for (int i = 0; i < n; i++)
            {
                uint key = unchecked((uint)data[i]) ^ 0x80000000u;
                int bucket = (int)((key >> shift) & 0xFF);
                buffer[counts[bucket]++] = data[i];
            }

            Array.Copy(buffer, data, n);
        }
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})
