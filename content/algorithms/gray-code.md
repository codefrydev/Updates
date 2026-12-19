---
title: "Gray code"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A binary numeral system (reflected binary code) in which any two consecutive values differ in exactly one bit, preventing spurious intermediate states."
tags: ["Algorithms", "Compression"]
keywords: ["Gray code", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/gray-code.png"
    alt: "Gray code algorithm thumbnail"
---

A **Gray code**—most commonly the **binary-reflected Gray code (BRGC)** patented by Frank Gray in 1947 (and earlier described by George Stibitz in 1941)—is an ordering of binary numbers such that **any two successive values differ in exactly one bit** (Hamming distance $1$). It is also cyclic: the last $n$-bit codeword ($2^n - 1$) differs from the first codeword ($0$) by a single bit.

## Why Gray Code Matters

{{< algo-sim algo="gray-code" family="compression" gif="../../algorithms/gifs/gray-code.gif" alt="Step-by-step visualization of Gray code" >}}

In standard weighted binary, incrementing from `011` ($3$) to `100` ($4$) flips three bits simultaneously. In physical hardware (rotary encoders, mechanical switches, or multi-bit signals crossing asynchronous clock domains), bits rarely transition at the exact same instant. A skewed read during `011` $\to$ `100` can transiently produce any value (`001`, `101`, `111`, etc.), causing catastrophic position or state errors.

With Gray code, only **one bit changes per step**, so an asynchronous sample taken during a transition can only yield either the previous value or the next value—never a wild intermediate state.

## Construction and Bitwise Formulas

### Reflection Construction

An $n$-bit BRGC list $G_n$ can be built recursively from $G_{n-1}$:
1. Take $G_{n-1}$ and prefix each code with `0`.
2. Reverse (reflect) $G_{n-1}$ and prefix each code with `1`.
3. Concatenate the two lists.

For $n = 3$:

| Decimal | Standard Binary | 3-bit Gray Code |
| :---: | :---: | :---: |
| $0$ | `000` | `000` |
| $1$ | `001` | `001` |
| $2$ | `010` | `011` |
| $3$ | `011` | `010` |
| $4$ | `100` | `110` |
| $5$ | `101` | `111` |
| $6$ | `110` | `101` |
| $7$ | `111` | `100` |

### O(1) Bitwise Conversion

For any non-negative integer $n$:

- **Binary to Gray:**
  $$g(n) = n \oplus (n \gg 1)$$
- **Gray to Binary:** Each bit $b_i$ of the binary number is the XOR of all Gray bits from the most significant bit down to $i$, computed in $O(\log w)$ steps for a $w$-bit integer:
  $$n = g \oplus (g \gg 1) \oplus (g \gg 2) \oplus (g \gg 4) \oplus \dots$$

## Properties and Applications

- **Hypercube Hamiltonian cycle:** An $n$-bit Gray code traces a Hamiltonian cycle on the $n$-dimensional hypercube graph $Q_n$.
- **Clock-domain crossing (CDC):** Asynchronous FIFOs pass read/write pointers across clock domains in Gray code so metastability affects at most one bit.
- **Rotary & linear encoders:** Optical and magnetic absolute position encoders use Gray-coded tracks to bound sampling error to $\pm 1$ least-significant step.
- **Digital modulation (QAM) & Karnaugh maps:** Constellation points and K-map axes are Gray-ordered so adjacent symbols differ by a single bit, minimizing bit-error rates and simplifying Boolean minimization.
- **Genetic algorithms:** Gray-coding binary chromosomes eliminates "Hamming cliffs" (where adjacent integers like $7$ and $8$ are maximally far apart in Hamming space).

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public static class GrayCode
{
    public static uint ToGray(uint binary) => binary ^ (binary >> 1);

    public static uint FromGray(uint gray)
    {
        gray ^= gray >> 16;
        gray ^= gray >> 8;
        gray ^= gray >> 4;
        gray ^= gray >> 2;
        gray ^= gray >> 1;
        return gray;
    }

    public static List<uint> GenerateSequence(int bits)
    {
        if (bits < 0 || bits > 30)
            throw new ArgumentOutOfRangeException(nameof(bits));

        int count = 1 << bits;
        var sequence = new List<uint>(count);
        for (uint i = 0; i < count; i++)
            sequence.Add(ToGray(i));

        return sequence;
    }

    public static void Main()
    {
        const int bits = 3;
        List<uint> codes = GenerateSequence(bits);

        Console.WriteLine("Dec | Bin | Gray | Decoded");
        for (int i = 0; i < codes.Count; i++)
        {
            uint g = codes[i];
            uint decoded = FromGray(g);
            Console.WriteLine(
                $"{i,3} | {Convert.ToString(i, 2).PadLeft(bits, '0')} | {Convert.ToString(g, 2).PadLeft(bits, '0')}  | {decoded}");
        }
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
