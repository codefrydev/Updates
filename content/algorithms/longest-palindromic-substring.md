---
title: "Longest palindromic substring"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Finding the longest contiguous palindromic substring in linear time using Manacher's algorithm."
tags: ["Algorithms", "Data Structures"]
keywords: ["Longest palindromic substring", "Manacher's algorithm", "Algorithms", "Data Structures"]
cover:
    image: "algorithms/covers/longest-palindromic-substring.png"
    alt: "Longest palindromic substring algorithm thumbnail"
---

The **longest palindromic substring** problem asks for a maximum-length contiguous substring of a given string $S$ of length $n$ that reads the same forwards and backwards. For example, in `"bananas"`, the longest palindromic substring is `"anana"` (length $5$). The solution is not necessarily unique (`"abracadabra"` has both `"aca"` and `"ada"` of length $3$).

Note that this differs from the *longest palindromic subsequence* problem, where characters need not be contiguous.

## Naive Approaches vs. Manacher's Algorithm

{{< algo-sim algo="longest-palindromic-substring" family="numerical" gif="../../algorithms/gifs/longest-palindromic-substring.gif" alt="Step-by-step visualization of Longest palindromic substring" >}}

A brute-force check over all $\binom{n}{2}$ substrings takes $O(n^3)$ time. Expanding outward from each of the $2n - 1$ possible centers (each character for odd-length palindromes and each gap between characters for even-length palindromes) improves this to $O(n^2)$ time and $O(1)$ auxiliary space.

**Manacher's algorithm** (1975) solves the problem in $O(n)$ time and $O(n)$ space by exploiting symmetry: when a palindrome is centered inside a larger previously discovered palindrome, its radius can be initialized from its mirror position rather than starting from $0$.

## How Manacher's Algorithm Works

### 1. Uniform Odd-Length Transformation

To handle odd and even palindromes uniformly, insert a separator character (such as `#`) between every character and at both ends, and optionally add distinct sentinel characters (`^` and `$`) at the boundaries to eliminate bounds checks:

$$T = \text{"\textasciicircum\#"} + s_0 + \text{"\#"} + s_1 + \text{"\#"} + \dots + s_{n-1} + \text{"\#\$"}$$

For $S = \text{"book"}$, $T = \text{"\textasciicircum\#b\#o\#o\#k\#\$"}$. Every palindrome in $S$ corresponds to an odd-length palindrome in $T$, and a palindrome of radius $P[i]$ in $T$ corresponds to a palindrome of length $P[i]$ in $S$.

### 2. Symmetry and Mirror Reuse

Maintain the rightmost palindrome discovered so far, with center $c$ and right boundary $r = c + P[c]$. When computing $P[i]$ for $i > c$:

- If $i < r$, its mirror index about $c$ is $i' = 2c - i$.
- By symmetry of the palindrome centered at $c$, $P[i]$ is guaranteed to be at least:

$$P[i] \ge \min(r - i,\; P[i'])$$

There are three cases:
1. $P[i'] < r - i$: The mirror palindrome lies strictly inside $[c - P[c], r]$, so $P[i] = P[i']$ exactly (no expansion needed).
2. $P[i'] > r - i$: The mirror palindrome extends past the left boundary of the outer palindrome, so $P[i] = r - i$ exactly (cannot extend past $r$ because the characters outside $[c - P[c], r]$ mismatch).
3. $P[i'] = r - i$: The mirror palindrome touches the left boundary, so we initialize $P[i] = r - i$ and attempt to expand further.

Whenever $i + P[i] > r$, we update $c = i$ and $r = i + P[i]$.

## Complexity

| Metric | Complexity | Notes |
| :--- | :--- | :--- |
| Time | $O(n)$ | $r$ is non-decreasing and advances at most $2n + 1$ times |
| Space | $O(n)$ | Transformed string $T$ and radius array $P$ |

Because the inner expansion loop only executes when $r$ increases (and $r \le 2n + 1$), the total number of character comparisons across the entire run is linear.

## C# Implementation

```csharp
using System;

public static class ManacherAlgorithm
{
    public static string LongestPalindrome(string s)
    {
        if (string.IsNullOrEmpty(s))
        {
            return string.Empty;
        }

        // Transform s into "^#a#b#...#$" to unify odd/even lengths and avoid bounds checks.
        int m = 2 * s.Length + 3;
        char[] t = new char[m];
        t[0] = '^';
        t[1] = '#';
        for (int i = 0; i < s.Length; i++)
        {
            t[2 * i + 2] = s[i];
            t[2 * i + 3] = '#';
        }
        t[m - 1] = '$';

        int[] p = new int[m];
        int center = 0;
        int right = 0;

        int maxRadius = 0;
        int maxCenter = 0;

        for (int i = 1; i < m - 1; i++)
        {
            int mirror = 2 * center - i;
            if (i < right)
            {
                p[i] = Math.Min(right - i, p[mirror]);
            }

            while (t[i + 1 + p[i]] == t[i - 1 - p[i]])
            {
                p[i]++;
            }

            if (i + p[i] > right)
            {
                center = i;
                right = i + p[i];
            }

            if (p[i] > maxRadius)
            {
                maxRadius = p[i];
                maxCenter = i;
            }
        }

        int start = (maxCenter - maxRadius - 1) / 2;
        return s.Substring(start, maxRadius);
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})
