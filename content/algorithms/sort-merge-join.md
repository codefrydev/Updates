---
title: "Sort-merge join"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A relational database join algorithm that sorts both input relations on the join key and merges them with a synchronized linear scan."
tags: ["Algorithms", "Sorting"]
keywords: ["Sort-merge join", "Algorithms", "Sorting", "Database join", "Query execution"]
cover:
    image: "algorithms/covers/sort-merge-join.png"
    alt: "Sort-merge join algorithm thumbnail"
---

The **sort-merge join** (or **merge join**) is a core physical join operator in relational database management systems (RDBMS). It computes the join of two relations $R$ and $S$ by ensuring both inputs are sorted on the join attribute(s) and then scanning both streams in lockstep to emit matching pairs.

## How It Works

{{< algo-sim algo="sort-merge-join" family="sorting" gif="../../algorithms/gifs/sort-merge-join.gif" alt="Step-by-step visualization of Sort-merge join" >}}

1. **Sort Phase:** If $R$ or $S$ is not already sorted on the join key, sort it (typically using external merge sort for disk-resident tables).
   - If an input already arrives in sorted order—for example, from a B+ tree index scan or an upstream operator—the optimizer exploits this **interesting order** and skips the sort.
2. **Merge Phase:** Maintain a cursor $i$ on $R$ and a cursor $j$ on $S$:
   - If $R[i].\text{key} < S[j].\text{key}$, advance $i$.
   - If $R[i].\text{key} > S[j].\text{key}$, advance $j$.
   - If $R[i].\text{key} = S[j].\text{key}$, identify the contiguous run of equal keys in $R$ and the contiguous run of equal keys in $S$, emit their **Cartesian product**, and advance both cursors past the matching key group.

## Complexity and Trade-offs

Let $R$ and $S$ occupy $P_R$ and $P_S$ disk pages, respectively.

| Scenario | I/O / Time Complexity | Notes |
| :--- | :--- | :--- |
| **Both inputs pre-sorted** | $O(P_R + P_S)$ | Single linear pass (unless a single key group exceeds memory) |
| **Unsorted inputs** | $O(P_R \log P_R + P_S \log P_S)$ | Dominated by external merge sort |
| **Output order** | Sorted on the join key | Eliminates downstream `ORDER BY` or `GROUP BY` sorts |

### Comparison with Hash Join

- **Sort-Merge Join Advantages:** Produces sorted output for free; handles large tables with predictable memory usage via external sorting; immune to hash-table skew and hash collisions; easily adapts to `<=`, `<`, `>`, `>=` range joins and outer joins.
- **Hash Join Advantages:** Faster ($O(P_R + P_S)$) on unsorted inputs when the smaller relation fits in memory and sorted output is not needed.

## C# Implementation

The following generic C# implementation performs an inner sort-merge join on two sequences, properly handling duplicate join keys by emitting the full Cartesian product of each matching key group.

```csharp
using System;
using System.Collections.Generic;

public static class SortMergeJoin
{
    public static IEnumerable<(TLeft Left, TRight Right)> InnerJoin<TLeft, TRight, TKey>(
        IEnumerable<TLeft> leftInput,
        IEnumerable<TRight> rightInput,
        Func<TLeft, TKey> leftKeySelector,
        Func<TRight, TKey> rightKeySelector,
        IComparer<TKey>? keyComparer = null)
    {
        keyComparer ??= Comparer<TKey>.Default;

        var left = new List<TLeft>(leftInput);
        var right = new List<TRight>(rightInput);

        left.Sort((a, b) => keyComparer.Compare(leftKeySelector(a), leftKeySelector(b)));
        right.Sort((a, b) => keyComparer.Compare(rightKeySelector(a), rightKeySelector(b)));

        int i = 0;
        int j = 0;

        while (i < left.Count && j < right.Count)
        {
            TKey leftKey = leftKeySelector(left[i]);
            TKey rightKey = rightKeySelector(right[j]);
            int cmp = keyComparer.Compare(leftKey, rightKey);

            if (cmp < 0)
            {
                i++;
            }
            else if (cmp > 0)
            {
                j++;
            }
            else
            {
                // Find the full run of equal keys in both relations
                int iEnd = i + 1;
                while (iEnd < left.Count && keyComparer.Compare(leftKeySelector(left[iEnd]), leftKey) == 0)
                    iEnd++;

                int jEnd = j + 1;
                while (jEnd < right.Count && keyComparer.Compare(rightKeySelector(right[jEnd]), rightKey) == 0)
                    jEnd++;

                // Emit Cartesian product of the matching runs
                for (int l = i; l < iEnd; l++)
                {
                    for (int r = j; r < jEnd; r++)
                        yield return (left[l], right[r]);
                }

                i = iEnd;
                j = jEnd;
            }
        }
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})
