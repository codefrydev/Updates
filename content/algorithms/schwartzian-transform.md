---
title: "Schwartzian transform"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A decorate-sort-undecorate sorting idiom that caches expensive sort keys once per element to avoid O(n log n) recomputation."
tags: ["Algorithms", "Sorting"]
keywords: ["Schwartzian transform", "Algorithms", "Sorting"]
cover:
    image: "algorithms/covers/schwartzian-transform.png"
    alt: "Schwartzian transform algorithm thumbnail"
---

The **Schwartzian transform** (a functional form of the **decorate–sort–undecorate** idiom) is a sorting optimization used when items must be ordered by a derived key $k(x)$ that is expensive to compute (e.g., filesystem metadata, regex parsing, or distance calculations). Instead of recomputing $k(x)$ on every comparison, the transform precomputes each element's key **once**, sorts by the cached keys, and then strips the keys away.

Popularized by Randal L. Schwartz in Perl in 1994, the same pattern appears across modern languages as Python's `sorted(items, key=...)`, Rust's `slice::sort_by_cached_key`, Haskell's `sortOn`, and .NET's `Enumerable.OrderBy` / `Array.Sort(keys, items)`.

---

## How It Works

{{< algo-sim algo="schwartzian-transform" family="sorting" gif="../../algorithms/gifs/schwartzian-transform.gif" alt="Step-by-step visualization of Schwartzian transform" >}}

Given an input list $[x_1, x_2, \dots, x_n]$ and a key function $k$:

1. **Decorate:** Map each element $x_i$ to a pair $(k(x_i), x_i)$.
2. **Sort:** Sort the pairs using only the precomputed keys $k(x_i)$.
3. **Undecorate:** Project each sorted pair back to $x_i$.

---

## Complexity & Trade-offs

Let $C_{\text{key}}$ be the cost of computing $k(x)$ and $C_{\text{cmp}}$ be the cost of comparing two keys:

| Approach | Key Evaluations | Comparisons | Extra Space |
| :--- | :--- | :--- | :--- |
| **Naive Comparator** `Compare(k(a), k(b))` | $O(n \log n)$ | $O(n \log n)$ | $O(1)$ (if in-place) |
| **Schwartzian Transform** | $n$ | $O(n \log n)$ | $O(n)$ |

- **When to use it:** $C_{\text{key}}$ is non-trivial (string parsing, I/O, geometric/hash computations) or $k$ is non-deterministic (e.g., random shuffle key).
- **When to skip it:** $k(x)$ is a cheap field access or simple arithmetic, where allocating an $O(n)$ key buffer outweighs the savings.

---

## C# Implementation

In C#, the Schwartzian transform can be implemented cleanly either as a **decorate–sort–undecorate** pipeline or with **`Array.Sort(keys, items)`**, which sorts the key array and item array in lockstep without allocating per-element wrapper objects.

```csharp
using System;
using System.Collections.Generic;

public static class SchwartzianTransform
{
    /// <summary>
    /// Sorts a list in-place by an expensive key selector, evaluating keySelector
    /// exactly once per element using paired arrays (zero tuple allocations per swap).
    /// </summary>
    public static void SortByCachedKey<T, TKey>(
        T[] items,
        Func<T, TKey> keySelector,
        IComparer<TKey>? comparer = null)
    {
        if (items.Length <= 1) return;

        var keys = new TKey[items.Length];
        for (int i = 0; i < items.Length; i++)
            keys[i] = keySelector(items[i]);

        Array.Sort(keys, items, comparer);
    }

    /// <summary>
    /// Functional decorate-sort-undecorate returning a new sorted list.
    /// Evaluates keySelector once per element.
    /// </summary>
    public static List<T> SortedBy<T, TKey>(
        IReadOnlyList<T> items,
        Func<T, TKey> keySelector,
        IComparer<TKey>? comparer = null)
    {
        comparer ??= Comparer<TKey>.Default;

        // 1. Decorate
        var decorated = new (TKey Key, T Item)[items.Count];
        for (int i = 0; i < items.Count; i++)
            decorated[i] = (keySelector(items[i]), items[i]);

        // 2. Sort by cached key
        Array.Sort(decorated, (a, b) => comparer.Compare(a.Key, b.Key));

        // 3. Undecorate
        var result = new List<T>(items.Count);
        for (int i = 0; i < decorated.Length; i++)
            result.Add(decorated[i].Item);

        return result;
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})
