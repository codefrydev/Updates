---
title: "Bogosort"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A pedagogical generate-and-test sorting algorithm that repeatedly shuffles its input until the sequence happens to be sorted, running in O(n * n!) expected time."
tags: ["Algorithms", "Sorting"]
keywords: ["Bogosort", "Permutation sort", "Algorithms", "Sorting"]
cover:
    image: "algorithms/covers/bogosort.png"
    alt: "Bogosort algorithm thumbnail"
---

**Bogosort** (also known as **permutation sort** or **stupid sort**) is a pedagogical sorting algorithm based on the generate-and-test paradigm. It is not intended for practical use; instead, it serves as a baseline for illustrating factorial time complexity, Las Vegas randomized algorithms, and the contrast between brute-force search and structured sorting.

Two variants exist:
- **Randomized (Las Vegas) bogosort:** Repeatedly applies a uniformly random permutation (such as the Fisher–Yates shuffle) to the array and checks whether it is sorted.
- **Deterministic bogosort:** Systematically enumerates all $n!$ permutations in order (e.g., lexicographic order or Heap's algorithm) until a sorted permutation is found.

## Probabilistic Analysis

{{< algo-sim algo="bogosort" family="sorting" gif="../../algorithms/gifs/bogosort.gif" alt="Step-by-step visualization of Bogosort" >}}

For an array of $n$ distinct elements, there are $n!$ equally likely permutations, exactly $1$ of which is sorted. Each independent shuffle succeeds with probability $p = \frac{1}{n!}$.

- The probability of finding the sorted permutation within $k$ independent shuffles is:
  $$P(\text{sorted within } k \text{ shuffles}) = 1 - \left(1 - \frac{1}{n!}\right)^k$$
- The number of shuffles follows a geometric distribution with expected value $n!$.
- Because checking whether a random permutation is sorted stops at the first out-of-order pair, the expected number of comparisons per failed shuffle is $\sum_{k=1}^{n-1} \frac{1}{k!} \approx e - 1$, yielding an expected total of $(e - 1)n!$ comparisons and $(n - 1)n!$ swaps (for Fisher–Yates shuffling).

## Complexity & Properties

| Case | Time Complexity | Notes |
| --- | --- | --- |
| Best case | $\Omega(n)$ | Input is already sorted; verified in $n - 1$ comparisons |
| Average case (distinct keys) | $\Theta(n \cdot n!)$ | $n!$ expected shuffles, each costing $\Theta(n)$ |
| Worst case (randomized) | Unbounded ($\infty$) | Almost surely terminates, but no finite upper bound |
| Worst case (deterministic) | $O(n \cdot n!)$ | Exhausts all $n!$ permutations |
| Auxiliary space | $O(1)$ | In-place shuffling |

## Related Pedagogical Variants

- **Bozosort:** Picks two elements at random and swaps them, then checks if the array is sorted; still $\Theta(n!)$ expected shuffles.
- **Bogobogosort:** Recursively verifies that prefixes of the array are sorted before checking the full array, shuffling on failure.
- **Slowsort:** Uses a deliberately inefficient multiply-and-surrender divide-and-conquer strategy with super-polynomial complexity.

## C# Implementation

```csharp
using System;

public static class Bogosort
{
    private static bool IsSorted<T>(T[] array) where T : IComparable<T>
    {
        for (int i = 1; i < array.Length; i++)
        {
            if (array[i - 1].CompareTo(array[i]) > 0)
                return false;
        }
        return true;
    }

    private static void Shuffle<T>(T[] array, Random rng)
    {
        for (int i = array.Length - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (array[i], array[j]) = (array[j], array[i]);
        }
    }

    /// <summary>
    /// Sorts the array by repeatedly shuffling until sorted.
    /// Practical only for tiny arrays (n <= 10).
    /// </summary>
    public static int Sort<T>(T[] array, Random? rng = null) where T : IComparable<T>
    {
        ArgumentNullException.ThrowIfNull(array);
        rng ??= Random.Shared;

        int attempts = 0;
        while (!IsSorted(array))
        {
            Shuffle(array, rng);
            attempts++;
        }
        return attempts;
    }

    public static void Main()
    {
        int[] data = { 4, 1, 3, 2, 5 };
        int shuffles = Sort(data);
        Console.WriteLine($"Sorted in {shuffles} shuffles: {string.Join(", ", data)}");
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})
