---
title: "Elias delta coding"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Universal prefix-free code for positive integers that encodes the bit-length of an integer using Elias gamma coding, improving compression for large values."
tags: ["Algorithms", "Compression"]
keywords: ["Elias delta coding", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/elias-delta-coding.png"
    alt: "Elias delta coding algorithm thumbnail"
---

**Elias delta ($\delta$) coding** is a universal prefix-free code for positive integers $x \ge 1$, introduced by Peter Elias. Whereas Elias gamma ($\gamma$) coding writes the bit-length in unary ($O(\log x)$ overhead), Elias delta encodes the bit-length using **Elias gamma coding** ($O(\log \log x)$ overhead), making it substantially more compact for large integers.

## Encoding & Decoding

{{< algo-sim algo="elias-delta-coding" family="compression" gif="../../algorithms/gifs/elias-delta-coding.gif" alt="Step-by-step visualization of Elias delta coding" >}}

Let $N = \lfloor \log_2 x \rfloor$ (so $2^N \le x < 2^{N+1}$), and let $L = \lfloor \log_2 (N + 1) \rfloor$.

**Encoding $x \ge 1$**:
1. Encode $N + 1$ using Elias $\gamma$ coding: write $L$ zero bits followed by the $(L + 1)$-bit binary representation of $N + 1$.
2. Append the lower $N$ bits of $x$ (all bits of $x$ except its leading `1`).

**Decoding**:
1. Count leading `0` bits until the first `1` bit; call this count $L$.
2. Read the next $L$ bits (including that `1` as the MSB) to form the $(L + 1)$-bit integer $N + 1$; subtract $1$ to obtain $N$.
3. Prepend a `1` bit (value $2^N$) and read the next $N$ bits as the lower bits of $x$.

### Example ($x = 19$)
- $N = \lfloor \log_2 19 \rfloor = 4$, so $N + 1 = 5 = 101_2$ and $L = \lfloor \log_2 5 \rfloor = 2$.
- $\gamma(5) = \text{00 101}$.
- Lower $4$ bits of $19 = 10011_2$ are `0011`.
- Result: `001010011` ($9$ bits).

## Codeword Lengths & Trade-offs

The exact codeword length for $x \ge 1$ is:

$$\ell_\delta(x) = \lfloor \log_2 x \rfloor + 2 \lfloor \log_2(\lfloor \log_2 x \rfloor + 1) \rfloor + 1$$

| Integer $x$ | $\gamma(x)$ | $\delta(x)$ | $\ell_\gamma(x)$ vs. $\ell_\delta(x)$ |
| :--- | :--- | :--- | :--- |
| $1$ | `1` | `1` | $1$ vs. $1$ |
| $2$ | `010` | `0100` | $3$ vs. $4$ |
| $4$ | `00100` | `01100` | $5$ vs. $5$ |
| $19$ | `000010011` | `001010011` | $9$ vs. $9$ |
| $1024$ | $21$ bits | `0001011` + $10$ bits = $17$ bits | $21$ vs. $17$ |

- **Crossover Point**: $\gamma$ is shorter for $x \in \{2, 3\}$; they tie at $x = 1, 4\dots7, 16\dots31$; and $\delta$ is strictly shorter for all $x \ge 32$ (and most values $\ge 8$).
- **Encoding Zero / Signed Integers**: Shift non-negative integers by $+1$ ($x \mapsto x + 1$), or apply ZigZag mapping ($0 \mapsto 1, -1 \mapsto 2, 1 \mapsto 3, \dots$) for signed integers.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;
using System.Numerics;

public static class EliasDeltaCodec
{
    public static List<bool> Encode(ulong value)
    {
        if (value == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Elias delta coding requires value >= 1.");
        }

        int n = BitOperations.Log2(value);       // floor(log2(value))
        uint nPlusOne = (uint)(n + 1);
        int l = BitOperations.Log2(nPlusOne);    // floor(log2(n + 1))

        var bits = new List<bool>(n + 2 * l + 1);

        // 1. Elias gamma code of (n + 1): L zeros, then (L + 1)-bit binary of (n + 1).
        for (int i = 0; i < l; i++)
        {
            bits.Add(false);
        }

        for (int i = l; i >= 0; i--)
        {
            bits.Add(((nPlusOne >> i) & 1U) != 0);
        }

        // 2. Lower n bits of value.
        for (int i = n - 1; i >= 0; i--)
        {
            bits.Add(((value >> i) & 1UL) != 0);
        }

        return bits;
    }

    public static ulong Decode(IReadOnlyList<bool> bits, ref int offset)
    {
        int l = 0;
        while (offset < bits.Count && !bits[offset])
        {
            l++;
            offset++;
        }

        if (offset >= bits.Count)
        {
            throw new FormatException("Unexpected end of stream while reading Elias delta prefix.");
        }

        // Read (L + 1)-bit integer (N + 1), starting with the '1' bit at offset.
        uint nPlusOne = 0;
        for (int i = 0; i <= l; i++)
        {
            if (offset >= bits.Count)
            {
                throw new FormatException("Truncated Elias delta length field.");
            }
            nPlusOne = (nPlusOne << 1) | (bits[offset++] ? 1U : 0U);
        }

        int n = (int)(nPlusOne - 1);
        ulong value = 1UL << n;

        for (int i = n - 1; i >= 0; i--)
        {
            if (offset >= bits.Count)
            {
                throw new FormatException("Truncated Elias delta payload.");
            }
            if (bits[offset++])
            {
                value |= 1UL << i;
            }
        }

        return value;
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
