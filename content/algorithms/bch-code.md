---
title: "BCH code"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Bose–Chaudhuri–Hocquenghem (BCH) codes are a class of cyclic error-correcting codes constructed over finite fields with precise algebraic control over the number of correctable errors."
tags: ["Algorithms", "Data Structures"]
keywords: ["BCH code", "Error-Correcting Codes", "Galois Field", "Cyclic Code", "Syndrome Decoding"]
cover:
    image: "algorithms/covers/bch-code.png"
    alt: "BCH code algorithm thumbnail"
---

**Bose–Chaudhuri–Hocquenghem (BCH) codes** are a broad family of cyclic error-correcting codes constructed using polynomials over a finite field (Galois field) $\mathrm{GF}(q)$. Invented independently by Alexis Hocquenghem (1959) and Raj Chandra Bose with D. K. Ray-Chaudhuri (1960), BCH codes allow a designer to specify the exact minimum error-correction capability $t$ at code construction time and admit fast algebraic decoding.

## Construction

{{< algo-sim algo="bch-code" family="numerical" gif="../../algorithms/gifs/bch-code.gif" alt="Step-by-step visualization of BCH code" >}}

Let $q$ be a prime power and choose positive integers $m, n, d, c$ such that $2 \le d \le n$, $\gcd(n, q) = 1$, and $m$ is the multiplicative order of $q$ modulo $n$. Let $\alpha \in \mathrm{GF}(q^m)$ be a primitive $n$-th root of unity, and let $m_i(x) \in \mathrm{GF}(q)[x]$ denote the minimal polynomial of $\alpha^i$ over $\mathrm{GF}(q)$.

The **generator polynomial** of the BCH code is:

$$g(x) = \operatorname{lcm}\bigl(m_c(x), m_{c+1}(x), \dots, m_{c+d-2}(x)\bigr)$$

- **Narrow-sense BCH code**: $c = 1$.
- **Primitive BCH code**: $n = q^m - 1$ (so $\alpha$ is a primitive element of $\mathrm{GF}(q^m)$).
- **Reed–Solomon codes** arise as the special case $m = 1$ (or when the message and syndrome alphabets share the same extension field).

### Key Properties

- **Minimum distance (BCH bound)**: Because $g(x)$ has $d - 1$ consecutive powers of $\alpha$ as roots, the minimum Hamming distance satisfies $d_{\min} \ge d$, guaranteeing correction of up to $t = \lfloor (d - 1) / 2 \rfloor$ symbol errors.
- **Degree bound**: $\deg g(x) \le (d - 1)m$. For binary narrow-sense codes ($q = 2, c = 1$), even powers share minimal polynomials with odd powers ($m_{2i}(x) = m_i(x)$), so $\deg g(x) \le mt$.
- **Code dimension**: $k = n - \deg g(x)$, yielding an $(n, k)$ cyclic code.

## Systematic Encoding

To encode a $k$-symbol message polynomial $p(x)$ systematically into an $n$-symbol codeword $s(x)$ divisible by $g(x)$:

1. Shift the message by $n - k$: compute $p(x) x^{n-k}$.
2. Divide by $g(x)$ to obtain the remainder $r(x) = p(x) x^{n-k} \bmod g(x)$.
3. Form the codeword:
   $$s(x) = p(x) x^{n-k} - r(x)$$

Over $\mathrm{GF}(2)$, subtraction is identical to bitwise XOR, making systematic encoding equivalent to appending a CRC-style parity block.

## Algebraic Decoding Pipeline

Given a received polynomial $R(x) = C(x) + E(x)$ (valid codeword plus error polynomial), standard hard-decision BCH decoding proceeds in four steps:

1. **Syndrome computation**: Evaluate $R(x)$ at the generator roots:
   $$s_j = R(\alpha^j) = E(\alpha^j), \qquad j = c, c+1, \dots, c+d-2$$
   If all $s_j = 0$, no detectable errors occurred.
2. **Error-locator polynomial**: Find the minimal-degree polynomial $\Lambda(x) = 1 + \lambda_1 x + \dots + \lambda_v x^v$ ($v \le t$) consistent with the syndromes using the **Berlekamp–Massey algorithm**, Peterson–Gorenstein–Zierler, or Sugiyama's extended Euclidean algorithm.
3. **Chien search**: Find the roots of $\Lambda(x)$ in $\mathrm{GF}(q^m)$ by evaluating $\Lambda(\alpha^{-i})$ for $i = 0, \dots, n-1$. Each root $\alpha^{-i_k}$ identifies an error position $i_k$.
4. **Error evaluation & correction**: For binary codes ($q = 2$), simply flip the bits at positions $i_k$. For non-binary codes, compute error magnitudes $e_k$ via the **Forney algorithm**:
   $$e_k = -\frac{\alpha^{i_k} \, \Omega(\alpha^{-i_k})}{\alpha^{c \cdot i_k} \, \Lambda'(\alpha^{-i_k})}$$
   where $\Omega(x) \equiv S(x)\Lambda(x) \pmod{x^{d-1}}$ is the error-evaluator polynomial and $\Lambda'(x)$ is the formal derivative.

## Complexity and Applications

- **Complexity**: Syndrome calculation and Chien search take $O(nt)$ field operations; Berlekamp–Massey takes $O(t^2)$ field operations.
- **Applications**: NAND flash and SSD controllers, optical communications, QR code format information (using the $(15, 5)$ binary BCH code), satellite links, and storage systems.

## C# Implementation

The following self-contained C# implementation constructs a binary primitive $(15, 7, t=2)$ BCH code over $\mathrm{GF}(2^4)$ (generator polynomial $g(x) = x^8 + x^7 + x^6 + x^4 + 1$), performs systematic encoding, injects up to 2 bit errors, and decodes using syndromes, Berlekamp–Massey, and Chien search.

```csharp
using System;

public sealed class BinaryBch15_7
{
    private const int N = 15;
    private const int K = 7;
    private const int T = 2;
    // Primitive polynomial for GF(2^4): z^4 + z + 1 (0b10011 = 0x13)
    private const int PrimitivePoly = 0x13;
    // Generator polynomial for (15, 7) BCH: x^8 + x^7 + x^6 + x^4 + 1 (0b111010001 = 0x1D1)
    private const int GeneratorPoly = 0x1D1;

    private readonly int[] _exp = new int[32];
    private readonly int[] _log = new int[16];

    public BinaryBch15_7()
    {
        int x = 1;
        for (int i = 0; i < N; i++)
        {
            _exp[i] = x;
            _exp[i + N] = x;
            _log[x] = i;
            x <<= 1;
            if ((x & 16) != 0)
                x ^= PrimitivePoly;
        }
        _log[0] = -1;
    }

    private int GfMul(int a, int b) => (a == 0 || b == 0) ? 0 : _exp[_log[a] + _log[b]];
    private int GfInv(int a) => a == 0 ? throw new DivideByZeroException() : _exp[N - _log[a]];

    public int Encode(int message7Bits)
    {
        int shifted = (message7Bits & 0x7F) << (N - K);
        int rem = shifted;
        for (int i = N - 1; i >= N - K; i--)
        {
            if (((rem >> i) & 1) != 0)
                rem ^= GeneratorPoly << (i - (N - K));
        }
        return shifted | rem;
    }

    public int Decode(int received15Bits, out int errorsCorrected)
    {
        int[] s = new int[2 * T + 1];
        bool hasError = false;
        for (int j = 1; j <= 2 * T; j++)
        {
            int sum = 0;
            for (int i = 0; i < N; i++)
            {
                if (((received15Bits >> i) & 1) != 0)
                    sum ^= _exp[(i * j) % N];
            }
            s[j] = sum;
            if (sum != 0) hasError = true;
        }

        if (!hasError)
        {
            errorsCorrected = 0;
            return (received15Bits >> (N - K)) & 0x7F;
        }

        // Berlekamp-Massey algorithm over GF(2^4)
        int[] c = new int[2 * T + 1];
        int[] b = new int[2 * T + 1];
        c[0] = 1;
        b[0] = 1;
        int l = 0, m = 1, bb = 1;

        for (int n = 0; n < 2 * T; n++)
        {
            int d = s[n + 1];
            for (int i = 1; i <= l; i++)
                d ^= GfMul(c[i], s[n + 1 - i]);

            if (d == 0)
            {
                m++;
            }
            else
            {
                int[] t = (int[])c.Clone();
                int factor = GfMul(d, GfInv(bb));
                for (int i = 0; i + m <= 2 * T; i++)
                    c[i + m] ^= GfMul(factor, b[i]);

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
        }

        if (l > T)
            throw new InvalidOperationException("Too many errors to correct.");

        // Chien search: find roots alpha^(-i) of Lambda(x)
        int corrected = received15Bits;
        errorsCorrected = 0;
        for (int i = 0; i < N; i++)
        {
            int xInv = _exp[(N - i) % N]; // alpha^(-i)
            int val = c[0];
            int xPow = 1;
            for (int j = 1; j <= l; j++)
            {
                xPow = GfMul(xPow, xInv);
                val ^= GfMul(c[j], xPow);
            }
            if (val == 0)
            {
                corrected ^= 1 << i;
                errorsCorrected++;
            }
        }

        if (errorsCorrected != l)
            throw new InvalidOperationException("Uncorrectable error pattern.");

        return (corrected >> (N - K)) & 0x7F;
    }

    public static void Main()
    {
        var bch = new BinaryBch15_7();
        int msg = 0b1011011;
        int codeword = bch.Encode(msg);
        int corrupted = codeword ^ (1 << 2) ^ (1 << 11); // Flip 2 bits
        int decoded = bch.Decode(corrupted, out int fixedCount);

        Console.WriteLine($"Original: {msg:B7}, Decoded: {decoded:B7}, Fixed: {fixedCount}");
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})
