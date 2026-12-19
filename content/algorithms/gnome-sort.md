---
title: "Gnome sort"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A simple comparison-based sorting algorithm—a single-loop variant of insertion sort—that moves elements into place via adjacent swaps."
tags: ["Algorithms", "Sorting"]
keywords: ["Gnome sort", "Algorithms", "Sorting"]
cover:
    image: "algorithms/covers/gnome-sort.png"
    alt: "Gnome sort algorithm thumbnail"
---

**Gnome sort** (originally called **stupid sort** by Hamid Sarbazi-Azad in 2000 and later renamed by Dick Grune) is a simple, in-place, comparison-based sorting algorithm. It behaves like insertion sort, except that instead of shifting elements with a nested loop, it moves out-of-order elements backward one position at a time using adjacent swaps—all within a single `while` loop.

## How the Algorithm Works

{{< algo-sim algo="gnome-sort" family="sorting" gif="../../algorithms/gifs/gnome-sort.gif" alt="Step-by-step visualization of Gnome sort" >}}

Maintain an index `pos` starting at `0` (or `1` for non-empty arrays):

1. If `pos == 0` or `a[pos] >= a[pos - 1]`, the pair is in order, so advance `pos` by `1`.
2. Otherwise (`a[pos] < a[pos - 1]`), swap `a[pos]` and `a[pos - 1]` and step backward (`pos = pos - 1`).
3. Repeat until `pos == n`, at which point the entire array is sorted.

Every time a swap moves an element left, `pos` steps back to continue bubbling that element toward the front until it reaches its sorted position, after which `pos` walks forward again.

## Complexity and Properties

| Property | Value |
| --- | --- |
| Best-case time | $O(n)$ (already sorted input) |
| Average-case time | $O(n^2)$ |
| Worst-case time | $O(n^2)$ (reverse-sorted input) |
| Auxiliary space | $O(1)$ (in-place) |
| Stable | Yes (only swaps when strictly less: `a[pos] < a[pos - 1]`) |

### Trade-offs

- **Simplicity vs. efficiency:** Gnome sort requires only a single loop and a handful of lines of code, making it easy to reason about or use for tiny arrays.
- **Comparison with Insertion Sort:** Standard insertion sort performs half as many writes (shifting rather than full swaps) and can jump directly back to the saved frontier rather than walking forward over already-sorted elements one by one (though an optimized "teleporting" gnome sort closes this gap). For any non-trivial dataset, $O(n \log n)$ algorithms such as quicksort, mergesort, or `Array.Sort` are vastly faster.

## C# Implementation

```csharp
using System;

public static class GnomeSort
{
    public static void Sort<T>(T[] array) where T : IComparable<T>
    {
        int pos = 0;
        while (pos < array.Length)
        {
            if (pos == 0 || array[pos].CompareTo(array[pos - 1]) >= 0)
            {
                pos++;
            }
            else
            {
                (array[pos], array[pos - 1]) = (array[pos - 1], array[pos]);
                pos--;
            }
        }
    }

    public static void Main()
    {
        int[] data = { 5, 3, 2, 4, 1 };
        Sort(data);
        Console.WriteLine(string.Join(", ", data)); // Output: 1, 2, 3, 4, 5
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})
