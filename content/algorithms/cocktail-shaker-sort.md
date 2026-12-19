---
title: "Cocktail shaker sort"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Cocktail shaker sort (bidirectional bubble sort) alternates left-to-right and right-to-left passes to move both large and small out-of-order elements quickly."
tags: ["Algorithms", "Sorting"]
keywords: ["Cocktail shaker sort", "Bidirectional bubble sort", "Sorting", "In-place sort", "Stable sort"]
cover:
    image: "algorithms/covers/cocktail-shaker-sort.png"
    alt: "Cocktail shaker sort algorithm thumbnail"
---

**Cocktail shaker sort** (also known as **bidirectional bubble sort**, **shaker sort**, or **shuttle sort**) is a variation of bubble sort that sorts in both directions on each pass through the array.

Standard bubble sort moves large elements ("rabbits") to the end in a single pass, but small elements near the end ("turtles") only shift left by one position per pass. By alternating a left-to-right pass with a right-to-left pass, cocktail shaker sort moves both the largest and smallest unsorted elements to their final positions in a single iteration.

## How It Works

{{< algo-sim algo="cocktail-shaker-sort" family="sorting" gif="../../algorithms/gifs/cocktail-shaker-sort.gif" alt="Step-by-step visualization of Cocktail shaker sort" >}}

Maintain active bounds $[\text{left}, \text{right}]$ initialized to $[0, n - 1]$:

1. **Forward pass** ($\text{left} \to \text{right}$): Compare adjacent pairs $(A[i], A[i + 1])$ and swap if $A[i] > A[i + 1]$. Record the index of the last swap; everything to the right of it is already sorted, so tighten $\text{right}$ to that index. If no swaps occurred, the array is sorted.
2. **Backward pass** ($\text{right} \to \text{left}$): Compare adjacent pairs $(A[i - 1], A[i])$ and swap if $A[i - 1] > A[i]$. Record the index of the last swap and tighten $\text{left}$ to that index.
3. Repeat while $\text{left} < \text{right}$.

For example, on `[2, 3, 4, 5, 1]`, standard ascending bubble sort requires $4$ passes to move `1` to index $0$, whereas cocktail shaker sort finishes in a single forward-and-backward iteration.

## Complexity & Properties

| Case / Property | Value | Notes |
| --- | --- | --- |
| Best-case time | $O(n)$ | Already sorted; exits after 1 pass |
| Average-case time | $O(n^2)$ | Typically $< 2\times$ faster than bubble sort |
| Worst-case time | $O(n^2)$ | Reverse-sorted input |
| $k$-displaced input | $O(kn)$ | Every element within $k$ of its final index |
| Auxiliary space | $O(1)$ | In-place |
| Stability | Stable | Equal elements are never swapped |

In practice, cocktail shaker sort is mainly of educational interest; **insertion sort** outperforms it on small or nearly sorted arrays, while $O(n \log n)$ algorithms (quicksort, mergesort, timsort) are preferred for general-purpose sorting.

## C# Implementation

```csharp
using System;

public static class CocktailShakerSort
{
    public static void Sort<T>(T[] array) where T : IComparable<T>
    {
        if (array == null || array.Length <= 1)
            return;

        int left = 0;
        int right = array.Length - 1;

        while (left < right)
        {
            int newRight = left;
            for (int i = left; i < right; i++)
            {
                if (array[i].CompareTo(array[i + 1]) > 0)
                {
                    (array[i], array[i + 1]) = (array[i + 1], array[i]);
                    newRight = i;
                }
            }
            right = newRight;
            if (left >= right)
                break;

            int newLeft = right;
            for (int i = right; i > left; i--)
            {
                if (array[i - 1].CompareTo(array[i]) > 0)
                {
                    (array[i - 1], array[i]) = (array[i], array[i - 1]);
                    newLeft = i;
                }
            }
            left = newLeft;
        }
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})
