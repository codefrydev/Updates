---
title: "Burrows–Wheeler transform"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The Burrows–Wheeler transform (BWT) is a reversible block-sorting permutation that groups identical characters into runs to improve downstream compression."
tags: ["Algorithms", "Compression"]
keywords: ["Burrows–Wheeler transform", "BWT", "LF-mapping", "Suffix Array", "Compression"]
cover:
    image: "algorithms/covers/burrows-wheeler-transform.png"
    alt: "Burrows–Wheeler transform algorithm thumbnail"
---

The **Burrows–Wheeler transform (BWT)** is a reversible block-sorting transformation that permutes a string so that identical characters tend to cluster into contiguous runs. Although the BWT does not compress data by itself, those runs make subsequent stages—such as the **move-to-front (MTF)** transform, **run-length encoding (RLE)**, and entropy coding—substantially more effective. It is the core preprocessing step in `bzip2` and the foundation of compressed full-text indexes such as the **FM-index**.

## How It Works

{{< algo-sim algo="burrows-wheeler-transform" family="compression" gif="../../algorithms/gifs/burrows-wheeler-transform.gif" alt="Step-by-step visualization of Burrows–Wheeler transform" >}}

### Forward Transform

Given an input string $S$ of length $n$:

1. Form all $n$ cyclic rotations of $S$.
2. Sort the rotations lexicographically to form the $n \times n$ Burrows–Wheeler matrix $M$.
3. Output the last column $L$ of $M$, together with the 0-based row index $I$ of the original string $S$ (alternatively, append a unique sentinel character $\$$ smaller than every symbol in the alphabet so $I$ is implicitly the row ending in $\$$).

For $S = \text{"BANANA"}$ ($n = 6$), the sorted cyclic rotations are:

| Row | Rotation | $F$ (first) | $L$ (last) |
| --- | --- | --- | --- |
| 0 | `ABANAN` | `A` | `N` |
| 1 | `ANABAN` | `A` | `N` |
| 2 | `ANANAB` | `A` | `B` |
| 3 | `BANANA` | `B` | `A` |
| 4 | `NABANA` | `N` | `A` |
| 5 | `NANABA` | `N` | `A` |

The transform outputs $L = \text{"NNBAAA"}$ and primary index $I = 3$.

Notice why clustering happens: every occurrence of a frequent context (such as `"ANA"` or `"the "` in English text) is grouped together in $M$, and the character immediately preceding that context appears in the corresponding positions of $L$.

### Suffix Array Formulation

Explicitly materializing the $n \times n$ matrix takes $O(n^2)$ space. Instead, if a unique end-of-string sentinel $\$$ is appended and $\text{SA}$ is the suffix array of $S\$$, then:

$$\text{BWT}[i] = \begin{cases} S[\text{SA}[i] - 1], & \text{if } \text{SA}[i] > 0 \cr \$, & \text{otherwise} \end{cases}$$

Using a linear-time suffix array construction algorithm (such as SA-IS), the BWT can be computed in $O(n)$ time and $O(n)$ space.

### Inverse Transform via LF-Mapping

The BWT is invertible because of the **last-to-first (LF) property**: the $k$-th occurrence of any character $c$ in the last column $L$ corresponds to the same character instance in the original string as the $k$-th occurrence of $c$ in the first column $F$.

Since $F$ is simply the characters of $L$ in sorted order, we can compute the mapping $\text{LF}(i)$ in $O(n)$ time:

$$\text{LF}(i) = C[L[i]] + \text{rank}_{L[i]}(L, i)$$

where $C[c]$ is the total count of characters in $L$ strictly smaller than $c$, and $\text{rank}_c(L, i)$ is the number of occurrences of $c$ in $L[0 \dots i-1]$. Starting at $i = I$ and stepping $i \leftarrow \text{LF}(i)$ for $n$ iterations yields the original string from right to left.

## Complexity & Trade-offs

| Operation | Naive Matrix Sort | Suffix Array / LF-Mapping |
| --- | --- | --- |
| Forward Time | $O(n^2 \log n)$ | $O(n)$ (SA-IS) or $O(n \log n)$ |
| Forward Space | $O(n^2)$ | $O(n)$ |
| Inverse Time | $O(n^2 \log n)$ | $O(n)$ |
| Inverse Space | $O(n^2)$ | $O(n)$ |

- **Strengths**: Captures high-order context without storing an explicit statistical model; pairs naturally with MTF + entropy coding and enables backward search in $O(m)$ time for a pattern of length $m$ via the FM-index.
- **Weaknesses**: Operates on blocks (e.g., 100–900 kB in `bzip2`), requiring random-access memory proportional to the block size and making it slower than LZ77-based compressors like DEFLATE on small or streaming inputs.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public static class BurrowsWheelerTransform
{
    public static (string Transformed, int PrimaryIndex) Encode(string input)
    {
        if (string.IsNullOrEmpty(input))
            return (string.Empty, 0);

        int n = input.Length;
        int[] indices = new int[n];
        for (int i = 0; i < n; i++)
            indices[i] = i;

        Array.Sort(indices, (a, b) =>
        {
            for (int k = 0; k < n; k++)
            {
                char ca = input[(a + k) % n];
                char cb = input[(b + k) % n];
                if (ca != cb)
                    return ca.CompareTo(cb);
            }
            return 0;
        });

        char[] lastCol = new char[n];
        int primaryIndex = 0;
        for (int i = 0; i < n; i++)
        {
            int rot = indices[i];
            if (rot == 0)
                primaryIndex = i;
            lastCol[i] = input[(rot - 1 + n) % n];
        }

        return (new string(lastCol), primaryIndex);
    }

    public static string Decode(string transformed, int primaryIndex)
    {
        if (string.IsNullOrEmpty(transformed))
            return string.Empty;

        int n = transformed.Length;
        var counts = new SortedDictionary<char, int>();
        foreach (char c in transformed)
            counts[c] = counts.TryGetValue(c, out int count) ? count + 1 : 1;

        var startOffset = new Dictionary<char, int>(counts.Count);
        int cumulative = 0;
        foreach (var kvp in counts)
        {
            startOffset[kvp.Key] = cumulative;
            cumulative += kvp.Value;
        }

        var seen = new Dictionary<char, int>(counts.Count);
        int[] lf = new int[n];
        for (int i = 0; i < n; i++)
        {
            char c = transformed[i];
            int rank = seen.TryGetValue(c, out int r) ? r : 0;
            seen[c] = rank + 1;
            lf[i] = startOffset[c] + rank;
        }

        char[] result = new char[n];
        int idx = primaryIndex;
        for (int k = n - 1; k >= 0; k--)
        {
            result[k] = transformed[idx];
            idx = lf[idx];
        }

        return new string(result);
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
