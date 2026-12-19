---
title: "Fenwick tree"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A compact array-backed tree (Binary Indexed Tree) supporting O(log n) point updates, prefix sums, range sums, and rank queries."
tags: ["Algorithms", "Data Structures"]
keywords: ["Fenwick tree", "Binary indexed tree", "BIT", "Algorithms", "Data Structures", "Prefix sum"]
cover:
    image: "algorithms/covers/fenwick-tree.png"
    alt: "Fenwick tree algorithm thumbnail"
---

A **Fenwick tree** (or **Binary Indexed Tree**, BIT) is an implicit tree stored in a flat array that maintains dynamic prefix sums. Originally proposed by Boris Ryabko (1989) and popularized by Peter Fenwick (1994), it bridges the gap between a raw array ($O(1)$ update, $O(n)$ prefix sum) and a prefix-sum array ($O(n)$ update, $O(1)$ prefix sum) by performing both operations in $O(\log n)$ time.

## Index Arithmetic and Structure

{{< algo-sim algo="fenwick-tree" family="numerical" gif="../../algorithms/gifs/fenwick-tree.gif" alt="Step-by-step visualization of Fenwick tree" >}}

Using 1-based indexing for an array $A[1..n]$, let $\operatorname{lsb}(i) = i \mathbin{\&} (-i)$ denote the value of the least significant set bit of $i$ (the largest power of $2$ dividing $i$). Each entry $F[i]$ of the Fenwick array stores the sum of the half-open range $(i - \operatorname{lsb}(i),\, i]$:

$$
F[i] = \sum_{k = i - \operatorname{lsb}(i) + 1}^{i} A[k]
$$

This single array encodes three implicit trees:

1. **Interrogation (Prefix Sum) Tree**: The parent of $i$ is $i - \operatorname{lsb}(i)$. Walking upward to $0$ sums disjoint power-of-two blocks covering $[1, i]$.
2. **Update Tree**: The parent of $i$ is $i + \operatorname{lsb}(i)$. Walking upward while $i \le n$ updates every block whose range contains $A[i]$.
3. **Search (Rank) Tree**: Walking downward via **binary lifting** (testing powers of two from $\lfloor \log_2 n \rfloor$ down to $0$) finds the smallest index $i$ whose prefix sum reaches a target threshold in $O(\log n)$ time.

## Complexity

| Operation | Time Complexity | Space Complexity |
| :--- | :--- | :--- |
| Construction from array | $O(n)$ | $O(n)$ |
| Point update (`Add`) | $O(\log n)$ | $O(1)$ auxiliary |
| Prefix / Range sum | $O(\log n)$ | $O(1)$ auxiliary |
| Rank query (`LowerBound`) | $O(\log n)$ | $O(1)$ auxiliary |

Compared to a segment tree, a Fenwick tree uses half the memory ($n$ vs. $2n$–$4n$ elements), has lower constant factors, and requires only a few lines of code—though it is limited to invertible associative operations (such as addition or XOR) for arbitrary range queries.

## C# Implementation

```csharp
using System;

public sealed class FenwickTree
{
    private readonly long[] _tree;
    private readonly int _n;

    public FenwickTree(int size)
    {
        if (size < 0) throw new ArgumentOutOfRangeException(nameof(size));
        _n = size;
        _tree = new long[size + 1];
    }

    /// <summary>
    /// Constructs a Fenwick tree from 0-based values in O(n) time.
    /// </summary>
    public FenwickTree(ReadOnlySpan<long> values) : this(values.Length)
    {
        for (int i = 1; i <= _n; i++)
        {
            _tree[i] += values[i - 1];
            int parent = i + (i & -i);
            if (parent <= _n)
            {
                _tree[parent] += _tree[i];
            }
        }
    }

    /// <summary>
    /// Adds delta to 0-based index in O(log n) time.
    /// </summary>
    public void Add(int index, long delta)
    {
        int i = index + 1;
        while (i <= _n)
        {
            _tree[i] += delta;
            i += i & -i;
        }
    }

    /// <summary>
    /// Returns the sum of elements in [0..index] inclusive in O(log n) time.
    /// </summary>
    public long PrefixSum(int index)
    {
        long sum = 0;
        int i = Math.Min(index + 1, _n);
        while (i > 0)
        {
            sum += _tree[i];
            i -= i & -i;
        }
        return sum;
    }

    /// <summary>
    /// Returns the sum of elements in [left..right] inclusive.
    /// </summary>
    public long RangeSum(int left, int right)
    {
        if (left > right) return 0;
        return PrefixSum(right) - (left > 0 ? PrefixSum(left - 1) : 0);
    }

    /// <summary>
    /// Finds the smallest 0-based index where PrefixSum(index) >= target (requires non-negative values).
    /// Returns Size if total sum is less than target.
    /// </summary>
    public int LowerBound(long target)
    {
        if (target <= 0) return 0;

        int pos = 0;
        long running = 0;
        int bit = 1;
        while ((bit << 1) <= _n) bit <<= 1;

        for (; bit > 0; bit >>= 1)
        {
            int next = pos + bit;
            if (next <= _n && running + _tree[next] < target)
            {
                pos = next;
                running += _tree[next];
            }
        }
        return pos; // 0-based index of the element reaching >= target
    }

    public static void Main()
    {
        var bit = new FenwickTree(new long[] { 3, 2, -1, 6, 5, 4, -3, 3 });
        Console.WriteLine($"PrefixSum(4): {bit.PrefixSum(4)}");       // 15
        Console.WriteLine($"RangeSum(2, 5): {bit.RangeSum(2, 5)}");  // 14
        bit.Add(3, 4);
        Console.WriteLine($"After Add(3, 4), RangeSum(2, 5): {bit.RangeSum(2, 5)}"); // 18
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})
