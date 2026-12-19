---
title: "Pattern search"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The Boyer–Moore string-search algorithm finds occurrences of a pattern in text in sublinear average time by matching right-to-left and skipping alignments."
tags: ["Algorithms", "Optimization"]
keywords: ["Pattern search", "Algorithms", "Optimization"]
cover:
    image: "algorithms/covers/pattern-search.png"
    alt: "Pattern search algorithm thumbnail"
---

In string matching, the **Boyer–Moore pattern search algorithm** locates all occurrences of a pattern $P$ of length $m$ inside a text $T$ of length $n$. Unlike naive left-to-right scanning, Boyer–Moore preprocesses $P$ (not $T$) and compares characters **from right to left**—starting at the tail of $P$—allowing it to skip large portions of $T$ without inspecting every character.

## How It Works

{{< algo-sim algo="pattern-search" family="optimization" gif="../../algorithms/gifs/pattern-search.gif" alt="Step-by-step visualization of Pattern search" >}}

At alignment $s \in [0, n - m]$, the algorithm compares $P[j]$ against $T[s + j]$ for $j = m - 1$ down to $0$:
- If $j$ reaches $-1$, a match is found at index $s$.
- If a mismatch occurs at $T[s + j] \neq P[j]$, the pattern shifts right by the maximum of two preprocessed rules:

1. **Bad-Character Rule**: Let $\text{last}[c]$ be the rightmost index of character $c$ in $P$ (or $-1$ if absent). To align the mismatched text character $c = T[s + j]$ with its occurrence in $P$, shift by:

$$\Delta_{\text{bc}} = \max\bigl(1, \; j - \text{last}[c]\bigr)$$

2. **Good-Suffix Rule**: If a non-empty suffix $t = P[j+1 \dots m-1]$ matched before the mismatch at $j$, shift $P$ right so that either:
   - The rightmost earlier copy of $t$ in $P$ (preceded by a character $\neq P[j]$) aligns with $t$ in $T$, or
   - The longest prefix of $P$ that matches a suffix of $t$ aligns with that suffix, or
   - Otherwise, shift by $m$.

Taking $\Delta = \max(\Delta_{\text{bc}}, \Delta_{\text{gs}})$ guarantees no valid match is skipped while maximizing forward jumps.

## Complexity

| Case | Time Complexity | Space Complexity |
| :--- | :--- | :--- |
| Preprocessing | $O(m + \lvert\Sigma\rvert)$ | $O(m + \lvert\Sigma\rvert)$ |
| Average / Typical search | $O(n / m)$ (sublinear) | — |
| Worst case (without Galil rule) | $O(n \cdot m)$ | — |
| Worst case (with Galil rule) | $O(n + m)$ | — |

- **Galil's Optimization**: Remembers the matched suffix boundary from the previous alignment so already-verified characters are not re-compared, restoring $O(n + m)$ worst-case time even on repetitive inputs like $P = \text{"aaa"}$ in $T = \text{"aaaa...a"}$.
- **Boyer–Moore–Horspool**: A simpler variant that drops the good-suffix table and shifts solely using the character aligned with $P[m - 1]$, often matching or beating full Boyer–Moore on natural-language text.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public static class BoyerMooreSearch
{
    private const int AlphabetSize = 256;

    private static int[] BuildBadCharTable(string pattern)
    {
        var last = new int[AlphabetSize];
        Array.Fill(last, -1);
        for (int i = 0; i < pattern.Length; i++)
        {
            last[pattern[i] & 0xFF] = i;
        }
        return last;
    }

    private static int[] BuildGoodSuffixTable(string pattern)
    {
        int m = pattern.Length;
        var shift = new int[m + 1];
        var borderPos = new int[m + 1];

        int i = m;
        int j = m + 1;
        borderPos[i] = j;

        while (i > 0)
        {
            while (j <= m && pattern[i - 1] != pattern[j - 1])
            {
                if (shift[j] == 0)
                    shift[j] = j - i;
                j = borderPos[j];
            }
            i--;
            j--;
            borderPos[i] = j;
        }

        j = borderPos[0];
        for (int k = 0; k <= m; k++)
        {
            if (shift[k] == 0)
                shift[k] = j;
            if (k == j)
                j = borderPos[j];
        }

        return shift;
    }

    public static List<int> FindAll(string text, string pattern)
    {
        var matches = new List<int>();
        if (string.IsNullOrEmpty(pattern) || pattern.Length > text.Length)
            return matches;

        int n = text.Length;
        int m = pattern.Length;
        int[] badChar = BuildBadCharTable(pattern);
        int[] goodSuffix = BuildGoodSuffixTable(pattern);

        int s = 0;
        while (s <= n - m)
        {
            int j = m - 1;
            while (j >= 0 && pattern[j] == text[s + j])
                j--;

            if (j < 0)
            {
                matches.Add(s);
                s += goodSuffix[0];
            }
            else
            {
                int bcShift = j - badChar[text[s + j] & 0xFF];
                int gsShift = goodSuffix[j + 1];
                s += Math.Max(1, Math.Max(bcShift, gsShift));
            }
        }

        return matches;
    }

    public static void Main()
    {
        string text = "HERE IS A SIMPLE EXAMPLE OF PATTERN SEARCH EXAMPLE";
        string pattern = "EXAMPLE";
        List<int> indices = FindAll(text, pattern);
        Console.WriteLine($"Matches at indices: [{string.Join(", ", indices)}]");
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
