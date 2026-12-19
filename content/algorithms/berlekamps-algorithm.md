---
title: "Berlekamp's algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Berlekamp's algorithm is a deterministic method for factoring square-free polynomials over finite fields using linear algebra over the Berlekamp subalgebra and polynomial GCDs."
tags: ["Algorithms", "Numerical"]
keywords: ["Berlekamp's algorithm", "Polynomial Factorization", "Finite Field", "Berlekamp Matrix", "Computer Algebra"]
cover:
    image: "algorithms/covers/berlekamps-algorithm.png"
    alt: "Berlekamp's algorithm algorithm thumbnail"
---

**Berlekamp's algorithm** (Elwyn Berlekamp, 1967) is a deterministic algorithm for factoring a square-free polynomial $f(x)$ of degree $n$ over a finite field $\mathbb{F}_q$. By reducing polynomial factorization to finding the null space of an $n \times n$ matrix over $\mathbb{F}_q$ and computing polynomial greatest common divisors (GCDs), it decomposes $f(x)$ into its irreducible factors.

## Algebraic Foundation

{{< algo-sim algo="berlekamps-algorithm" family="numerical" gif="../../algorithms/gifs/berlekamps-algorithm.gif" alt="Step-by-step visualization of Berlekamp's algorithm" >}}

Let $R = \mathbb{F}_q[x] / \langle f(x) \rangle$ be the quotient ring modulo $f(x)$. If $f(x) = f_1(x) f_2(x) \cdots f_r(x)$ is the factorization into distinct monic irreducible polynomials, the Chinese Remainder Theorem gives a ring isomorphism:

$$R \cong \prod_{i=1}^{r} \frac{\mathbb{F}_q[x]}{\langle f_i(x) \rangle}$$

The **Berlekamp subalgebra** $\mathcal{B} \subseteq R$ consists of all polynomials $g(x) \in R$ invariant under the Frobenius map $g \mapsto g^q$:

$$g(x)^q \equiv g(x) \pmod{f(x)}$$

Because the only elements in each field $\mathbb{F}_q[x]/\langle f_i(x)\rangle$ fixed by $z \mapsto z^q$ are the base-field scalars $\mathbb{F}_q$, the dimension of $\mathcal{B}$ as a vector space over $\mathbb{F}_q$ equals $r$—the exact number of irreducible factors of $f(x)$. Moreover, any non-constant $g(x) \in \mathcal{B}$ satisfies:

$$f(x) = \prod_{s \in \mathbb{F}_q} \gcd\bigl(f(x),\, g(x) - s\bigr)$$

At least one $s \in \mathbb{F}_q$ yields a non-trivial factor $\gcd(f(x), g(x) - s)$.

## How It Works

1. **Square-free reduction** (preprocessing): Ensure $f(x)$ is monic and square-free by dividing out $\gcd(f, f')$ (and extracting $p$-th roots if $f' = 0$).
2. **Build the Berlekamp matrix $Q$**: Construct the $n \times n$ matrix $Q$ whose $i$-th row ($0 \le i < n$) contains the coefficients of $x^{iq} \bmod f(x)$:
   $$x^{iq} \equiv \sum_{j=0}^{n-1} Q_{i,j} x^j \pmod{f(x)}$$
   For any $g(x) = \sum_{i=0}^{n-1} g_i x^i$ represented as a row vector $\mathbf{g} = (g_0, \dots, g_{n-1})$, $\mathbf{g}Q$ represents $g(x)^q \bmod f(x)$.
3. **Find the null space of $Q - I$**: Perform Gaussian elimination on $Q - I$ (or $(Q - I)^T$) over $\mathbb{F}_q$ to obtain a basis $\{v_1, \dots, v_r\}$ of $\ker(Q - I)$.
   - If $r = 1$, $f(x)$ is already **irreducible**.
4. **Split factors**: For each non-constant basis polynomial $g(x)$ and each scalar $s \in \mathbb{F}_q$ (for small $q$; for large $q$, randomized Cantor–Zassenhaus splitting via $g^{(q-1)/2} - 1$ avoids iterating over all $s \in \mathbb{F}_q$), compute $\gcd(h(x), g(x) - s)$ across current candidate factors $h(x)$ until $r$ irreducible factors are obtained.

## Complexity and Trade-offs

| Metric | Bound | Notes |
| --- | --- | --- |
| Time complexity | $O(n^3 + q r n^2)$ | $O(n^3)$ for Gaussian elimination; $O(q)$ GCD trials per split |
| Space complexity | $O(n^2)$ | Stores the $n \times n$ Berlekamp matrix $Q$ |

- **Deterministic vs. randomized**: Berlekamp's algorithm is deterministic and fast for small $q$ (e.g., $\mathbb{F}_2$, $\mathbb{F}_3$). For large $q$, iterating over all $s \in \mathbb{F}_q$ is prohibitive, so **Cantor–Zassenhaus** (1981) or Berlekamp combined with probabilistic root-splitting is preferred.
- **Applications**: Computer algebra systems (PARI/GP, SymPy, FLINT), index-calculus discrete logarithm attacks in $\mathbb{F}_{p^n}$, and error-correcting code design.

## C# Implementation

The following C# implementation factors a monic square-free polynomial over a prime field $\mathbb{F}_p$ using Berlekamp's matrix $Q - I$, Gaussian elimination, and polynomial GCD splitting.

```csharp
using System;
using System.Collections.Generic;

public static class BerlekampFactorization
{
    private static int Mod(int a, int p) => ((a % p) + p) % p;

    private static int ModPow(int a, int e, int p)
    {
        long res = 1, b = Mod(a, p);
        while (e > 0)
        {
            if ((e & 1) != 0) res = (res * b) % p;
            b = (b * b) % p;
            e >>= 1;
        }
        return (int)res;
    }

    private static int ModInv(int a, int p) => ModPow(a, p - 2, p);

    private static int[] Trim(int[] poly, int p)
    {
        int len = poly.Length;
        while (len > 1 && Mod(poly[len - 1], p) == 0) len--;
        var res = new int[len];
        for (int i = 0; i < len; i++) res[i] = Mod(poly[i], p);
        return res;
    }

    private static int[] PolyAdd(int[] a, int[] b, int p, int sign = 1)
    {
        int n = Math.Max(a.Length, b.Length);
        var res = new int[n];
        for (int i = 0; i < n; i++)
        {
            int va = i < a.Length ? a[i] : 0;
            int vb = i < b.Length ? b[i] : 0;
            res[i] = Mod(va + sign * vb, p);
        }
        return Trim(res, p);
    }

    private static int[] PolyMulMod(int[] a, int[] b, int[] modPoly, int p)
    {
        var prod = new int[a.Length + b.Length - 1];
        for (int i = 0; i < a.Length; i++)
            for (int j = 0; j < b.Length; j++)
                prod[i + j] = (prod[i + j] + a[i] * b[j]) % p;
        return PolyMod(prod, modPoly, p);
    }

    private static int[] PolyMod(int[] a, int[] modPoly, int p)
    {
        var rem = (int[])a.Clone();
        int mDeg = modPoly.Length - 1;
        int leadInv = ModInv(modPoly[mDeg], p);

        for (int i = rem.Length - 1; i >= mDeg; i--)
        {
            int c = Mod(rem[i], p);
            if (c == 0) continue;
            int factor = (c * leadInv) % p;
            for (int j = 0; j <= mDeg; j++)
                rem[i - mDeg + j] = Mod(rem[i - mDeg + j] - factor * modPoly[j], p);
        }
        return Trim(rem, p);
    }

    private static int[] PolyDiv(int[] a, int[] b, int p)
    {
        var rem = (int[])a.Clone();
        int bDeg = b.Length - 1;
        if (rem.Length - 1 < bDeg) return new[] { 0 };
        var quot = new int[rem.Length - bDeg];
        int leadInv = ModInv(b[bDeg], p);

        for (int i = rem.Length - 1; i >= bDeg; i--)
        {
            int c = Mod(rem[i], p);
            if (c == 0) continue;
            int q = (c * leadInv) % p;
            quot[i - bDeg] = q;
            for (int j = 0; j <= bDeg; j++)
                rem[i - bDeg + j] = Mod(rem[i - bDeg + j] - q * b[j], p);
        }
        return Trim(quot, p);
    }

    private static int[] PolyGcd(int[] a, int[] b, int p)
    {
        a = Trim(a, p);
        b = Trim(b, p);
        while (!(b.Length == 1 && b[0] == 0))
        {
            var r = PolyMod(a, b, p);
            a = b;
            b = r;
        }
        // Make monic
        int leadInv = ModInv(a[^1], p);
        for (int i = 0; i < a.Length; i++) a[i] = (a[i] * leadInv) % p;
        return a;
    }

    public static List<int[]> FactorSquareFree(int[] f, int p)
    {
        f = Trim(f, p);
        int n = f.Length - 1;
        if (n <= 1) return new List<int[]> { f };

        // Build (Q - I)^T where row i of Q is x^(i*p) mod f(x)
        var mat = new int[n, n];
        int[] xPowP = { 1 };
        int[] xPoly = { 0, 1 };
        int[] xpMod = { 1 };
        for (int k = 0; k < p; k++) xpMod = PolyMulMod(xpMod, xPoly, f, p);

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < xPowP.Length; j++)
                mat[j, i] = xPowP[j];
            mat[i, i] = Mod(mat[i, i] - 1, p);
            xPowP = PolyMulMod(xPowP, xpMod, f, p);
        }

        // Gaussian elimination to find null space basis of (Q - I)^T
        int[] pivotCol = new int[n];
        Array.Fill(pivotCol, -1);
        int rank = 0;

        for (int col = 0; col < n && rank < n; col++)
        {
            int piv = -1;
            for (int row = rank; row < n; row++)
            {
                if (mat[row, col] != 0) { piv = row; break; }
            }
            if (piv == -1) continue;

            for (int c = col; c < n; c++)
                (mat[rank, c], mat[piv, c]) = (mat[piv, c], mat[rank, c]);

            int inv = ModInv(mat[rank, col], p);
            for (int c = col; c < n; c++)
                mat[rank, c] = (mat[rank, c] * inv) % p;

            for (int row = 0; row < n; row++)
            {
                if (row == rank || mat[row, col] == 0) continue;
                int factor = mat[row, col];
                for (int c = col; c < n; c++)
                    mat[row, c] = Mod(mat[row, c] - factor * mat[rank, c], p);
            }

            pivotCol[rank] = col;
            rank++;
        }

        var basis = new List<int[]>();
        var isPivot = new bool[n];
        for (int r = 0; r < rank; r++) isPivot[pivotCol[r]] = true;

        for (int col = 0; col < n; col++)
        {
            if (isPivot[col]) continue;
            var vec = new int[n];
            vec[col] = 1;
            for (int r = 0; r < rank; r++)
                vec[pivotCol[r]] = Mod(-mat[r, col], p);
            basis.Add(Trim(vec, p));
        }

        var factors = new List<int[]> { f };
        int targetCount = basis.Count;

        foreach (var g in basis)
        {
            if (factors.Count == targetCount) break;
            if (g.Length <= 1) continue;

            var nextFactors = new List<int[]>();
            foreach (var h in factors)
            {
                if (h.Length <= 2)
                {
                    nextFactors.Add(h);
                    continue;
                }

                var current = h;
                for (int s = 0; s < p && current.Length > 2; s++)
                {
                    var gMinusS = PolyAdd(g, new[] { s }, p, -1);
                    var d = PolyGcd(current, gMinusS, p);
                    if (d.Length > 1 && d.Length < current.Length)
                    {
                        nextFactors.Add(d);
                        current = PolyDiv(current, d, p);
                    }
                }
                if (current.Length > 1)
                    nextFactors.Add(current);
            }
            factors = nextFactors;
        }

        return factors;
    }

    public static void Main()
    {
        // Factor x^4 - 1 = (x - 1)(x + 1)(x^2 + 1) over GF(3)
        // Coefficients in ascending degree: [-1, 0, 0, 0, 1] -> [2, 0, 0, 0, 1]
        int[] poly = { 2, 0, 0, 0, 1 };
        var factors = FactorSquareFree(poly, 3);

        Console.WriteLine("Irreducible factors over GF(3) (ascending degree):");
        foreach (var fac in factors)
            Console.WriteLine($"  [{string.Join(", ", fac)}]");
    }
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})
