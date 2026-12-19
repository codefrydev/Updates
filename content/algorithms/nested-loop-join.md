---
title: "Nested loop join"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Nested loop join is a fundamental relational database join algorithm that pairs matching tuples from two relations using outer and inner scans, with block and index optimizations."
tags: ["Algorithms", "Sorting"]
keywords: ["Nested loop join", "Block nested loop join", "Index join", "Database join", "Algorithms"]
cover:
    image: "algorithms/covers/nested-loop-join.png"
    alt: "Nested loop join algorithm thumbnail"
---

A **nested loop join** is a fundamental relational database algorithm for computing the join $R \bowtie_\theta S$ of two relations $R$ and $S$ under a join predicate $\theta(r, s)$. While the naive form scans the inner relation once per outer tuple, it generalizes naturally to **block nested loop join** (which exploits buffer memory) and **index nested loop join** (which exploits an index on $S$).

Unlike hash join or sort-merge join, nested loop join works with **arbitrary join predicates** (including inequalities $\ne, <, >$, range overlaps, and spatial predicates), not just equality.

## Variants and Complexity

{{< algo-sim algo="nested-loop-join" family="sorting" gif="../../algorithms/gifs/nested-loop-join.gif" alt="Step-by-step visualization of Nested loop join" >}}

Let $\lvert R \rvert$ and $\lvert S \rvert$ be the tuple counts of $R$ and $S$, and $b_R, b_S$ be their disk block counts.

| Variant | Mechanism | Time / I/O Complexity | Best Use Case |
| :--- | :--- | :--- | :--- |
| **Tuple Nested Loop** | For each $r \in R$, scan all $s \in S$ | $O(\lvert R \rvert \cdot \lvert S \rvert)$ comparisons; $\lvert R \rvert \cdot b_S + b_R$ block transfers | Tiny relations or streaming inputs |
| **Block Nested Loop** | Load a chunk of $M - 2$ pages of $R$ into RAM, scan $S$ once per chunk | $b_R + \lceil \frac{b_R}{M - 2} \rceil b_S$ block transfers | No index available; moderate memory |
| **Index Nested Loop** | For each $r \in R$, probe an index on $S$ | $O(\lvert R \rvert \log \lvert S \rvert)$ (B-tree) or $O(\lvert R \rvert)$ (hash) | Selective outer relation + indexed inner |

In all variants, placing the **smaller** relation (fewer blocks) as the outer relation $R$ minimizes total I/O.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public static class NestedLoopJoin
{
    public static IEnumerable<(TOuter Outer, TInner Inner)> TupleJoin<TOuter, TInner>(
        IReadOnlyList<TOuter> outer,
        IReadOnlyList<TInner> inner,
        Func<TOuter, TInner, bool> predicate)
    {
        for (int i = 0; i < outer.Count; i++)
        {
            TOuter r = outer[i];
            for (int j = 0; j < inner.Count; j++)
            {
                TInner s = inner[j];
                if (predicate(r, s))
                    yield return (r, s);
            }
        }
    }

    public static IEnumerable<(TOuter Outer, TInner Inner)> BlockJoin<TOuter, TInner>(
        IReadOnlyList<TOuter> outer,
        IReadOnlyList<TInner> inner,
        Func<TOuter, TInner, bool> predicate,
        int blockSize = 64)
    {
        if (blockSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(blockSize));

        for (int start = 0; start < outer.Count; start += blockSize)
        {
            int end = Math.Min(start + blockSize, outer.Count);
            for (int j = 0; j < inner.Count; j++)
            {
                TInner s = inner[j];
                for (int i = start; i < end; i++)
                {
                    TOuter r = outer[i];
                    if (predicate(r, s))
                        yield return (r, s);
                }
            }
        }
    }

    public static IEnumerable<(TOuter Outer, TInner Inner)> IndexEquiJoin<TOuter, TInner, TKey>(
        IEnumerable<TOuter> outer,
        IEnumerable<TInner> inner,
        Func<TOuter, TKey> outerKey,
        Func<TInner, TKey> innerKey)
        where TKey : notnull
    {
        var index = new Dictionary<TKey, List<TInner>>();
        foreach (TInner s in inner)
        {
            TKey key = innerKey(s);
            if (!index.TryGetValue(key, out List<TInner>? bucket))
            {
                bucket = new List<TInner>();
                index[key] = bucket;
            }
            bucket.Add(s);
        }

        foreach (TOuter r in outer)
        {
            if (index.TryGetValue(outerKey(r), out List<TInner>? matches))
            {
                foreach (TInner s in matches)
                    yield return (r, s);
            }
        }
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})
