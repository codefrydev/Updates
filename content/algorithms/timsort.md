---
title: "Timsort"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Timsort is a hybrid, stable, adaptive sorting algorithm combining natural merge sort, binary insertion sort, and galloping merge."
tags: ["Algorithms", "Sorting"]
keywords: ["Timsort", "Algorithms", "Sorting"]
cover:
    image: "algorithms/covers/timsort.png"
    alt: "Timsort algorithm thumbnail"
---

**Timsort** is a hybrid, stable, adaptive sorting algorithm designed by Tim Peters in 2002 to exploit pre-existing order in real-world data. It combines **natural merge sort** with **binary insertion sort**, using a stack of pending runs and a **galloping** heuristic to minimize both comparisons and element moves.

Timsort served as Python's standard `list.sort` from 2.3 until 3.11 (when it was succeeded by Powersort) and is used in OpenJDK (`Arrays.sort` for objects), Android, V8, and Swift.

## How It Works

{{< algo-sim algo="timsort" family="sorting" gif="../../algorithms/gifs/timsort.gif" alt="Step-by-step visualization of Timsort" >}}

1. **Minimum Run Size (`minrun`)**:  
   Timsort computes $\text{minrun} \in [32, 64]$ from the array length $n$ by taking the 6 most significant bits of $n$ and adding $1$ if any remaining lower bits are set. This ensures $n / \text{minrun}$ is a power of two (or slightly less), keeping the merge tree balanced. For $n < 64$, $\text{minrun} = n$ and the algorithm reduces to insertion sort.

2. **Natural Run Detection**:  
   The input is scanned left-to-right to identify maximal **ascending** runs ($a_i \le a_{i+1}$) or **strictly descending** runs ($a_i > a_{i+1}$). Strictly descending runs are immediately reversed in place; requiring strict inequality preserves stability for equal keys. If a natural run is shorter than `minrun`, it is extended to $\min(\text{minrun}, \text{remaining})$ using **binary insertion sort**.

3. **Stack Invariants (Merge Policy)**:  
   Runs are pushed onto a stack. To keep merges balanced while preserving stability (only adjacent runs are merged), Timsort enforces invariants on the top runs $W, X, Y, Z$ (with $Z$ at the top of the stack):

   $$
   \lvert Z \rvert > \lvert Y \rvert + \lvert X \rvert \quad \text{and} \quad \lvert Y \rvert > \lvert X \rvert
   $$

   *(Checking the top four runs—fixing a 2015 formal verification bug discovered via the KeY prover—ensures the invariant holds throughout the entire stack.)* Whenever violated, $Y$ is merged with the smaller of $X$ and $Z$ until all invariants hold. After the input is exhausted, all remaining runs on the stack are merged from top to bottom.

4. **Trimmed Merge and Galloping Mode**:  
   Before merging adjacent runs $A$ and $B$, binary search locates where $B[0]$ belongs in $A$ and where $A[\text{len}(A)-1]$ belongs in $B$. Elements outside this range are already in their final positions. Only the smaller of the remaining slices is copied into temporary memory (at most $\lfloor n/2 \rfloor$ space), and merging proceeds left-to-right or right-to-left accordingly.  
   If `min_gallop` (initially 7) consecutive elements are drawn from the same run, Timsort switches to **galloping mode**: exponential search followed by binary search skips entire blocks of elements at once, dynamically adjusting `min_gallop` based on whether galloping succeeds.

## Complexity

| Case | Comparisons | Element Moves | Auxiliary Space |
| --- | --- | --- | --- |
| Best (sorted / reverse-sorted) | $\Theta(n)$ | $\Theta(n)$ | $O(1)$ |
| Average / Worst | $O(n \log n)$ | $O(n \log n)$ | $O(n)$ (at most $n/2$) |

More precisely, for an input with $r$ natural runs of lengths $n_1, \dots, n_r$, Timsort runs in $O(n + nH)$ time, where $H = -\sum_{i=1}^r \frac{n_i}{n} \log_2 \frac{n_i}{n}$ is the **run-length entropy**.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public static class Timsort
{
    private const int MinMerge = 32;

    public static void Sort<T>(T[] array) where T : IComparable<T>
    {
        int n = array.Length;
        if (n < 2)
            return;

        if (n < MinMerge)
        {
            int initRunLen = CountRunAndMakeAscending(array, 0, n);
            BinaryInsertionSort(array, 0, n, initRunLen);
            return;
        }

        int minRun = ComputeMinRun(n);
        var runs = new List<(int Base, int Len)>();

        int lo = 0;
        int remaining = n;
        while (remaining > 0)
        {
            int runLen = CountRunAndMakeAscending(array, lo, n);
            if (runLen < minRun)
            {
                int force = Math.Min(remaining, minRun);
                BinaryInsertionSort(array, lo, lo + force, lo + runLen);
                runLen = force;
            }

            runs.Add((lo, runLen));
            MergeCollapse(array, runs);

            lo += runLen;
            remaining -= runLen;
        }

        MergeForceCollapse(array, runs);
    }

    private static int ComputeMinRun(int n)
    {
        int r = 0;
        while (n >= MinMerge)
        {
            r |= n & 1;
            n >>= 1;
        }
        return n + r;
    }

    private static int CountRunAndMakeAscending<T>(T[] a, int lo, int hi)
        where T : IComparable<T>
    {
        int runHi = lo + 1;
        if (runHi == hi)
            return 1;

        if (a[runHi++].CompareTo(a[lo]) < 0)
        {
            while (runHi < hi && a[runHi].CompareTo(a[runHi - 1]) < 0)
                runHi++;
            Array.Reverse(a, lo, runHi - lo);
        }
        else
        {
            while (runHi < hi && a[runHi].CompareTo(a[runHi - 1]) >= 0)
                runHi++;
        }

        return runHi - lo;
    }

    private static void BinaryInsertionSort<T>(T[] a, int lo, int hi, int start)
        where T : IComparable<T>
    {
        if (start == lo)
            start++;

        for (; start < hi; start++)
        {
            T pivot = a[start];
            int left = lo;
            int right = start;

            while (left < right)
            {
                int mid = left + ((right - left) >> 1);
                if (pivot.CompareTo(a[mid]) < 0)
                    right = mid;
                else
                    left = mid + 1;
            }

            int n = start - left;
            if (n > 0)
                Array.Copy(a, left, a, left + 1, n);
            a[left] = pivot;
        }
    }

    private static void MergeCollapse<T>(T[] a, List<(int Base, int Len)> runs)
        where T : IComparable<T>
    {
        while (runs.Count > 1)
        {
            int n = runs.Count - 2;
            if ((n > 0 && runs[n - 1].Len <= runs[n].Len + runs[n + 1].Len) ||
                (n > 1 && runs[n - 2].Len <= runs[n - 1].Len + runs[n].Len))
            {
                if (runs[n - 1].Len < runs[n + 1].Len)
                    n--;
                MergeAt(a, runs, n);
            }
            else if (runs[n].Len <= runs[n + 1].Len)
            {
                MergeAt(a, runs, n);
            }
            else
            {
                break;
            }
        }
    }

    private static void MergeForceCollapse<T>(T[] a, List<(int Base, int Len)> runs)
        where T : IComparable<T>
    {
        while (runs.Count > 1)
        {
            int n = runs.Count - 2;
            if (n > 0 && runs[n - 1].Len < runs[n + 1].Len)
                n--;
            MergeAt(a, runs, n);
        }
    }

    private static void MergeAt<T>(T[] a, List<(int Base, int Len)> runs, int i)
        where T : IComparable<T>
    {
        var (base1, len1) = runs[i];
        var (base2, len2) = runs[i + 1];

        runs[i] = (base1, len1 + len2);
        runs.RemoveAt(i + 1);

        // Trim elements already in place
        int k = GallopRight(a[base2], a, base1, len1);
        base1 += k;
        len1 -= k;
        if (len1 == 0)
            return;

        len2 = GallopLeft(a[base1 + len1 - 1], a, base2, len2);
        if (len2 == 0)
            return;

        if (len1 <= len2)
            MergeLo(a, base1, len1, base2, len2);
        else
            MergeHi(a, base1, len1, base2, len2);
    }

    private static int GallopRight<T>(T key, T[] a, int baseIdx, int len)
        where T : IComparable<T>
    {
        int lo = 0, hi = len;
        while (lo < hi)
        {
            int mid = lo + ((hi - lo) >> 1);
            if (key.CompareTo(a[baseIdx + mid]) < 0)
                hi = mid;
            else
                lo = mid + 1;
        }
        return lo;
    }

    private static int GallopLeft<T>(T key, T[] a, int baseIdx, int len)
        where T : IComparable<T>
    {
        int lo = 0, hi = len;
        while (lo < hi)
        {
            int mid = lo + ((hi - lo) >> 1);
            if (a[baseIdx + mid].CompareTo(key) < 0)
                lo = mid + 1;
            else
                hi = mid;
        }
        return lo;
    }

    private static void MergeLo<T>(T[] a, int base1, int len1, int base2, int len2)
        where T : IComparable<T>
    {
        T[] tmp = new T[len1];
        Array.Copy(a, base1, tmp, 0, len1);

        int i = 0, j = base2, dest = base1;
        int end2 = base2 + len2;

        while (i < len1 && j < end2)
        {
            if (a[j].CompareTo(tmp[i]) < 0)
                a[dest++] = a[j++];
            else
                a[dest++] = tmp[i++];
        }

        if (i < len1)
            Array.Copy(tmp, i, a, dest, len1 - i);
    }

    private static void MergeHi<T>(T[] a, int base1, int len1, int base2, int len2)
        where T : IComparable<T>
    {
        T[] tmp = new T[len2];
        Array.Copy(a, base2, tmp, 0, len2);

        int i = base1 + len1 - 1;
        int j = len2 - 1;
        int dest = base2 + len2 - 1;

        while (i >= base1 && j >= 0)
        {
            if (tmp[j].CompareTo(a[i]) < 0)
                a[dest--] = a[i--];
            else
                a[dest--] = tmp[j--];
        }

        if (j >= 0)
            Array.Copy(tmp, 0, a, dest - j, j + 1);
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})
