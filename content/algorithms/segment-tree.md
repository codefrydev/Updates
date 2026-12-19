---
title: "Segment tree"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A binary tree data structure for answering associative range queries and point/range updates over an array or interval set in O(log n) time."
tags: ["Algorithms", "Data Structures"]
keywords: ["Segment tree", "Algorithms", "Data Structures"]
cover:
    image: "algorithms/covers/segment-tree.png"
    alt: "Segment tree algorithm thumbnail"
---

A **segment tree** is a balanced binary tree data structure that answers queries over contiguous sub-arrays (segments) for any **associative** operation (such as sum, minimum, maximum, GCD, or matrix product) in $O(\log n)$ time, while also supporting point or range updates in $O(\log n)$ time.

---

## Range-Query Segment Tree (Array Form)

{{< algo-sim algo="segment-tree" family="numerical" gif="../../algorithms/gifs/segment-tree.gif" alt="Step-by-step visualization of Segment tree" >}}

Given an array $A[0 \dots n-1]$ and a monoid $(S, \oplus, e)$ where $\oplus$ is associative and $e$ is the identity element:
- **Leaves** store individual elements $A[i]$.
- **Internal nodes** store the combined value $v_{\text{left}} \oplus v_{\text{right}}$ over their covered range $[l, r]$.

Because any range $[L, R] \subseteq [0, n-1]$ can be decomposed into at most $2 \lceil \log_2 n \rceil$ disjoint tree nodes, both queries and updates visit $O(\log n)$ nodes.

### Complexity

| Operation | Time Complexity | Space Complexity |
| :--- | :--- | :--- |
| **Build** | $O(n)$ | $O(n)$ ($2n$ iterative or $4n$ recursive) |
| **Point Update** | $O(\log n)$ | $O(1)$ auxiliary |
| **Range Query $[L, R]$** | $O(\log n)$ | $O(1)$ auxiliary |
| **Range Update (with Lazy Propagation)** | $O(\log n)$ | $O(n)$ lazy tags |

### Iterative ($2n$) Layout

An iterative bottom-up segment tree stores the tree in a flat array `tree` of size $2n$:
- Leaves live at indices $n, n+1, \dots, 2n-1$.
- Internal node $i \in [1, n-1]$ has children $2i$ and $2i+1$.
- Parent of node $i$ is $\lfloor i / 2 \rfloor$.

This avoids recursion overhead and uses exactly $2n$ memory.

---

## Geometric Interval Segment Tree (Bentley, 1977)

In computational geometry, Jon Bentley's original segment tree stores a static set $I$ of $n$ intervals $[x_i, x'_i]$ to answer **point-stabbing queries** (finding all intervals containing a query point $q_x$):
1. Sort all distinct endpoints $p_1 < p_2 < \dots < p_m$ to partition $\mathbb{R}$ into **elementary intervals** $(-\infty, p_1), [p_1, p_1], (p_1, p_2), \dots, (p_m, +\infty)$.
2. Build a balanced binary tree over these elementary intervals.
3. Store each interval $X \in I$ in the **canonical subset** of the highest nodes $v$ whose span $\operatorname{Int}(v) \subseteq X$ (while $\operatorname{Int}(\operatorname{parent}(v)) \nsubseteq X$).

Each interval is stored at most twice per tree level, giving $O(n \log n)$ space and build time, and $O(\log n + k)$ query time to report all $k$ stabbing intervals.

---

## C# Implementation

Below is a generic, iterative $2n$ **Segment Tree** in C# supporting any associative operation (e.g., sum, min, max, GCD) over half-open ranges `[left, right)`.

```csharp
using System;

public sealed class SegmentTree<T>
{
    private readonly int _n;
    private readonly T[] _tree;
    private readonly T _identity;
    private readonly Func<T, T, T> _combine;

    public SegmentTree(ReadOnlySpan<T> initialValues, T identity, Func<T, T, T> combine)
    {
        _n = initialValues.Length;
        _identity = identity;
        _combine = combine ?? throw new ArgumentNullException(nameof(combine));
        _tree = new T[2 * _n];

        for (int i = 0; i < _n; i++)
            _tree[_n + i] = initialValues[i];

        for (int i = _n - 1; i > 0; i--)
            _tree[i] = _combine(_tree[2 * i], _tree[2 * i + 1]);
    }

    /// <summary>
    /// Updates element at index (0-based) to value in O(log n) time.
    /// </summary>
    public void Update(int index, T value)
    {
        if ((uint)index >= (uint)_n)
            throw new ArgumentOutOfRangeException(nameof(index));

        int pos = index + _n;
        _tree[pos] = value;

        while (pos > 1)
        {
            pos >>= 1;
            _tree[pos] = _combine(_tree[2 * pos], _tree[2 * pos + 1]);
        }
    }

    /// <summary>
    /// Queries the associative aggregate over the half-open range [left, right) in O(log n) time.
    /// </summary>
    public T Query(int left, int right)
    {
        if (left < 0 || right > _n || left > right)
            throw new ArgumentOutOfRangeException(nameof(left), "Invalid range [left, right).");

        T resLeft = _identity;
        T resRight = _identity;

        int l = left + _n;
        int r = right + _n;

        while (l < r)
        {
            if ((l & 1) == 1)
                resLeft = _combine(resLeft, _tree[l++]);
            if ((r & 1) == 1)
                resRight = _combine(_tree[--r], resRight);

            l >>= 1;
            r >>= 1;
        }

        return _combine(resLeft, resRight);
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})
