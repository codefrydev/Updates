---
title: "Elias gamma coding"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Universal prefix-free code for positive integers that pairs a unary bit-length prefix with the value's binary representation."
tags: ["Algorithms", "Compression"]
keywords: ["Elias gamma coding", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/elias-gamma-coding.png"
    alt: "Elias gamma coding algorithm thumbnail"
---

**Elias gamma ($\gamma$) coding** is a universal prefix-free code for positive integers $x \ge 1$, developed by Peter Elias. It is widely used when the upper bound of integers is unknown beforehand or when small integers occur much more frequently than large ones. It also serves as the length-encoding building block for Elias delta coding and Exponential-Golomb coding.

## Encoding & Decoding

{{< algo-sim algo="elias-gamma-coding" family="compression" gif="../../algorithms/gifs/elias-gamma-coding.gif" alt="Step-by-step visualization of Elias gamma coding" >}}

Let $N = \lfloor \log_2 x \rfloor$ be the position of the highest set bit of $x$, so $2^N \le x < 2^{N+1}$.

**Encoding $x \ge 1$**:
1. Write $N$ zero bits (unary prefix for $N$).
2. Append the $(N + 1)$-bit binary representation of $x$ (which always starts with `1`).

**Decoding**:
1. Read and count `0` bits until reaching the first `1` bit; call this count $N$.
2. Treat that `1` bit as the most significant bit ($2^N$) and read the next $N$ bits to reconstruct $x$.

## Codeword Length & Properties

Every positive integer $x$ is encoded in exactly:

$$\ell_\gamma(x) = 2 \lfloor \log_2 x \rfloor + 1 \text{ bits}$$

| $x$ | $N = \lfloor \log_2 x \rfloor$ | Unary Prefix | Binary Value | $\gamma(x)$ | Length |
| :--- | :--- | :--- | :--- | :--- | :--- |
| $1$ | $0$ | (none) | `1` | `1` | $1$ |
| $2$ | $1$ | `0` | `10` | `010` | $3$ |
| $3$ | $1$ | `0` | `11` | `011` | $3$ |
| $5$ | $2$ | `00` | `101` | `00101` | $5$ |
| $8$ | $3$ | `000` | `1000` | `0001000` | $7$ |

- **Implied Distribution**: $\gamma$ coding is optimal when symbol probabilities follow $P(x) \approx \frac{1}{2 x^2}$.
- **Handling Zero and Negatives**:
  - For non-negative integers ($x \ge 0$), encode $x + 1$.
  - For all signed integers, apply a bijection (ZigZag) to $x \ge 1$:
    $$f(x) = \begin{cases} 2x + 1 & \text{if } x \ge 0 \cr -2x & \text{if } x < 0 \end{cases}$$
- **Trade-off**: Very simple and fast for small integers ($x < 16$), but its $2\lfloor \log_2 x \rfloor + 1$ length is asymptotically $2\times$ the information-theoretic minimum $\log_2 x$, whereas Elias delta and Elias omega approach $1\times \log_2 x$ for large values.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;
using System.Numerics;

public static class EliasGammaCodec
{
    public static List<bool> Encode(ulong value)
    {
        if (value == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Elias gamma coding requires value >= 1.");
        }

        int n = BitOperations.Log2(value);
        var bits = new List<bool>(2 * n + 1);

        // N leading zero bits
        for (int i = 0; i < n; i++)
        {
            bits.Add(false);
        }

        // (N + 1)-bit binary representation of value
        for (int i = n; i >= 0; i--)
        {
            bits.Add(((value >> i) & 1UL) != 0);
        }

        return bits;
    }

    public static ulong Decode(IReadOnlyList<bool> bits, ref int offset)
    {
        int n = 0;
        while (offset < bits.Count && !bits[offset])
        {
            n++;
            offset++;
        }

        if (offset >= bits.Count)
        {
            throw new FormatException("Unexpected end of stream while reading Elias gamma prefix.");
        }

        ulong value = 0;
        for (int i = 0; i <= n; i++)
        {
            if (offset >= bits.Count)
            {
                throw new FormatException("Truncated Elias gamma payload.");
            }
            value = (value << 1) | (bits[offset++] ? 1UL : 0UL);
        }

        return value;
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
