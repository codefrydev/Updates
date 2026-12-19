---
title: "Verhoeff algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A decimal check-digit checksum algorithm using the dihedral group D5 to detect all single-digit and adjacent transposition errors."
tags: ["Algorithms", "Data Structures"]
keywords: ["Verhoeff algorithm", "Algorithms", "Data Structures"]
cover:
    image: "algorithms/covers/verhoeff-algorithm.png"
    alt: "Verhoeff algorithm algorithm thumbnail"
---

The **Verhoeff algorithm**, published by Jacobus Verhoeff in 1969, is a decimal check-digit algorithm that detects **100% of single-digit substitution errors** and **100% of adjacent two-digit transposition errors**. Unlike simpler modular checksums (such as the Luhn algorithm, which fails on transpositions like `09` $\leftrightarrow$ `90`), the Verhoeff algorithm operates over the non-commutative **dihedral group $D_5$** of order 10.

## Mathematical Foundation

{{< algo-sim algo="verhoeff-algorithm" family="numerical" gif="../../algorithms/gifs/verhoeff-algorithm.gif" alt="Step-by-step visualization of Verhoeff algorithm" >}}

The algorithm maps the decimal digits $\{0, \dots, 9\}$ to the 10 elements of $D_5$ (the symmetry group of a regular pentagon) and uses three precomputed lookup tables:

1. **Multiplication table $d(j, k)$:** The $10 \times 10$ Cayley table of $D_5$. Because $D_5$ is non-commutative ($d(j, k) \neq d(k, j)$ in general), adjacent transpositions produce different checksums.
2. **Inverse table $\text{inv}(j)$:** The group inverse satisfying $d(j, \text{inv}(j)) = 0$.
3. **Position permutation table $p(i \bmod 8, n)$:** Applies a fixed permutation $\sigma = (1\;5\;8\;9\;4\;2\;7\;0)(3\;6)$ iteratively $i$ times to digit $n$ at right-to-left position $i$.

For digits $n_0, n_1, \dots, n_{k-1}$ ordered from **right to left** (with $n_0$ as the check digit), the checksum is valid if and only if:

$$c = d\bigl(\dots d\bigl(d(0, p(0, n_0)),\, p(1, n_1)\bigr), \dots,\, p(k - 1 \bmod 8, n_{k-1})\bigr) = 0.$$

To compute a check digit for an unpadded number, append `0` as $n_0$, evaluate $c$, and set the check digit to $\text{inv}(c)$.

## Error Detection Properties

| Error Type | Pattern | Detection Rate |
| :--- | :--- | :--- |
| Single-digit substitution | $a \to b$ | 100% |
| Adjacent transposition | $ab \to ba$ | 100% |
| Twin error | $aa \to bb$ | ~95.6% |
| Jump transposition | $abc \to cba$ | ~94.2% |
| Phonetic error (e.g., 15 $\leftrightarrow$ 50) | $1a \to a0$ | ~95.3% |

A closely related alternative with similar detection guarantees is the **Damm algorithm**, which uses a single quasigroup table instead of three separate tables.

## Complexity and Applications

- **Time Complexity:** $O(k)$ for a $k$-digit number, requiring only table lookups.
- **Space Complexity:** $O(1)$ (fixed tables totaling 190 bytes).
- **Applications:** Indian Aadhaar identification numbers, German Deutschemark banknotes, Irish Meter Registration System Operator numbers, and SNOMED Clinical Terms identifiers.

## C# Implementation

```csharp
using System;

public static class Verhoeff
{
    private static readonly int[,] D =
    {
        { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 },
        { 1, 2, 3, 4, 0, 6, 7, 8, 9, 5 },
        { 2, 3, 4, 0, 1, 7, 8, 9, 5, 6 },
        { 3, 4, 0, 1, 2, 8, 9, 5, 6, 7 },
        { 4, 0, 1, 2, 3, 9, 5, 6, 7, 8 },
        { 5, 9, 8, 7, 6, 0, 4, 3, 2, 1 },
        { 6, 5, 9, 8, 7, 1, 0, 4, 3, 2 },
        { 7, 6, 5, 9, 8, 2, 1, 0, 4, 3 },
        { 8, 7, 6, 5, 9, 3, 2, 1, 0, 4 },
        { 9, 8, 7, 6, 5, 4, 3, 2, 1, 0 }
    };

    private static readonly int[,] P =
    {
        { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 },
        { 1, 5, 7, 6, 2, 8, 3, 0, 9, 4 },
        { 5, 8, 0, 3, 7, 9, 6, 1, 4, 2 },
        { 8, 9, 1, 6, 0, 4, 3, 5, 2, 7 },
        { 9, 4, 5, 3, 1, 2, 6, 8, 7, 0 },
        { 4, 2, 8, 6, 5, 7, 3, 9, 0, 1 },
        { 2, 7, 9, 3, 8, 0, 6, 4, 1, 5 },
        { 7, 0, 4, 6, 9, 1, 3, 2, 5, 8 }
    };

    private static readonly int[] Inv = { 0, 4, 3, 2, 1, 5, 6, 7, 8, 9 };

    /// <summary>
    /// Computes the Verhoeff check digit for a string of decimal digits.
    /// </summary>
    public static int ComputeCheckDigit(ReadOnlySpan<char> digits)
    {
        int c = 0;
        int pos = 1; // Position 0 is reserved for the check digit itself
        for (int i = digits.Length - 1; i >= 0; i--)
        {
            int digit = ParseDigit(digits[i]);
            c = D[c, P[pos & 7, digit]];
            pos++;
        }
        return Inv[c];
    }

    /// <summary>
    /// Validates a string of decimal digits whose last character is the check digit.
    /// </summary>
    public static bool Validate(ReadOnlySpan<char> digitsWithCheck)
    {
        if (digitsWithCheck.IsEmpty)
            return false;

        int c = 0;
        int pos = 0;
        for (int i = digitsWithCheck.Length - 1; i >= 0; i--)
        {
            int digit = ParseDigit(digitsWithCheck[i]);
            c = D[c, P[pos & 7, digit]];
            pos++;
        }
        return c == 0;
    }

    private static int ParseDigit(char ch)
    {
        if (ch is < '0' or > '9')
            throw new ArgumentException($"Invalid decimal digit: '{ch}'.");
        return ch - '0';
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})
