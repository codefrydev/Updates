---
title: "Robinson–Schensted correspondence"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A bijection between permutations and pairs of same-shape standard Young tableaux via Schensted row-insertion, linking combinatorics and representation theory."
tags: ["Algorithms", "Data Structures"]
keywords: ["Robinson–Schensted correspondence", "Algorithms", "Data Structures"]
cover:
    image: "algorithms/covers/robinson-schensted-correspondence.png"
    alt: "Robinson–Schensted correspondence algorithm thumbnail"
---

The **Robinson–Schensted correspondence** is a bijection between permutations $\sigma \in S_n$ and ordered pairs $(P, Q)$ of **standard Young tableaux** of the same shape $\lambda \vdash n$:

$$\sigma \;\longleftrightarrow\; (P, Q)$$

It establishes the classical enumerative identity:

$$\sum_{\lambda \vdash n} \left(f^\lambda\right)^2 = n!$$

where $f^\lambda$ is the number of standard Young tableaux of shape $\lambda$.

---

## The Schensted Algorithm

{{< algo-sim algo="robinson-schensted-correspondence" family="numerical" gif="../../algorithms/gifs/robinson-schensted-correspondence.gif" alt="Step-by-step visualization of Robinson–Schensted correspondence" >}}

Given a permutation $\sigma = (\sigma_1, \sigma_2, \dots, \sigma_n)$ of $\{1, 2, \dots, n\}$, start with empty tableaux $P_0 = Q_0 = \varnothing$. For $i = 1, \dots, n$:

1. **Row-insert** $x = \sigma_i$ into $P_{i-1}$ to obtain $P_i = (P_{i-1} \leftarrow \sigma_i)$ and the newly added cell $s = (r, c)$.
2. **Record** the step index $i$ in $Q_{i-1}$ at the exact same cell $s = (r, c)$ to obtain $Q_i$.

$P = P_n$ is called the **insertion tableau** and $Q = Q_n$ is the **recording tableau**.

### Row-Insertion ($T \leftarrow x$)

To insert a value $x$ into a tableau $T$ starting at row $r = 1$:
1. Find the smallest (leftmost) entry $y$ in row $r$ such that $y > x$.
2. If no such entry exists, append $x$ to the end of row $r$; the newly created cell $(r, c)$ is $s$, and insertion terminates.
3. Otherwise, **bump** $y$: replace $y$ with $x$ in row $r$, and recursively insert $y$ into row $r + 1$.

Because each bumped element is strictly larger than the element that displaced it, rows and columns remain strictly increasing at every step.

---

## Inverse Correspondence

Given any pair $(P, Q)$ of standard Young tableaux of the same shape with $n$ cells, the original permutation $\sigma$ is uniquely recovered by reversing the process for $i = n, n-1, \dots, 1$:

1. Locate $i$ in $Q$ at cell $(r, c)$ and remove it.
2. Remove the value $x$ at cell $(r, c)$ in $P$.
3. While $r > 1$, find the **largest** entry $y$ in row $r - 1$ such that $y < x$, swap $x$ with $y$, and move up to row $r - 1$.
4. The value $x$ bumped out of row $1$ is $\sigma_i$.

---

## Key Properties & Applications

- **Symmetry:** If $\sigma \leftrightarrow (P, Q)$, then the inverse permutation satisfies $\sigma^{-1} \leftrightarrow (Q, P)$.
- **Longest Increasing Subsequence (LIS):** The length of the first row of $P$ (and $Q$) equals the length of the LIS of $\sigma$.
- **Longest Decreasing Subsequence (LDS):** The length of the first column of $P$ (the number of rows) equals the length of the LDS of $\sigma$.
- **Greene's Theorem:** For any $k \ge 1$, the sum of the first $k$ row lengths $\lambda_1 + \dots + \lambda_k$ equals the maximum total size of a union of $k$ increasing subsequences of $\sigma$.
- **Erdős–Szekeres Theorem:** Since a Young diagram of size $n > rs$ must have either a first row of length $> r$ or a first column of length $> s$, any sequence of $rs + 1$ distinct numbers contains an increasing subsequence of length $r + 1$ or a decreasing subsequence of length $s + 1$.

### Complexity

Each insertion of $\sigma_i$ touches at most one element per row. With binary search on each row of length $O(\sqrt{n})$ on average (and $O(n)$ worst-case), a single insertion takes $O(h \log w)$ time, where $h$ is the number of rows and $w$ is the row width, giving $O(n^{3/2} \log n)$ typical time and $O(n^2)$ worst-case time for the full permutation.

---

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public static class RobinsonSchensted
{
    public static (List<List<int>> P, List<List<int>> Q) Encode(int[] permutation)
    {
        var p = new List<List<int>>();
        var q = new List<List<int>>();

        for (int step = 0; step < permutation.Length; step++)
        {
            int x = permutation[step];
            int row = 0;

            while (true)
            {
                if (row == p.Count)
                {
                    p.Add(new List<int> { x });
                    q.Add(new List<int> { step + 1 });
                    break;
                }

                List<int> currentRow = p[row];
                int idx = UpperBound(currentRow, x);

                if (idx == currentRow.Count)
                {
                    currentRow.Add(x);
                    q[row].Add(step + 1);
                    break;
                }

                // Bump currentRow[idx] to the next row
                (x, currentRow[idx]) = (currentRow[idx], x);
                row++;
            }
        }

        return (p, q);
    }

    public static int[] Decode(List<List<int>> pInput, List<List<int>> qInput)
    {
        // Clone so inputs are not mutated
        var p = pInput.ConvertAll(r => new List<int>(r));
        var q = qInput.ConvertAll(r => new List<int>(r));

        int n = 0;
        foreach (var row in q) n += row.Count;

        var permutation = new int[n];

        for (int step = n; step >= 1; step--)
        {
            int row = FindRowWithTail(q, step);
            q[row].RemoveAt(q[row].Count - 1);

            int x = p[row][^1];
            p[row].RemoveAt(p[row].Count - 1);
            if (p[row].Count == 0)
            {
                p.RemoveAt(row);
                q.RemoveAt(row);
            }

            while (row > 0)
            {
                row--;
                List<int> prevRow = p[row];
                // Largest element strictly less than x
                int idx = UpperBound(prevRow, x) - 1;
                (x, prevRow[idx]) = (prevRow[idx], x);
            }

            permutation[step - 1] = x;
        }

        return permutation;
    }

    private static int UpperBound(List<int> sorted, int target)
    {
        int lo = 0, hi = sorted.Count;
        while (lo < hi)
        {
            int mid = lo + (hi - lo) / 2;
            if (sorted[mid] <= target) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    private static int FindRowWithTail(List<List<int>> q, int value)
    {
        for (int r = 0; r < q.Count; r++)
        {
            if (q[r].Count > 0 && q[r][^1] == value)
                return r;
        }
        throw new ArgumentException("Invalid recording tableau Q.");
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})
