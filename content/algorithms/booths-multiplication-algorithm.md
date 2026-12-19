---
title: "Booth's multiplication algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A hardware-friendly binary multiplication algorithm for signed two's complement integers that reduces additions by encoding runs of 1s."
tags: ["Algorithms", "Numerical"]
keywords: ["Booth's multiplication algorithm", "Two's complement", "Hardware multiplier", "Algorithms", "Numerical"]
cover:
    image: "algorithms/covers/booths-multiplication-algorithm.png"
    alt: "Booth's multiplication algorithm algorithm thumbnail"
---

**Booth's multiplication algorithm** (invented by Andrew Donald Booth in 1950) multiplies two signed binary integers in **two's complement** notation. Unlike naive shift-and-add multiplication, which requires special sign-extension handling for negative operands and performs an addition for every `1` bit, Booth's algorithm handles signed values uniformly and skips over contiguous runs of `1`s.

## Mathematical Basis

{{< algo-sim algo="booths-multiplication-algorithm" family="numerical" gif="../../algorithms/gifs/booths-multiplication-algorithm.gif" alt="Step-by-step visualization of Booth's multiplication algorithm" >}}

Any contiguous block of $k$ ones in a binary multiplier—say from bit position $j$ down to $i$—can be rewritten as a difference of two powers of two:

$$\sum_{m=i}^{j} 2^m = 2^{j+1} - 2^i$$

For example, $00111110_2 = 2^5 + 2^4 + 2^3 + 2^2 + 2^1 = 62$ can be computed with just two operations instead of five:

$$00111110_2 = 2^6 - 2^1 = 64 - 2 = 62$$

Booth's algorithm applies this identity automatically by scanning adjacent bit pairs $(y_i, y_{i-1})$ of the $N$-bit multiplier $Y$ (with an implicit $y_{-1} = 0$) from least significant bit to most significant bit:

| Pair $(y_i, y_{i-1})$ | Meaning | Action on upper accumulator |
| --- | --- | --- |
| `00` | Inside a run of zeros | No-op |
| `01` | End of a run of ones (rising edge) | Add multiplicand $M$ |
| `10` | Start of a run of ones (falling edge) | Subtract multiplicand $M$ |
| `11` | Inside a run of ones | No-op |

After each step, the combined product/multiplier register is **arithmetically shifted right** by 1 bit, preserving the sign bit.

## Guarding Against Most-Negative Overflow

If the $x$-bit multiplicand $M$ is the most negative two's complement value ($-2^{x-1}$, e.g., $-8$ in 4 bits, `1000`), negating $M$ in $x$ bits overflows. Hardware and software implementations avoid this by sign-extending $M$ and $-M$ by 1 extra bit (to $x + 1$ bits) before performing the add/subtract steps, or by using a wider accumulator.

## Complexity & Properties

| Property | Value | Notes |
| --- | --- | --- |
| Time complexity (word-level) | $O(N)$ cycles | $N$ shift-and-check steps for an $N$-bit multiplier |
| Worst-case additions/subtractions | $N$ | Occurs on alternating bits (`010101...`) |
| Best-case additions/subtractions | $0$ or $1$ | All zeros or a single sign-extended run of ones |
| Space complexity | $O(1)$ | Fixed-width registers |

**Trade-offs & Variants:** Standard radix-2 Booth's algorithm can actually perform *more* additions than naive multiplication on alternating bit patterns (`010101`). To guarantee fewer partial products in hardware, modern CPUs use **Radix-4 Modified Booth Encoding** (examining 3 bits at a time with $\{-2M, -M, 0, +M, +2M\}$, halving the number of partial products) or **Radix-8** encoding.

## C# Implementation

```csharp
using System;

public static class BoothMultiplier
{
    /// <summary>
    /// Multiplies two signed 32-bit integers using Booth's algorithm,
    /// returning a 64-bit signed product without using the * operator.
    /// </summary>
    public static long Multiply(int multiplicand, int multiplier)
    {
        // Use 64-bit arithmetic for the upper accumulator to avoid overflow on int.MinValue.
        long m = multiplicand;
        long upper = 0;
        long lower = (uint)multiplier; // 32-bit unsigned bit pattern in lower 32 bits
        int prevBit = 0;

        for (int i = 0; i < 32; i++)
        {
            int currBit = (int)(lower & 1);

            if (currBit == 0 && prevBit == 1)
            {
                upper += m;
            }
            else if (currBit == 1 && prevBit == 0)
            {
                upper -= m;
            }

            // Arithmetic right shift of the 64-bit (upper, lower) pair by 1 bit
            prevBit = currBit;
            long carryFromUpper = upper & 1;
            upper >>= 1; // Arithmetic shift (preserves sign)
            lower = (lower >> 1) | (carryFromUpper << 31);
        }

        return (upper << 32) | (lower & 0xFFFF_FFFFL);
    }

    public static void Main()
    {
        Console.WriteLine(Multiply(3, -4));              // -12
        Console.WriteLine(Multiply(-8, 2));              // -16
        Console.WriteLine(Multiply(int.MinValue, 2));    // -4294967296
    }
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})
