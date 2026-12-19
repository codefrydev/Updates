---
title: "Berlekamp–Massey algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The Berlekamp–Massey algorithm finds the shortest linear-feedback shift register (LFSR) and minimal connection polynomial generating a given sequence over any field."
tags: ["Algorithms", "Numerical"]
keywords: ["Berlekamp–Massey algorithm", "LFSR", "BCH Decoding", "Linear Recurrence", "Finite Field"]
cover:
    image: "algorithms/covers/berlekamp-massey-algorithm.png"
    alt: "Berlekamp–Massey algorithm algorithm thumbnail"
---

The **Berlekamp–Massey algorithm** (Elwyn Berlekamp, 1968; James Massey, 1969) computes the shortest **linear-feedback shift register (LFSR)**—equivalently, the minimal-degree connection polynomial $C(x)$—that generates a given sequence $S_0, S_1, \dots, S_{N-1}$ over any field $\mathbb{F}$. Originally developed for decoding Bose–Chaudhuri–Hocquenghem (BCH) and Reed–Solomon codes, it is also widely used in cryptography to measure the *linear complexity* of keystreams and in symbolic computation to recover minimal polynomials of linear recurrences.

## Problem Formulation

{{< algo-sim algo="berlekamp-massey-algorithm" family="numerical" gif="../../algorithms/gifs/berlekamp-massey-algorithm.gif" alt="Step-by-step visualization of Berlekamp–Massey algorithm" >}}

Given a sequence $S_0, S_1, \dots, S_{N-1} \in \mathbb{F}$, we seek the smallest non-negative integer $L$ (the linear complexity) and coefficients $C_1, \dots, C_L \in \mathbb{F}$ forming $C(x) = 1 + C_1 x + \dots + C_L x^L$ such that:

$$S_n + \sum_{i=1}^{L} C_i S_{n-i} = 0 \qquad \text{for all } L \le n \le N - 1$$

## How It Works

The algorithm processes the sequence iteratively for $n = 0, 1, \dots, N-1$, maintaining:
- $C(x)$: the current connection polynomial of degree at most $L$.
- $B(x)$: a copy of the previous $C(x)$ from the last time $L$ was increased.
- $b$: the non-zero discrepancy at that last length update.
- $m$: the number of steps since $L$, $B(x)$, and $b$ were updated.

At step $n$:

1. **Compute discrepancy**:
   $$d = S_n + \sum_{i=1}^{L} C_i S_{n-i}$$
2. **If $d = 0$**: The current LFSR already predicts $S_n$. Increment $m \leftarrow m + 1$.
3. **If $d \ne 0$**: Cancel the discrepancy by subtracting a shifted multiple of $B(x)$:
   $$C_{\text{new}}(x) = C(x) - \frac{d}{b}\,x^m B(x)$$
   - If $2L \le n$, the register length must grow: update $L \leftarrow n + 1 - L$, save $B(x) \leftarrow C_{\text{old}}(x)$, set $b \leftarrow d$, and reset $m \leftarrow 1$.
   - Otherwise, keep $L$ unchanged and increment $m \leftarrow m + 1$.

For binary sequences over $\mathrm{GF}(2)$, $d/b = 1$, subtraction is XOR, and the algorithm simplifies to bitwise polynomial shifts.

## Complexity and Trade-offs

| Metric | Bound | Notes |
| --- | --- | --- |
| Time complexity | $O(N^2)$ | $N$ steps, each doing $O(L) \le O(N)$ field operations |
| Space complexity | $O(N)$ | Stores $C(x)$, $B(x)$, and the input sequence $S$ |

- **Field requirement**: Because the update divides by $b$, the elements must belong to a field (every non-zero element has a multiplicative inverse). The **Reeds–Sloane algorithm** generalizes it to rings $\mathbb{Z}/p^k\mathbb{Z}$.
- **BCH / Reed–Solomon decoding**: When $2t$ syndromes are supplied and at most $t$ errors occurred, Berlekamp–Massey recovers the exact error-locator polynomial in $O(t^2)$ operations—faster than Gaussian elimination in the Peterson–Gorenstein–Zierler method ($O(t^3)$).

## C# Implementation

The following C# implementation provides Berlekamp–Massey over a prime finite field $\mathbb{F}_p$ (demonstrated modulo $p = 998244353$) to recover the shortest linear recurrence of a sequence.

```csharp
using System;
using System.Collections.Generic;

public static class BerlekampMassey
{
    private static long ModPow(long baseVal, long exp, long mod)
    {
        long result = 1;
        baseVal %= mod;
        while (exp > 0)
        {
            if ((exp & 1) != 0) result = (result * baseVal) % mod;
            baseVal = (baseVal * baseVal) % mod;
            exp >>= 1;
        }
        return result;
    }

    private static long ModInv(long a, long mod) => ModPow((a % mod + mod) % mod, mod - 2, mod);

    /// <summary>
    /// Computes the shortest connection polynomial C(x) = [1, C_1, ..., C_L] over GF(mod)
    /// such that sum_{i=0..L} C_i * S[n - i] = 0 (mod p) for all n >= L.
    /// </summary>
    public static long[] FindMinimalPolynomial(long[] s, long mod)
    {
        int nLen = s.Length;
        var c = new List<long> { 1 };
        var b = new List<long> { 1 };
        int l = 0;
        int m = 1;
        long bb = 1;

        for (int n = 0; n < nLen; n++)
        {
            long d = s[n] % mod;
            for (int i = 1; i <= l; i++)
                d = (d + c[i] * s[n - i]) % mod;
            d = (d + mod) % mod;

            if (d == 0)
            {
                m++;
                continue;
            }

            var t = new List<long>(c);
            long coef = (d * ModInv(bb, mod)) % mod;

            while (c.Count < b.Count + m)
                c.Add(0);

            for (int i = 0; i < b.Count; i++)
                c[i + m] = (c[i + m] - coef * b[i] % mod + mod) % mod;

            if (2 * l <= n)
            {
                l = n + 1 - l;
                b = t;
                bb = d;
                m = 1;
            }
            else
            {
                m++;
            }
        }

        return c.ToArray();
    }

    public static void Main()
    {
        const long Mod = 998244353;
        // Sequence generated by a_n = 2*a_{n-1} + 3*a_{n-2}: 1, 1, 5, 13, 41, 121
        long[] seq = { 1, 1, 5, 13, 41, 121 };
        long[] poly = FindMinimalPolynomial(seq, Mod);

        // Expected C(x) = 1 - 2x - 3x^2 (mod 998244353)
        Console.WriteLine($"Linear complexity L = {poly.Length - 1}");
        Console.WriteLine($"C(x) coefficients: [{string.Join(", ", poly)}]");
    }
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})
